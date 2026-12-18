using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.ViewModels.Relatorios;

namespace PropertyManagerFL.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatoriosRepository _repo;
    private readonly ILogger<RelatoriosController> _logger;

    public RelatoriosController(IRelatoriosRepository repo, ILogger<RelatoriosController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet("RentRoll")]
    public async Task<IActionResult> GetRentRoll()
    {
        try
        {
            return Ok(await _repo.GetRentRollAsync());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetRentRoll failed");
            return StatusCode(500, "Não foi possível carregar o rent roll.");
        }
    }

    [HttpGet("MapaAnual/{ano:int}")]
    public async Task<IActionResult> GetMapaAnual(int ano)
    {
        if (ano < 1900 || ano > 2200)
            return BadRequest("Ano inválido.");

        try
        {
            return Ok(await _repo.GetMapaAnualAsync(ano));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetMapaAnual failed");
            return StatusCode(500, "Não foi possível carregar o mapa anual.");
        }
    }

    [HttpGet("Avaliacoes")]
    public async Task<IActionResult> GetAvaliacoes([FromQuery] int? idFracao = null)
    {
        try
        {
            return Ok(await _repo.GetAvaliacoesAsync(idFracao));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetAvaliacoes failed");
            return StatusCode(500, "Não foi possível carregar as avaliações.");
        }
    }

    [HttpPost("Avaliacoes")]
    public async Task<IActionResult> InsertAvaliacao([FromBody] FracaoAvaliacaoInputVM input)
    {
        var error = ValidateAvaliacao(input);
        if (error is not null) return BadRequest(error);

        try
        {
            var id = await _repo.InsertAvaliacaoAsync(input);
            return Ok(id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "InsertAvaliacao failed");
            return StatusCode(500, "Não foi possível guardar a avaliação.");
        }
    }

    [HttpPut("Avaliacoes/{id:int}")]
    public async Task<IActionResult> UpdateAvaliacao(int id, [FromBody] FracaoAvaliacaoInputVM input)
    {
        var error = ValidateAvaliacao(input);
        if (error is not null) return BadRequest(error);

        try
        {
            var updated = await _repo.UpdateAvaliacaoAsync(id, input);
            return updated ? Ok() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateAvaliacao failed");
            return StatusCode(500, "Não foi possível atualizar a avaliação.");
        }
    }

    [HttpDelete("Avaliacoes/{id:int}")]
    public async Task<IActionResult> DeleteAvaliacao(int id)
    {
        try
        {
            var deleted = await _repo.DeleteAvaliacaoAsync(id);
            return deleted ? Ok() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteAvaliacao failed");
            return StatusCode(500, "Não foi possível eliminar a avaliação.");
        }
    }

    [HttpGet("Dashboard/{ano:int}")]
    public async Task<IActionResult> GetDashboard(int ano)
    {
        if (ano < 1900 || ano > 2200)
            return BadRequest("Ano inválido.");

        try
        {
            return Ok(await _repo.GetDashboardAsync(ano));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetDashboard failed");
            return StatusCode(500, "Não foi possível carregar o resumo da carteira.");
        }
    }

    private static string? ValidateAvaliacao(FracaoAvaliacaoInputVM? input)
    {
        if (input is null) return "Dados da avaliação inválidos.";
        if (input.ID_Fracao <= 0) return "Selecione uma fração.";
        if (input.DataAvaliacao == default) return "Indique a data da avaliação.";
        if (input.DataAvaliacao.Year < 1900 || input.DataAvaliacao.Year > 2200) return "Data da avaliação inválida.";
        if (input.Valor <= 0) return "Indique um valor de avaliação superior a zero.";
        if (input.Avaliador is not null && input.Avaliador.Trim().Length > 150) return "O nome do avaliador não pode exceder 150 caracteres.";
        if (input.Notas is not null && input.Notas.Trim().Length > 1000) return "As notas não podem exceder 1000 caracteres.";
        return null;
    }
}
