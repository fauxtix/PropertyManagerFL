using Newtonsoft.Json;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.UI.Services.ClientApi;
using System.Text;

namespace PropertyManagerFL.UI.ApiWrappers
{
    public class WrapperDisputas : IDisputaService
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

        public async Task<IEnumerable<DisputaVM>> GetAll()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetAll");
                if (!response.IsSuccessStatusCode) return Enumerable.Empty<DisputaVM>();
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<DisputaVM>>(data) ?? Enumerable.Empty<DisputaVM>();
            }
            catch (Exception ex) { _logger.LogError(ex, "GetAll disputas"); return Enumerable.Empty<DisputaVM>(); }
        }

        public async Task<DisputaVM?> GetById(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetById/{id}");
                if (!response.IsSuccessStatusCode) return null;
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<DisputaVM>(data);
            }
            catch (Exception ex) { _logger.LogError(ex, "GetById disputa"); return null; }
        }

        public async Task<IEnumerable<DisputaVM>> GetByFracao(int idFracao)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetByFracao/{idFracao}");
                if (!response.IsSuccessStatusCode) return Enumerable.Empty<DisputaVM>();
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<DisputaVM>>(data) ?? Enumerable.Empty<DisputaVM>();
            }
            catch (Exception ex) { _logger.LogError(ex, "GetByFracao disputas"); return Enumerable.Empty<DisputaVM>(); }
        }

        public async Task<DisputaVM?> GetAtivaByFracao(int idFracao)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetAtivaByFracao/{idFracao}");
                if (!response.IsSuccessStatusCode) return null;
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<DisputaVM>(data);
            }
            catch { return null; }
        }

        public async Task<DisputaVM?> GetAtivaByArrendamento(int idArrendamento)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetAtivaByArrendamento/{idArrendamento}");
                if (!response.IsSuccessStatusCode) return null;
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<DisputaVM>(data);
            }
            catch { return null; }
        }

        public async Task<int> Insert(DisputaVM disputa)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/Insert", disputa);
            var content = await result.Content.ReadAsStringAsync();
            if (!result.IsSuccessStatusCode) throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task Update(DisputaVM disputa)
        {
            using var result = await _httpClient.PutAsJsonAsync($"{_url}/Update/{disputa.Id}", disputa);
            if (!result.IsSuccessStatusCode)
            {
                var content = await result.Content.ReadAsStringAsync();
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
            }
        }

        public async Task Resolve(int id, DateTime dataResolucao, byte resultado)
        {
            var payload = new { DataResolucao = dataResolucao, Resultado = resultado, TerminarArrendamento = resultado == 2 };
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/Resolve/{id}", payload);
            if (!result.IsSuccessStatusCode)
            {
                var content = await result.Content.ReadAsStringAsync();
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
            }
        }

        public async Task<IEnumerable<DisputaPassoVM>> GetPassos(int idDisputa)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_url}/GetPassos/{idDisputa}");
                if (!response.IsSuccessStatusCode) return Enumerable.Empty<DisputaPassoVM>();
                var data = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<DisputaPassoVM>>(data) ?? Enumerable.Empty<DisputaPassoVM>();
            }
            catch (Exception ex) { _logger.LogError(ex, "GetPassos disputa"); return Enumerable.Empty<DisputaPassoVM>(); }
        }

        public async Task<int> InsertPasso(DisputaPassoVM passo)
        {
            using var result = await _httpClient.PostAsJsonAsync($"{_url}/InsertPasso", passo);
            var content = await result.Content.ReadAsStringAsync();
            if (!result.IsSuccessStatusCode) throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
            return int.TryParse(content, out var id) ? id : 0;
        }

        public async Task<int> UpdatePasso(DisputaPassoVM passo)
        {
            using var result = await _httpClient.PutAsJsonAsync($"{_url}/UpdatePasso/{passo.Id}", passo);
            if (!result.IsSuccessStatusCode)
            {
                var content = await result.Content.ReadAsStringAsync();
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
            }
            return 1;
        }

        public async Task<int> DeletePasso(int id)
        {
            using var result = await _httpClient.DeleteAsync($"{_url}/DeletePasso/{id}");
            if (!result.IsSuccessStatusCode)
            {
                var content = await result.Content.ReadAsStringAsync();
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? result.ReasonPhrase : content);
            }
            return 1;
        }
    }
}
