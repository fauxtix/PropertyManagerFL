using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.Api.Helpers;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.ViewModels.MailMerge;
using PropertyManagerFL.Infrastructure.Security;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailMergeController : ControllerBase
    {
        private readonly ILogger<MailMergeController> _logger;
        private readonly IWebHostEnvironment _environment;


        public MailMergeController(ILogger<MailMergeController> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        [HttpPost("MailMergeDocument")]
        public IActionResult MailMergeDocument([FromBody] MailMergeModel model)
        {
            string Abreviatura_DocGerado = "";
            string PastaDestino = "";

            var location = GetControllerActionNames();
            try
            {
                switch (model.TipoDocumentoEmitido)
                {
                    case DocumentoEmitido.ContratoArrendamento:
                        Abreviatura_DocGerado = "Ctr";
                        PastaDestino = "Contratos";
                        break;
                    case DocumentoEmitido.AtualizacaoRendas:
                        Abreviatura_DocGerado = "ActR";
                        PastaDestino = "AtualizacaoRendas";
                        break;
                    case DocumentoEmitido.OposicaoRenovacaoContrato:
                        Abreviatura_DocGerado = "OpoRC";
                        PastaDestino = "OposicaoRenovacaoContrato";
                        break;
                    case DocumentoEmitido.RendasEmAtraso:
                        Abreviatura_DocGerado = "RenA";
                        PastaDestino = "RendasAtraso";
                        break;
                }
                string? extension = Path.GetExtension(model.WordDocument);
                string result = "";
                string sRestFilename = "";

                string sPathDocs = Path.Combine(_environment.ContentRootPath, "Reports", "Docs");
                if (!sPathDocs.EndsWith(@"\"))
                    sPathDocs += @"\";

                string sDir2Save = sPathDocs;

                if (!Directory.Exists(Path.Combine(sPathDocs, PastaDestino)))
                    Directory.CreateDirectory(Path.Combine(sPathDocs, PastaDestino));

                sDir2Save = Path.Combine(sPathDocs, PastaDestino);


                if (model.SaveFile)
                {
                    sRestFilename = "_" + model.CodContrato.ToString() + "_" + DateTime.Now.ToString("ddMMyyyyHHmm");
                    result = Path.Combine(sDir2Save, Abreviatura_DocGerado + sRestFilename);
                }
                string outputPDF = result + ".pdf";
                string outputWord = result;

                var templateRoot = Path.Combine(_environment.ContentRootPath, "Reports", "Docs");
                var requestedTemplate = SafePath.FileName(model.WordDocument);
                var templateFileName = SafePath.FileName(
                    DocumentCulture.ResolveTemplateName(model.WordDocument, model.Culture));

                _logger.LogInformation(
                    "MailMerge: cultura={Culture}; template pedido={RequestedTemplate}; template resolvido={Template}",
                    model.Culture, requestedTemplate, templateFileName);

                string sSourceDoc = SafePath.CombineContained(templateRoot, templateFileName);
                if (!System.IO.File.Exists(sSourceDoc) &&
                    !string.Equals(templateFileName, requestedTemplate, StringComparison.OrdinalIgnoreCase))
                {
                    // Compatibilidade com instalações que ainda tenham apenas o template base sem sufixo.
                    sSourceDoc = SafePath.CombineContained(templateRoot, requestedTemplate);
                }

                if (!System.IO.File.Exists(sSourceDoc))
                {
                    _logger.LogWarning("MailMerge template ({Template}) not found", templateFileName);
                    return BadRequest($"Template do documento não encontrado ({templateFileName}). Verifique, p.f.");
                }

                FileStream fileStreamPath = new FileStream(sSourceDoc, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                WordDocument document = new WordDocument(fileStreamPath, FormatType.Dotx);

                // O fiador é opcional. Remover o bloco completo (identificação,
                // preâmbulo, cláusula, declaração e assinatura) antes do mail merge,
                // enquanto os campos NomeOutorgante_3 ainda identificam o bloco.
                if (model.TipoDocumentoEmitido == DocumentoEmitido.ContratoArrendamento &&
                    !model.HasGuarantor)
                {
                    ContractDocumentProcessor.RemoveGuarantorContent(document);
                }

                document.MailMerge.Execute(model.MergeFields!, model.ValuesFields!);

                // As versões traduzidas são traduções de cortesia: a versão
                // portuguesa prevalece. A emissão normal é sempre em português,
                // mas se algum fluxo pedir outra cultura o documento é marcado.
                CourtesyTranslation.Apply(document, model.Culture);

                outputWord = outputWord.Replace(@"\\\", @"\").Replace(@"\\", @"\");
                outputWord += ".docx";
                using (FileStream outFileStreamPath = new FileStream(outputWord, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite))
                {
                    document.Save(outFileStreamPath, FormatType.Docx);
                    document.Close();
                    document.Dispose();
                }

                // Alguns templates têm campos que o mail merge não substitui
                // (nomeadamente NIF_Outorgante_3). Resolver os placeholders antes do PDF.
                var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                    outputWord, model.MergeFields, model.ValuesFields);
                if (replaced > 0)
                {
                    _logger.LogInformation(
                        "MailMerge: {Count} placeholder(s) resolvido(s) no documento gerado",
                        replaced);
                }

                GeneratePDF_FromDocx(outputWord, outputPDF);

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                return Ok(outputWord);
            }
            catch (Exception e)
            {
                return InternalError($"{location}: {e.Message} - {e.InnerException}");
            }
        }

        [HttpPost("PreviewDocument")]
        public IActionResult PreviewDocument([FromBody] MailMergePreviewModel model)
        {
            var location = GetControllerActionNames();
            try
            {
                if (model is null || string.IsNullOrWhiteSpace(model.TemplateBase64))
                    return BadRequest("Modelo de carta não fornecido.");

                string[] fields = model.MergeFields ?? Array.Empty<string>();
                string[] values = model.ValuesFields ?? Array.Empty<string>();
                if (fields.Length != values.Length)
                    return BadRequest("A quantidade de campos e valores não coincide.");

                byte[] templateBytes = Convert.FromBase64String(model.TemplateBase64);
                using MemoryStream templateStream = new(templateBytes);
                using WordDocument document = new(templateStream, FormatType.Dotx);
                document.MailMerge.Execute(fields, values);

                // A pré-visualização deve refletir o documento emitido: os
                // placeholders que o mail merge não resolve (texto simples,
                // campos malformados ou divididos por runs) são substituídos.
                using MemoryStream mergedStream = new();
                document.Save(mergedStream, FormatType.Docx);
                mergedStream.Position = 0;
                var replaced = ContractDocumentProcessor.ReplaceUnresolvedPlaceholders(
                    mergedStream, fields, values);
                if (replaced > 0)
                {
                    _logger.LogInformation(
                        "MailMerge: {Count} placeholder(s) resolvido(s) na pré-visualização",
                        replaced);
                }

                mergedStream.Position = 0;
                using WordDocument mergedDocument = new(mergedStream, FormatType.Docx);

                // A pré-visualização de um idioma que não seja português é uma
                // tradução de cortesia e tem de mostrar a marca de água e o
                // rodapé. Em português o documento fica sem marca.
                CourtesyTranslation.Apply(mergedDocument, model.Culture);

                using DocIORenderer renderer = new();
                using PdfDocument pdfDocument = renderer.ConvertToPDF(mergedDocument);
                using MemoryStream pdfStream = new();
                pdfDocument.Save(pdfStream);

                return File(pdfStream.ToArray(), "application/pdf", "pre-visualizacao.pdf");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "{Location}: falha na pré-visualização do modelo", location);
                return InternalError($"{location}: {e.Message} - {e.InnerException}");
            }
        }

        private bool GeneratePDF_FromDocx(string docWord, string docWordPDF)
        {
            try
            {
                FileStream docStream = new FileStream(docWord, FileMode.Open, FileAccess.Read);
                WordDocument wordDocument = new WordDocument(docStream, FormatType.Automatic);
                DocIORenderer render = new DocIORenderer();
                PdfDocument pdfDocument = render.ConvertToPDF(wordDocument);


                //Set page size~(não funciona...)
                pdfDocument.PageSettings.Size = PdfPageSize.A4;

                FileStream outFileStreamPath = new FileStream(docWordPDF, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);

                pdfDocument.Save(outFileStreamPath);

                //Process.Start(docWordPDF);
                pdfDocument.Close(true);
                wordDocument.Close();

                if (wordDocument != null)
                {
                    wordDocument.Dispose();
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                return true;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        private string GetControllerActionNames()
        {
            var controller = ControllerContext.ActionDescriptor.ControllerName;
            var action = ControllerContext.ActionDescriptor.ActionName;

            return $"{controller} - {action}";
        }

        private ObjectResult InternalError(string message)
        {
            _logger.LogError(message);
            return StatusCode(500, "Algo de errado ocorreu. Contacte o Administrador");
        }
    }
}
