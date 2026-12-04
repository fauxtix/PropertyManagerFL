using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.ViewModels.MailMerge;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.UI.Services.ClientApi;

namespace PropertyManagerFL.UI.ApiWrappers
{
    public class WrapperMailMerge : IMailMergeService
    {

        private readonly IConfiguration _env;
        private readonly ILogger<WrapperMailMerge> _logger;
        private readonly string? _uri;
        private readonly HttpClient _httpClient;
        private readonly HttpClientConfigurationService _httpClientConfigService;


        public WrapperMailMerge(IConfiguration env, ILogger<WrapperMailMerge> logger, HttpClient httpClient, HttpClientConfigurationService httpClientConfigService)
        {
            _env = env;
            _uri = $"{_env["BaseUrl"]}/MailMerge";

            _logger = logger;
            _httpClient = httpClient;
            _httpClientConfigService = httpClientConfigService;
            _httpClientConfigService.ConfigureHttpClient(_httpClient);
        }

        public async Task<string> MailMergeLetter(MailMergeModel model)
        {
            try
            {
                using var response = await _httpClient.PostAsJsonAsync($"{_uri}/MailMergeDocument", model);
                var resultString = await response.Content.ReadAsStringAsync();

                // Um 4xx/5xx devolve o texto da API ("Algo de errado ocorreu..."), não o caminho do
                // documento. Sem esta verificação o chamador tratava-o como documento gerado e
                // registava o contrato como emitido com um caminho inválido.
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "MailMerge falhou. Template={Template}; Contrato={Contrato}; Status={Status}; Resposta={Response}",
                        model.WordDocument, model.CodContrato, (int)response.StatusCode,
                        resultString.Length > 500 ? resultString[..500] : resultString);
                    return string.Empty;
                }

                resultString = resultString.Replace("\"", "").Replace("\\\\", "\\");
                return resultString.Trim();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MailMerge falhou. Template={Template}; Contrato={Contrato}",
                    model.WordDocument, model.CodContrato);
                return string.Empty;
            }
        }
    }
}
