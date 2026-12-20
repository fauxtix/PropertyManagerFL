using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Infrastructure.Security;
using System.Net.Http.Headers;

namespace PropertyManagerFL.UI.Controllers
{
    [Route("api/[controller]")]
    public class UploadPropertiesController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILogger<UploadPropertiesController> _logger;
        private readonly IStringLocalizer<App> _localizer;

        public UploadPropertiesController(IWebHostEnvironment hostingEnvironment, ILogger<UploadPropertiesController> logger, IStringLocalizer<App> localizer)
        {
            _hostingEnvironment = hostingEnvironment ?? throw new ArgumentNullException(nameof(hostingEnvironment));
            _logger = logger;
            _localizer = localizer;
        }

        [HttpPost("[action]")]
        public IActionResult Save(IList<IFormFile> uploadFiles)
        {
            if (uploadFiles == null || uploadFiles.Count == 0)
            {
                return BadRequest(_localizer["UploadSemFicheiros"].Value);
            }

            long size = 0;
            try
            {
                foreach (var file in uploadFiles)
                {
                    if (file == null || file.Length == 0)
                    {
                        return BadRequest(_localizer["UploadFicheiroInvalido"].Value);
                    }

                    var filename = ContentDispositionHeaderValue
                            .Parse(file.ContentDisposition)
                            ?.FileName
                            ?.Trim('"');

                    if (string.IsNullOrWhiteSpace(filename))
                    {
                        return BadRequest(_localizer["UploadNomeFicheiroInvalido"].Value);
                    }

                    var root = SafePath.CombineContained(
                        _hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath, "uploads", "properties");
                    Directory.CreateDirectory(root);
                    var filenameToCopy = SafePath.CombineContained(root, SafePath.FileName(filename));
                    size += file.Length;

                    if (!System.IO.File.Exists(filenameToCopy))
                    {
                        //FileStream filestream = new FileStream(filenameToCopy, FileMode.Create, FileAccess.Write);
                        //// Calls the OpenReadStream method on the uploaded file to get a read stream
                        //await file.File.OpenReadStream(long.MaxValue).CopyToAsync(filestream);
                        //filestream.Close();

                        using (FileStream fs = System.IO.File.Create(filenameToCopy))
                        {
                            file.CopyTo(fs);
                            fs.Flush();
                        }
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
        public IActionResult Remove(IList<IFormFile> uploadFiles)
        {
            try
            {
                if (uploadFiles == null || uploadFiles.Count == 0 || uploadFiles[0] == null)
                {
                    return BadRequest(_localizer["UploadSemFicheirosRemocao"].Value);
                }

                var root = Path.Combine(_hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath, "uploads", "properties");
                var filename = SafePath.CombineContained(root, SafePath.FileName(uploadFiles[0].FileName));

                if (System.IO.File.Exists(filename))
                {
                    System.IO.File.Delete(filename);
                    return Ok(new { Message = _localizer["UploadFicheiroRemovido"].Value });
                }
                else
                {
                    return NotFound(_localizer["UploadFicheiroNaoEncontrado"].Value);
                }
            }
            catch (Exception e)
            {
                return HandleErrorResponse("Error removing file", e);
            }
        }

        private IActionResult HandleErrorResponse(string reasonPhrase, Exception exception)
        {
            _logger.LogError(exception, "UploadProperties: {Reason}", reasonPhrase);
            Response.Clear();
            Response.StatusCode = 500; // Internal Server Error
            var httpResponseFeature = Response.HttpContext.Features.Get<IHttpResponseFeature>();

            if (httpResponseFeature != null)
            {
                httpResponseFeature.ReasonPhrase = reasonPhrase;
            }

            return Json(new { ErrorMessage = reasonPhrase });
        }
    }
}
