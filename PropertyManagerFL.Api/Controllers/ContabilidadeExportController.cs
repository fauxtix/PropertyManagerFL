using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Contabilidade;

namespace PropertyManagerFL.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContabilidadeExportController : ControllerBase
{
    private readonly IContabilidadeExportService _service;
    private readonly ILogger<ContabilidadeExportController> _logger;

    public ContabilidadeExportController(
        IContabilidadeExportService service,
        ILogger<ContabilidadeExportController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("Perfis")]
    public async Task<IActionResult> GetPerfis()
    {
        try
        {
            return Ok(await _service.GetPerfis());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetPerfis failed");
            return StatusCode(500, "ContabApiErroCarregarPerfis");
        }
    }

    [HttpPost("Perfis")]
    public async Task<IActionResult> SavePerfil([FromBody] ExportacaoContabilPerfilVM perfil)
    {
        try
        {
            if (perfil is null) return BadRequest("ContabPerfilInvalido");
            var id = await _service.SavePerfil(perfil);
            return Ok(id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SavePerfil failed");
            return StatusCode(500, "ContabApiErroGuardarPerfil");
        }
    }

    [HttpDelete("Perfis/{id:int}")]
    public async Task<IActionResult> DeletePerfil(int id)
    {
        try
        {
            await _service.DeletePerfil(id);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeletePerfil failed");
            return StatusCode(500, "ContabApiErroEliminarPerfil");
        }
    }

    [HttpGet("OpcoesMapeamento")]
    public async Task<IActionResult> GetOpcoesMapeamento()
    {
        try
        {
            return Ok(await _service.GetOpcoesMapeamento());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetOpcoesMapeamento failed");
            return StatusCode(500, "ContabApiErroCarregarOrigens");
        }
    }

    [HttpGet("Lotes")]
    public async Task<IActionResult> GetLotes([FromQuery] int take = 50)
    {
        try
        {
            return Ok(await _service.GetLotes(take));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetLotes failed");
            return StatusCode(500, "ContabApiErroCarregarLotes");
        }
    }

    [HttpPost("Preview")]
    public async Task<IActionResult> Preview([FromBody] ContabilidadeExportFiltro filtro)
    {
        try
        {
            if (filtro is null) return BadRequest("ContabPedidoExportacaoInvalido");
            return Ok(await _service.PreviewAsync(filtro));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Preview accounting export failed");
            return StatusCode(500, "ContabApiErroPreVisualizar");
        }
    }

    [HttpPost("Exportar")]
    public async Task<IActionResult> Exportar([FromBody] ContabilidadeExportFiltro filtro)
    {
        try
        {
            if (filtro is null) return BadRequest("ContabPedidoExportacaoInvalido");

            var result = await _service.ExportarAsync(filtro);
            if (!result.Sucesso)
                return BadRequest(result.Erro ?? "ContabErroExportar");

            return File(
                result.Conteudo ?? Array.Empty<byte>(),
                result.ContentType ?? "application/octet-stream",
                result.FileName ?? "exportacao_contabil.csv");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Export accounting failed");
            return StatusCode(500, "ContabApiErroGerarExportacao");
        }
    }
}
