using Newtonsoft.Json;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.UI.Services.ClientApi;

namespace PropertyManagerFL.UI.ApiWrappers
{
    public class WrapperDisputas : IDisputaService, IDisputaExportService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _env;
        private readonly ILogger<WrapperDisputas> _logger;
        private readonly HttpClientConfigurationService _httpClientConfigService;
        private readonly string? _url;

        public WrapperDisputas(HttpClient httpClient, ILogger<WrapperDisputas> logger, IConfiguration env, HttpClientConfigurationService httpClientConfigService)
        {
            _httpClient = httpClient;
            _logger = logger;
            _env = env;
            _url = $"{_env["BaseUrl"]}/Disputas";
            _httpClientConfigService = httpClientConfigService;
            _httpClientConfigService.ConfigureHttpClient(_httpClient);
        }

        private async Task<IEnumerable<T>> GetList<T>(string action)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/{action}");
                if (!response.IsSuccessStatusCode) return Enumerable.Empty<T>();
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<T>>(data) ?? Enumerable.Empty<T>();
            }
            catch (Exception ex) { _logger.LogError(ex, "Disputas GET {Action}", action); return Enumerable.Empty<T>(); }
        }

        private async Task<T?> GetItem<T>(string action) where T : class
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/{action}");
                if (!response.IsSuccessStatusCode) return null;
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(data);
            }
            catch (Exception ex) { _logger.LogError(ex, "Disputas GET {Action}", action); return null; }
        }

        private async Task EnsureSuccess(HttpResponseMessage result, string action)
        {
            if (result.IsSuccessStatusCode) return;
            var content = await result.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
        }

        public Task<IEnumerable<DisputaVM>> GetAll() => GetList<DisputaVM>("GetAll");

        public Task<DisputaVM?> GetById(int id) => GetItem<DisputaVM>($"GetById/{id}");

        public Task<IEnumerable<DisputaVM>> GetByFracao(int idFracao) => GetList<DisputaVM>($"GetByFracao/{idFracao}");

        public Task<IEnumerable<DisputaVM>> GetByInquilino(int idInquilino) => GetList<DisputaVM>($"GetByInquilino/{idInquilino}");

        public Task<DisputaVM?> GetAtivaByFracao(int idFracao) => GetItem<DisputaVM>($"GetAtivaByFracao/{idFracao}");

        public Task<DisputaVM?> GetAtivaByArrendamento(int idArrendamento) => GetItem<DisputaVM>($"GetAtivaByArrendamento/{idArrendamento}");

        public Task<DisputaVM?> GetBloqueanteByFracao(int idFracao) => GetItem<DisputaVM>($"GetBloqueanteByFracao/{idFracao}");

        public async Task<LitigioResumoVM> GetResumo()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetResumo");
                if (!response.IsSuccessStatusCode) return new LitigioResumoVM();
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<LitigioResumoVM>(data) ?? new LitigioResumoVM();
            }
            catch (Exception ex) { _logger.LogError(ex, "GetResumo disputas"); return new LitigioResumoVM(); }
        }

        public Task<IEnumerable<LitigioCategoriaVM>> GetCategorias() => GetList<LitigioCategoriaVM>("GetCategorias");

        public async Task<int> InsertCategoria(string descricao)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/InsertCategoria", new { Descricao = descricao });
            await EnsureSuccess(result, "InsertCategoria");
            var content = await result.Content.ReadAsStringAsync();
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task UpdateCategoria(int id, string descricao, bool ativa)
        {
            using var result = await _httpClient.PutAsJsonAsync($"{_url}/UpdateCategoria/{id}", new { Descricao = descricao, Ativa = ativa });
            await EnsureSuccess(result, "UpdateCategoria");
        }

        public async Task<int> Insert(DisputaVM disputa)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/Insert", disputa);
            await EnsureSuccess(result, "Insert");
            var content = await result.Content.ReadAsStringAsync();
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task Update(DisputaVM disputa)
        {
            using var result = await _httpClient.PutAsJsonAsync($"{_url}/Update/{disputa.Id}", disputa);
            await EnsureSuccess(result, "Update");
        }

        public async Task Resolve(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho)
        {
            var payload = new
            {
                DataResolucao = dataResolucao,
                Estado = estado,
                Resultado = resultado,
                NotasFecho = notasFecho
            };
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/Resolve/{id}", payload);
            await EnsureSuccess(result, "Resolve");
        }

        public Task<IEnumerable<DisputaPassoVM>> GetPassos(int idDisputa) => GetList<DisputaPassoVM>($"GetPassos/{idDisputa}");

        public async Task<int> InsertPasso(DisputaPassoVM passo)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/InsertPasso", passo);
            await EnsureSuccess(result, "InsertPasso");
            var content = await result.Content.ReadAsStringAsync();
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task<int> UpdatePasso(DisputaPassoVM passo)
        {
            using var result = await _httpClient.PutAsJsonAsync($"{_url}/UpdatePasso/{passo.Id}", passo);
            await EnsureSuccess(result, "UpdatePasso");
            return 1;
        }

        public async Task<int> AnularPasso(int id, string motivo)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/AnularPasso/{id}", new { Motivo = motivo });
            await EnsureSuccess(result, "AnularPasso");
            return 1;
        }

        public Task<IEnumerable<DisputaAcaoVM>> GetAcoes(int idDisputa) => GetList<DisputaAcaoVM>($"GetAcoes/{idDisputa}");

        public async Task<int> InsertAcao(DisputaAcaoVM acao)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/InsertAcao", acao);
            await EnsureSuccess(result, "InsertAcao");
            var content = await result.Content.ReadAsStringAsync();
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task<int> UpdateAcao(DisputaAcaoVM acao)
        {
            using var result = await _httpClient.PutAsJsonAsync($"{_url}/UpdateAcao/{acao.Id}", acao);
            await EnsureSuccess(result, "UpdateAcao");
            return 1;
        }

        public async Task<int> SetAcaoEstado(int id, byte estado)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/SetAcaoEstado/{id}", new { Estado = estado });
            await EnsureSuccess(result, "SetAcaoEstado");
            return 1;
        }

        public Task<IEnumerable<DisputaDocumentoVM>> GetDocumentos(int idDisputa) => GetList<DisputaDocumentoVM>($"GetDocumentos/{idDisputa}");

        public async Task<int> InsertDocumento(DisputaDocumentoVM documento)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/InsertDocumento", documento);
            await EnsureSuccess(result, "InsertDocumento");
            var content = await result.Content.ReadAsStringAsync();
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task<int> DeleteDocumento(int id)
        {
            using var result = await _httpClient.DeleteAsync($"{_url}/DeleteDocumento/{id}");
            await EnsureSuccess(result, "DeleteDocumento");
            return 1;
        }

        public async Task<byte[]?> ExportPdfAsync(int id)
        {
            try
            {
                var culture = System.Globalization.CultureInfo.CurrentUICulture.Name;
                var response = await _httpClient.GetAsync($"{_url}/ExportPdf/{id}?culture={Uri.EscapeDataString(culture)}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Disputas GET ExportPdf/{Id}", id);
                return null;
            }
        }
    }
}
