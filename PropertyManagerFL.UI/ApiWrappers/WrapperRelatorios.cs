using System.Net.Http.Json;
using Newtonsoft.Json;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.Application.ViewModels.Relatorios;
using PropertyManagerFL.UI.Services.ClientApi;

namespace PropertyManagerFL.UI.ApiWrappers;

public class WrapperRelatorios : IRelatoriosService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WrapperRelatorios> _logger;
    private readonly HttpClientConfigurationService _httpClientConfigService;
    private readonly string _url;

    public WrapperRelatorios(
        HttpClient httpClient,
        ILogger<WrapperRelatorios> logger,
        IConfiguration env,
        HttpClientConfigurationService httpClientConfigService)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClientConfigService = httpClientConfigService;
        _url = $"{env["BaseUrl"]}/Relatorios";
        _httpClientConfigService.ConfigureHttpClient(_httpClient);
    }

    public async Task<IEnumerable<RentRollVM>> GetRentRoll()
    {
        using var response = await _httpClient.GetAsync($"{_url}/RentRoll");
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
        }
        var data = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<RentRollVM>>(data) ?? new();
    }

    public async Task<MapaAnualResultadoVM> GetMapaAnual(int ano)
    {
        using var response = await _httpClient.GetAsync($"{_url}/MapaAnual/{ano}");
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
        }
        var data = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<MapaAnualResultadoVM>(data) ?? new MapaAnualResultadoVM { Ano = ano };
    }

    public async Task<IEnumerable<FracaoAvaliacaoVM>> GetAvaliacoes(int? idFracao = null)
    {
        var url = idFracao.HasValue ? $"{_url}/Avaliacoes?idFracao={idFracao.Value}" : $"{_url}/Avaliacoes";
        using var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
        }
        var data = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<FracaoAvaliacaoVM>>(data) ?? new();
    }

    public async Task<int> InsertAvaliacao(FracaoAvaliacaoInputVM input)
    {
        using var response = await _httpClient.PostAsJsonAsync($"{_url}/Avaliacoes", input);
        await EnsureSuccessAsync(response);
        var content = await response.Content.ReadAsStringAsync();
        return int.TryParse(content, out var id) ? id : 0;
    }

    public async Task UpdateAvaliacao(int id, FracaoAvaliacaoInputVM input)
    {
        using var response = await _httpClient.PutAsJsonAsync($"{_url}/Avaliacoes/{id}", input);
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteAvaliacao(int id)
    {
        using var response = await _httpClient.DeleteAsync($"{_url}/Avaliacoes/{id}");
        await EnsureSuccessAsync(response);
    }

    public async Task<PortfolioDashboardVM> GetDashboard(int ano)
    {
        using var response = await _httpClient.GetAsync($"{_url}/Dashboard/{ano}");
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
        }
        var data = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<PortfolioDashboardVM>(data) ?? new PortfolioDashboardVM { Ano = ano };
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var content = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? response.ReasonPhrase : content.Trim('"'));
    }
}
