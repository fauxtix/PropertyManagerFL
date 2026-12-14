using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisputasController : ControllerBase
    {
        private readonly IDisputaService _service;
        private readonly IDisputaRepository _repo;
        private readonly IArrendamentoRepository _repoArrendamentos;
        private readonly ILogger<DisputasController> _logger;

        public DisputasController(IDisputaService service, IDisputaRepository repo, IArrendamentoRepository repoArrendamentos, ILogger<DisputasController> logger)
        {
            _service = service;
            _repo = repo;
            _repoArrendamentos = repoArrendamentos;
            _logger = logger;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try { return Ok(await _service.GetAll()); }
            catch (Exception ex) { _logger.LogError(ex, "GetAll disputas failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _service.GetById(id);
                return item is null ? NotFound() : Ok(item);
            }
            catch (Exception ex) { _logger.LogError(ex, "GetById disputa failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetByFracao/{idFracao:int}")]
        public async Task<IActionResult> GetByFracao(int idFracao)
        {
            try { return Ok(await _service.GetByFracao(idFracao)); }
            catch (Exception ex) { _logger.LogError(ex, "GetByFracao disputas failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetAtivaByFracao/{idFracao:int}")]
        public async Task<IActionResult> GetAtivaByFracao(int idFracao)
        {
            try
            {
                var item = await _service.GetAtivaByFracao(idFracao);
                return item is null ? NotFound() : Ok(item);
            }
            catch (Exception ex) { _logger.LogError(ex, "GetAtivaByFracao failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetAtivaByArrendamento/{idArrendamento:int}")]
        public async Task<IActionResult> GetAtivaByArrendamento(int idArrendamento)
        {
            try
            {
                var item = await _service.GetAtivaByArrendamento(idArrendamento);
                return item is null ? NotFound() : Ok(item);
            }
            catch (Exception ex) { _logger.LogError(ex, "GetAtivaByArrendamento failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> Insert([FromBody] DisputaVM disputa)
        {
            try
            {
                if (disputa is null || disputa.Id_Fracao <= 0) return BadRequest("Dados inválidos.");
                if (string.IsNullOrWhiteSpace(disputa.Motivo) || disputa.Motivo.Trim().Length > 200)
                    return BadRequest("O motivo é obrigatório e não pode exceder 200 caracteres.");
                if (disputa.Notas is { Length: > 2000 })
                    return BadRequest("As observações não podem exceder 2000 caracteres.");

                var dataInicio = disputa.DataInicio.Date;
                if (dataInicio == default) return BadRequest("A data de início do litígio é obrigatória.");
                if (dataInicio > DateTime.Today) return BadRequest("A data de início do litígio não pode ser futura.");

                var existing = await _service.GetAtivaByFracao(disputa.Id_Fracao);
                if (existing is not null) return Conflict("Já existe um litígio aberto para esta fração.");

                // Só faz sentido para fração alugada/arrendamento ativo; validar levemente
                if (!disputa.Id_Arrendamento.HasValue || disputa.Id_Arrendamento <= 0)
                    return BadRequest("O arrendamento é obrigatório.");
                var lease = await _repoArrendamentos.GetArrendamento_ById(disputa.Id_Arrendamento.Value);
                if (lease is null) return BadRequest("Arrendamento inválido.");
                if (lease.ID_Fracao != disputa.Id_Fracao) return BadRequest("Arrendamento não pertence à fração.");
                if (dataInicio < lease.Data_Inicio.Date)
                    return BadRequest("A data de início do litígio não pode ser anterior ao início do arrendamento.");

                var id = await _service.Insert(disputa);
                if (id <= 0) return BadRequest("Não foi possível criar o litígio.");
                return Ok(id);
            }
            catch (Exception ex) { _logger.LogError(ex, "Insert disputa failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DisputaVM disputa)
        {
            try
            {
                if (disputa is null || id != disputa.Id) return BadRequest();
                if (string.IsNullOrWhiteSpace(disputa.Motivo) || disputa.Motivo.Trim().Length > 200)
                    return BadRequest("O motivo é obrigatório e não pode exceder 200 caracteres.");
                if (disputa.Notas is { Length: > 2000 })
                    return BadRequest("As observações não podem exceder 2000 caracteres.");

                var current = await _repo.GetByIdAsync(id);
                if (current is null) return NotFound();
                if (current.Estado != 1) return Conflict("Litígio já resolvido: os dados são apenas de leitura.");

                var dataInicio = disputa.DataInicio.Date;
                if (dataInicio == default) return BadRequest("A data de início do litígio é obrigatória.");
                if (dataInicio > DateTime.Today) return BadRequest("A data de início do litígio não pode ser futura.");

                var passos = (await _repo.GetPassosAsync(id)).ToList();
                if (passos.Count > 0 && dataInicio > passos.Min(p => p.Data).Date)
                    return BadRequest("A data de início do litígio não pode ser posterior ao passo mais antigo já registado.");

                if (current.Id_Arrendamento is > 0)
                {
                    var lease = await _repoArrendamentos.GetArrendamento_ById(current.Id_Arrendamento.Value);
                    if (lease is not null && dataInicio < lease.Data_Inicio.Date)
                        return BadRequest("A data de início do litígio não pode ser anterior ao início do arrendamento.");
                }

                await _service.Update(disputa);
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "Update disputa failed"); return StatusCode(500, ex.Message); }
        }

        public class ResolveDisputaRequest
        {
            public DateTime DataResolucao { get; set; } = DateTime.Today;
            public byte Resultado { get; set; } // 1=MantemAlugada 2=FicouLivre
            public bool TerminarArrendamento { get; set; }
            public DateTime? LeaveDate { get; set; }
            public string? Reason { get; set; }
            public string? Notes { get; set; }
        }

        [HttpPost("Resolve/{id:int}")]
        public async Task<IActionResult> Resolve(int id, [FromBody] ResolveDisputaRequest request)
        {
            try
            {
                var disputa = await _repo.GetByIdAsync(id);
                if (disputa is null) return NotFound();
                if (disputa.Estado != 1) return Conflict("Litígio já resolvido.");
                if (request.Resultado is not (1 or 2)) return BadRequest("Resultado inválido.");

                var dataResolucao = request.DataResolucao == default ? DateTime.Today : request.DataResolucao.Date;
                if (dataResolucao < disputa.DataInicio.Date)
                    return BadRequest("A data de resolução não pode ser anterior à data de início do litígio.");
                if (dataResolucao > DateTime.Today)
                    return BadRequest("A data de resolução não pode ser futura.");
                var passos = (await _repo.GetPassosAsync(id)).ToList();
                if (passos.Count > 0 && dataResolucao < passos.Max(p => p.Data).Date)
                    return BadRequest("A data de resolução não pode ser anterior ao último passo registado.");

                if (request.Resultado == 2)
                {
                    // "Ficou livre" => deve passar pelo término de arrendamento existente (não flip direto).
                    if (disputa.Id_Arrendamento is null || disputa.Id_Arrendamento <= 0)
                        return BadRequest("Para ficar livre é necessário indicar/ter um arrendamento associado para terminar.");
                    var leaveDate = request.LeaveDate ?? dataResolucao;
                    var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Litígio resolvido - fração ficou livre" : request.Reason!;
                    var endResult = await _repoArrendamentos.EndLeaseAsync(disputa.Id_Arrendamento.Value, leaveDate, reason, request.Notes, null);
                    if (!endResult.Success)
                        return BadRequest(endResult.Message);
                }

                await _service.Resolve(id, dataResolucao, request.Resultado);
                return Ok();
            }
            catch (Exception ex) { _logger.LogError(ex, "Resolve disputa failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetPassos/{idDisputa:int}")]
        public async Task<IActionResult> GetPassos(int idDisputa)
        {
            try { return Ok(await _service.GetPassos(idDisputa)); }
            catch (Exception ex) { _logger.LogError(ex, "GetPassos failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPost("InsertPasso")]
        public async Task<IActionResult> InsertPasso([FromBody] DisputaPassoVM passo)
        {
            try
            {
                if (passo is null || passo.Id_Disputa <= 0 || string.IsNullOrWhiteSpace(passo.Descricao))
                    return BadRequest("Dados inválidos.");
                if (passo.Descricao.Trim().Length > 1000)
                    return BadRequest("A descrição do passo não pode exceder 1000 caracteres.");

                var disputa = await _repo.GetByIdAsync(passo.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado != 1) return Conflict("Litígio já resolvido: os passos são apenas de leitura.");
                if (passo.Data == default) return BadRequest("A data do passo é obrigatória.");
                if (passo.Data.Date < disputa.DataInicio.Date)
                    return BadRequest("A data do passo não pode ser anterior à data de início do litígio.");

                var id = await _service.InsertPasso(passo);
                if (id <= 0) return Conflict("Litígio já resolvido: os passos são apenas de leitura.");
                return Ok(id);
            }
            catch (Exception ex) { _logger.LogError(ex, "InsertPasso failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPut("UpdatePasso/{id:int}")]
        public async Task<IActionResult> UpdatePasso(int id, [FromBody] DisputaPassoVM passo)
        {
            try
            {
                if (passo is null || id != passo.Id || passo.Id_Disputa <= 0 || string.IsNullOrWhiteSpace(passo.Descricao))
                    return BadRequest("Dados inválidos.");
                if (passo.Descricao.Trim().Length > 1000)
                    return BadRequest("A descrição do passo não pode exceder 1000 caracteres.");

                var disputa = await _repo.GetByIdAsync(passo.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado != 1) return Conflict("Litígio já resolvido: os passos são apenas de leitura.");
                if (passo.Data == default) return BadRequest("A data do passo é obrigatória.");
                if (passo.Data.Date < disputa.DataInicio.Date)
                    return BadRequest("A data do passo não pode ser anterior à data de início do litígio.");

                var affected = await _service.UpdatePasso(passo);
                if (affected == 0) return Conflict("Passo não encontrado ou litígio já resolvido.");
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "UpdatePasso failed"); return StatusCode(500, ex.Message); }
        }

        [HttpDelete("DeletePasso/{id:int}")]
        public async Task<IActionResult> DeletePasso(int id)
        {
            try
            {
                var affected = await _service.DeletePasso(id);
                if (affected == 0) return Conflict("Passo não encontrado ou litígio já resolvido.");
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "DeletePasso failed"); return StatusCode(500, ex.Message); }
        }
    }
}
