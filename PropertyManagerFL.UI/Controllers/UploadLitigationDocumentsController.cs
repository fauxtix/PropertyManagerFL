using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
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
        private readonly IStringLocalizer<App> _localizer;

        public UploadLitigationDocumentsController(IWebHostEnvironment hostingEnvironment, IDisputaService disputasService, ILogger<UploadLitigationDocumentsController> logger, IStringLocalizer<App> localizer)
        {
            _hostingEnvironment = hostingEnvironment ?? throw new ArgumentNullException(nameof(hostingEnvironment));
            _disputasService = disputasService ?? throw new ArgumentNullException(nameof(disputasService));
            _logger = logger;
            _localizer = localizer;
        }

        private async Task<string?> ValidateOpenDossierAsync(int disputaId)
        {
            if (disputaId <= 0) return _localizer["UploadLitigioDossierInvalido"].Value;
            var disputa = await _disputasService.GetById(disputaId);
            if (disputa is null) return _localizer["UploadLitigioDossierInvalido"].Value;
            if (disputa.Estado >= 5) return _localizer["ApiDisputaDocumentosLeitura"].Value;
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
                return BadRequest(_localizer["UploadSemFicheiros"].Value);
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
                        return BadRequest(_localizer["UploadFicheiroInvalido"].Value);
                    }

                    if (file.Length > MaxFileSize)
                    {
                        return BadRequest(_localizer["UploadLitigioLimite20MB"].Value);
                    }

                    var filename = ContentDispositionHeaderValue
                            .Parse(file.ContentDisposition)
                            ?.FileName
                            ?.Trim('"');

                    if (string.IsNullOrWhiteSpace(filename))
                    {
                        return BadRequest(_localizer["UploadNomeFicheiroInvalido"].Value);
                    }

                    var safeName = SafePath.FileName(filename);
                    if (!AllowedExtensions.Contains(Path.GetExtension(safeName)))
                    {
                        return BadRequest(_localizer["UploadLitigioTipoNaoPermitido"].Value);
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

                return Ok(new { Size = size, Message = _localizer["UploadFicheiroEnviado"].Value });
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
                    return BadRequest(_localizer["UploadSemFicheirosRemocao"].Value);
                }

                var root = SafePath.CombineContained(
                    _hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath,
                    "uploads", "litigios", disputaId.ToString());
                var filename = SafePath.CombineContained(root, SafePath.FileName(uploadFiles[0].FileName));

                if (System.IO.File.Exists(filename))
                {
                    System.IO.File.Delete(filename);
                    return Ok(new { Message = _localizer["UploadFicheiroRemovido"].Value });
                }

                return NotFound(_localizer["UploadFicheiroNaoEncontrado"].Value);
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
