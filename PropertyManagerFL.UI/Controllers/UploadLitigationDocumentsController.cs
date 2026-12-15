using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Infrastructure.Security;
using System.Net.Http.Headers;

namespace PropertyManagerFL.UI.Controllers
{
    /// <summary>
    /// Upload de documentos anexos a um dossier de litígio.
    /// Os ficheiros ficam em wwwroot/uploads/litigios/{disputaId}/ e os metadados na BD.
    /// Só aceita upload/remoção de ficheiros enquanto o dossier estiver aberto.
    /// </summary>
    [Route("api/[controller]")]
    public class UploadLitigationDocumentsController : Controller
    {
        private const long MaxFileSize = 20 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt",
            ".jpg", ".jpeg", ".png", ".msg", ".eml", ".zip"
        };

        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDisputaService _disputasService;
        private readonly ILogger<UploadLitigationDocumentsController> _logger;

        public UploadLitigationDocumentsController(IWebHostEnvironment hostingEnvironment, IDisputaService disputasService, ILogger<UploadLitigationDocumentsController> logger)
        {
            _hostingEnvironment = hostingEnvironment ?? throw new ArgumentNullException(nameof(hostingEnvironment));
            _disputasService = disputasService ?? throw new ArgumentNullException(nameof(disputasService));
            _logger = logger;
        }

        private async Task<string?> ValidateOpenDossierAsync(int disputaId)
        {
            if (disputaId <= 0) return "Dossier inválido.";
            var disputa = await _disputasService.GetById(disputaId);
            if (disputa is null) return "Dossier inválido.";
            if (disputa.Estado >= 5) return "Litígio fechado: os documentos são apenas de leitura.";
            return null;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Save([FromQuery] int disputaId, IList<IFormFile> uploadFiles)
        {
            var dossierError = await ValidateOpenDossierAsync(disputaId);
            if (dossierError is not null)
            {
                return BadRequest(dossierError);
            }

            if (uploadFiles == null || uploadFiles.Count == 0)
            {
                return BadRequest("No files specified for upload.");
            }

            long size = 0;
            try
            {
                var root = SafePath.CombineContained(
                    _hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath,
                    "uploads", "litigios", disputaId.ToString());
                Directory.CreateDirectory(root);

                foreach (var file in uploadFiles)
                {
                    if (file == null || file.Length == 0)
                    {
                        return BadRequest("Invalid file detected.");
                    }

                    if (file.Length > MaxFileSize)
                    {
                        return BadRequest("O ficheiro excede o limite de 20 MB.");
                    }

                    var filename = ContentDispositionHeaderValue
                            .Parse(file.ContentDisposition)
                            ?.FileName
                            ?.Trim('"');

                    if (string.IsNullOrWhiteSpace(filename))
                    {
                        return BadRequest("Invalid file name detected.");
                    }

                    var safeName = SafePath.FileName(filename);
                    if (!AllowedExtensions.Contains(Path.GetExtension(safeName)))
                    {
                        return BadRequest("Tipo de ficheiro não permitido.");
                    }

                    var filenameToCopy = SafePath.CombineContained(root, safeName);

                    if (!System.IO.File.Exists(filenameToCopy))
                    {
                        using FileStream fs = System.IO.File.Create(filenameToCopy);
                        file.CopyTo(fs);
                        fs.Flush();
                        size += file.Length;
                    }
                }

                return Ok(new { Size = size, Message = "File uploaded successfully." });
            }
            catch (Exception e)
            {
                return HandleErrorResponse("File failed to upload", e);
            }
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Remove([FromQuery] int disputaId, IList<IFormFile> uploadFiles)
        {
            try
            {
                var dossierError = await ValidateOpenDossierAsync(disputaId);
                if (dossierError is not null)
                {
                    return BadRequest(dossierError);
                }

                if (uploadFiles == null || uploadFiles.Count == 0 || uploadFiles[0] == null)
                {
                    return BadRequest("No files specified for removal.");
                }

                var root = SafePath.CombineContained(
                    _hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath,
                    "uploads", "litigios", disputaId.ToString());
                var filename = SafePath.CombineContained(root, SafePath.FileName(uploadFiles[0].FileName));

                if (System.IO.File.Exists(filename))
                {
                    System.IO.File.Delete(filename);
                    return Ok(new { Message = "File removed successfully." });
                }

                return NotFound("File not found.");
            }
            catch (Exception e)
            {
                return HandleErrorResponse("Error removing file", e);
            }
        }

        private IActionResult HandleErrorResponse(string reasonPhrase, Exception exception)
        {
            _logger.LogError(exception, "UploadLitigationDocuments: {Reason}", reasonPhrase);
            Response.Clear();
            Response.StatusCode = 500;

            var httpResponseFeature = Response.HttpContext.Features.Get<IHttpResponseFeature>();
            if (httpResponseFeature != null)
            {
                httpResponseFeature.ReasonPhrase = reasonPhrase;
            }

            return Json(new { ErrorMessage = reasonPhrase });
        }
    }
}
