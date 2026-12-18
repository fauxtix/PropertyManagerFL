using System.Net.Http.Json;
using Newtonsoft.Json;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.UI.Services.ClientApi;

namespace PropertyManagerFL.UI.ApiWrappers;

public class WrapperContabilidadeExport : IContabilidadeExportService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WrapperContabilidadeExport> _logger;
    private readonly HttpClientConfigurationService _httpClientConfigService;
    private readonly string _url;

    public WrapperContabilidadeExport(
        HttpClient httpClient,
        ILogger<WrapperContabilidadeExport> logger,
        IConfiguration env,
        HttpClientConfigurationService httpClientConfigService)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClientConfigService = httpClientConfigService;
        _url = $"{env["BaseUrl"]}/ContabilidadeExport";
        _httpClientConfigService.ConfigureHttpClient(_httpClient);
    }

    public async Task<List<ExportacaoContabilPerfilVM>> GetPerfis()
    {
        try
        {
            return await GetRequiredAsync<List<ExportacaoContabilPerfilVM>>("Perfis") ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ContabilidadeExport GET Perfis");
            return new();
        }
    }

    public async Task<int> SavePerfil(ExportacaoContabilPerfilVM perfil)
    {
        using var response = await _httpClient.PostAsJsonAsync($"{_url}/Perfis", perfil);
        await EnsureSuccessAsync(response);
        var content = await response.Content.ReadAsStringAsync();
        return int.TryParse(content, out var id) ? id : 0;
    }

    public async Task DeletePerfil(int id)
    {
        using var response = await _httpClient.DeleteAsync($"{_url}/Perfis/{id}");
        await EnsureSuccessAsync(response);
    }

    public async Task<List<OrigemMapeamentoVM>> GetOpcoesMapeamento()
    {
        try
        {
            return await GetRequiredAsync<List<OrigemMapeamentoVM>>("OpcoesMapeamento") ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ContabilidadeExport GET OpcoesMapeamento");
            return new();
        }
    }

    public async Task<List<ExportacaoContabilLoteVM>> GetLotes(int take = 50)
    {
        try
        {
            return await GetRequiredAsync<List<ExportacaoContabilLoteVM>>($"Lotes?take={take}") ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ContabilidadeExport GET Lotes");
            return new();
        }
    }

    public async Task<ExportacaoContabilPreviewVM> PreviewAsync(ContabilidadeExportFiltro filtro)
    {
        using var response = await _httpClient.PostAsJsonAsync($"{_url}/Preview", filtro);
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
        }

        var data = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<ExportacaoContabilPreviewVM>(data) ?? new();
    }

    public async Task<ContabilidadeExportResultadoVM> ExportarAsync(ContabilidadeExportFiltro filtro)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync($"{_url}/Exportar", filtro);
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return new ContabilidadeExportResultadoVM
                {
                    Erro = string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase ?? "Não foi possível exportar." : message.Trim('"')
                };
            }

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                           ?? response.Content.Headers.ContentDisposition?.FileName
                           ?? "exportacao_contabil";
            fileName = fileName.Trim('"');
            var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";

            return new ContabilidadeExportResultadoVM
            {
                FileName = fileName,
                ContentType = contentType,
                Conteudo = bytes
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ContabilidadeExport POST Exportar");
            return new ContabilidadeExportResultadoVM { Erro = "Não foi possível contactar a API para exportar os dados." };
        }
    }

    private async Task<T?> GetRequiredAsync<T>(string action)
    {
        using var response = await _httpClient.GetAsync($"{_url}/{action}");
        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
        }

        var data = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(data);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var content = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(content) ? response.ReasonPhrase : content.Trim('"'));
    }
}
