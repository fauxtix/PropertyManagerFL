using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.Api.Helpers;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;
using System.Data.SqlClient;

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

        [HttpGet("GetByInquilino/{idInquilino:int}")]
        public async Task<IActionResult> GetByInquilino(int idInquilino)
        {
            try { return Ok(await _service.GetByInquilino(idInquilino)); }
            catch (Exception ex) { _logger.LogError(ex, "GetByInquilino disputas failed"); return StatusCode(500, ex.Message); }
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

        /// <summary>
        /// Dossier aberto que bloqueia a fração (apenas do inquilino/contrato atual).
        /// </summary>
        [HttpGet("GetBloqueanteByFracao/{idFracao:int}")]
        public async Task<IActionResult> GetBloqueanteByFracao(int idFracao)
        {
            try
            {
                var item = await _service.GetBloqueanteByFracao(idFracao);
                return item is null ? NotFound() : Ok(item);
            }
            catch (Exception ex) { _logger.LogError(ex, "GetBloqueanteByFracao failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetResumo")]
        public async Task<IActionResult> GetResumo()
        {
            try { return Ok(await _service.GetResumo()); }
            catch (Exception ex) { _logger.LogError(ex, "GetResumo disputas failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetCategorias")]
        public async Task<IActionResult> GetCategorias()
        {
            try { return Ok(await _service.GetCategorias()); }
            catch (Exception ex) { _logger.LogError(ex, "GetCategorias failed"); return StatusCode(500, ex.Message); }
        }

        public class CategoriaRequest
        {
            public string Descricao { get; set; } = string.Empty;
            public bool Ativa { get; set; } = true;
        }

        [HttpPost("InsertCategoria")]
        public async Task<IActionResult> InsertCategoria([FromBody] CategoriaRequest request)
        {
            try
            {
                if (request is null || string.IsNullOrWhiteSpace(request.Descricao) || request.Descricao.Trim().Length > 100)
                    return BadRequest("Indique a descrição da categoria (máximo 100 caracteres).");
                var id = await _service.InsertCategoria(request.Descricao.Trim());
                if (id <= 0) return Conflict("A categoria já existe.");
                return Ok(id);
            }
            catch (Exception ex) { _logger.LogError(ex, "InsertCategoria failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPut("UpdateCategoria/{id:int}")]
        public async Task<IActionResult> UpdateCategoria(int id, [FromBody] CategoriaRequest request)
        {
            try
            {
                if (request is null || string.IsNullOrWhiteSpace(request.Descricao) || request.Descricao.Trim().Length > 100)
                    return BadRequest("Indique a descrição da categoria (máximo 100 caracteres).");

                var descricao = request.Descricao.Trim();
                var categorias = (await _service.GetCategorias()).ToList();
                var current = categorias.FirstOrDefault(c => c.Id == id);
                if (current is not null)
                {
                    if (categorias.Any(c => c.Id != id && string.Equals(c.Descricao, descricao, StringComparison.OrdinalIgnoreCase)))
                        return Conflict("A categoria já existe.");
                    if (current.Ativa && !request.Ativa && current.EmUso > 0)
                        return Conflict("Categoria em uso num litígio: não pode ser desativada.");
                }

                await _service.UpdateCategoria(id, descricao, request.Ativa);
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "UpdateCategoria failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> Insert([FromBody] DisputaVM disputa)
        {
            try
            {
                var error = ValidateDossier(disputa, isNew: true);
                if (error is not null) return BadRequest(error);

                var categoryError = await ValidateCategoryAsync(disputa, currentCategoryId: null);
                if (categoryError is not null) return BadRequest(categoryError);

                var dataInicio = disputa.DataInicio.Date;

                if (disputa.Id_Arrendamento is > 0)
                {
                    var lease = await _repoArrendamentos.GetArrendamento_ById(disputa.Id_Arrendamento.Value);
                    if (lease is null) return BadRequest("Arrendamento inválido.");
                    if (lease.ID_Fracao != disputa.Id_Fracao) return BadRequest("Arrendamento não pertence à fração.");
                    if (dataInicio < lease.Data_Inicio.Date)
                        return BadRequest("A data de início do litígio não pode ser anterior ao início do arrendamento.");
                    disputa.Id_Inquilino ??= lease.ID_Inquilino;
                }

                var open = (await _repo.GetByFracaoAsync(disputa.Id_Fracao))
                    .Where(d => d.Estado < 5)
                    .ToList();
                if (open.Any(d => d.Id_Inquilino == disputa.Id_Inquilino))
                    return Conflict("Já existe um litígio aberto para esta fração e inquilino.");

                disputa.Estado = disputa.Estado is >= 1 and <= 4 ? disputa.Estado : (byte)1;
                int id;
                try
                {
                    id = await _service.Insert(disputa);
                }
                catch (SqlException ex) when (ex.Number is 2601 or 2627 or 50000)
                {
                    return Conflict("Já existe um litígio aberto para esta fração e inquilino.");
                }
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
                var error = ValidateDossier(disputa, isNew: false);
                if (error is not null) return BadRequest(error);

                var current = await _repo.GetByIdAsync(id);
                if (current is null) return NotFound();
                if (current.Estado >= 5) return Conflict("Litígio fechado: os dados são apenas de leitura.");

                if (disputa.Estado is < 1 or > 4)
                    return BadRequest("Estado inválido. O fecho é feito pela operação de resolução.");

                var categoryError = await ValidateCategoryAsync(disputa, current.Id_Categoria);
                if (categoryError is not null) return BadRequest(categoryError);

                var dataInicio = disputa.DataInicio.Date;

                var passos = (await _repo.GetPassosAsync(id)).Where(p => !p.Anulado).ToList();
                if (passos.Count > 0 && dataInicio > passos.Min(p => p.Data).Date)
                    return BadRequest("A data de início do litígio não pode ser posterior ao passo mais antigo já registado.");

                if (disputa.Id_Arrendamento is > 0)
                {
                    var lease = await _repoArrendamentos.GetArrendamento_ById(disputa.Id_Arrendamento.Value);
                    if (lease is null) return BadRequest("Arrendamento inválido.");
                    if (lease.ID_Fracao != disputa.Id_Fracao) return BadRequest("Arrendamento não pertence à fração.");
                    if (dataInicio < lease.Data_Inicio.Date)
                        return BadRequest("A data de início do litígio não pode ser anterior ao início do arrendamento.");
                    if (current.Id_Arrendamento != disputa.Id_Arrendamento || disputa.Id_Inquilino is null)
                        disputa.Id_Inquilino = lease.ID_Inquilino;
                }

                var open = (await _repo.GetByFracaoAsync(disputa.Id_Fracao))
                    .Where(d => d.Estado < 5 && d.Id != id)
                    .ToList();
                if (open.Any(d => d.Id_Inquilino == disputa.Id_Inquilino))
                    return Conflict("Já existe um litígio aberto para esta fração e inquilino.");

                try
                {
                    await _service.Update(disputa);
                }
                catch (SqlException ex) when (ex.Number is 2601 or 2627)
                {
                    return Conflict("Já existe um litígio aberto para esta fração e inquilino.");
                }
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "Update disputa failed"); return StatusCode(500, ex.Message); }
        }

        private static string? ValidateDossier(DisputaVM disputa, bool isNew)
        {
            if (disputa is null || disputa.Id_Fracao <= 0) return "Dados inválidos.";
            if (string.IsNullOrWhiteSpace(disputa.Motivo) || disputa.Motivo.Trim().Length > 200)
                return "O motivo é obrigatório e não pode exceder 200 caracteres.";
            if (disputa.Notas is { Length: > 2000 })
                return "As observações não podem exceder 2000 caracteres.";
            if (isNew && (disputa.Id_Categoria is null or <= 0))
                return "Selecione a categoria do litígio.";
            if (disputa.DataInicio == default) return "A data de início do litígio é obrigatória.";
            if (disputa.DataInicio.Date > DateTime.Today) return "A data de início do litígio não pode ser futura.";
            return null;
        }

        /// <summary>
        /// A dossier always needs a category. When the category is being set/changed it must
        /// exist and be active; keeping the current category is allowed even if it was later
        /// deactivated (existing dossiers keep their inactive category).
        /// </summary>
        private async Task<string?> ValidateCategoryAsync(DisputaVM disputa, int? currentCategoryId)
        {
            if (disputa.Id_Categoria is null or <= 0)
            {
                // Legacy dossiers may have no category; keep them editable until one is chosen.
                return currentCategoryId is null ? null : "Selecione a categoria do litígio.";
            }
            if (currentCategoryId.HasValue && disputa.Id_Categoria == currentCategoryId.Value)
                return null;

            var categorias = (await _service.GetCategorias()).ToList();
            var categoria = categorias.FirstOrDefault(c => c.Id == disputa.Id_Categoria.Value);
            if (categoria is null) return "Categoria inválida.";
            if (!categoria.Ativa) return "A categoria selecionada está inativa.";
            return null;
        }

        public class ResolveDisputaRequest
        {
            public DateTime DataResolucao { get; set; } = DateTime.Today;
            public byte Estado { get; set; } = 5; // 5 Resolvido, 6 Sem resolução
            public byte? Resultado { get; set; } // 1 MantemAlugada, 2 FicouLivre (só para Estado=5)
            public DateTime? LeaveDate { get; set; }
            public string? Reason { get; set; }
            public string? Notes { get; set; }
            public string? NotasFecho { get; set; }
        }

        [HttpPost("Resolve/{id:int}")]
        public async Task<IActionResult> Resolve(int id, [FromBody] ResolveDisputaRequest request)
        {
            try
            {
                var disputa = await _repo.GetByIdAsync(id);
                if (disputa is null) return NotFound();
                if (disputa.Estado >= 5) return Conflict("Litígio já fechado.");
                if (request.Estado is not (5 or 6)) return BadRequest("Estado de fecho inválido.");

                if (request.Estado == 5 && request.Resultado is not (1 or 2))
                    return BadRequest("Indique o resultado do litígio.");
                if (request.NotasFecho is { Length: > 2000 })
                    return BadRequest("As notas de fecho não podem exceder 2000 caracteres.");

                var dataResolucao = request.DataResolucao == default ? DateTime.Today : request.DataResolucao.Date;
                if (dataResolucao < disputa.DataInicio.Date)
                    return BadRequest("A data de fecho não pode ser anterior à data de início do litígio.");
                if (dataResolucao > DateTime.Today)
                    return BadRequest("A data de fecho não pode ser futura.");
                var passos = (await _repo.GetPassosAsync(id)).Where(p => !p.Anulado).ToList();
                if (passos.Count > 0 && dataResolucao < passos.Max(p => p.Data).Date)
                    return BadRequest("A data de fecho não pode ser anterior ao último acontecimento registado.");

                var acoes = (await _repo.GetAcoesAsync(id)).ToList();
                if (acoes.Any(a => a.Estado == 1))
                    return Conflict("Existem ações pendentes: conclua-as ou cancele-as antes de fechar o litígio.");

                var resultado = request.Estado == 5 ? request.Resultado : null;

                if (request.Reason is { Length: > 64 })
                    return BadRequest("O motivo do fecho não pode exceder 64 caracteres.");
                if (request.Notes is { Length: > 4000 })
                    return BadRequest("As notas do fecho não podem exceder 4000 caracteres.");

                if (resultado == 2)
                {
                    if (disputa.Id_Arrendamento is null || disputa.Id_Arrendamento <= 0)
                        return BadRequest("Para ficar livre é necessário indicar/ter um arrendamento associado para terminar.");
                    var leaveDate = (request.LeaveDate ?? dataResolucao).Date;
                    if (leaveDate > DateTime.Today)
                        return BadRequest("A data de saída não pode ser futura.");
                    var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Litígio resolvido - fração ficou livre" : request.Reason!.Trim();
                    var resolveResult = await _repo.ResolveWithLeaseEndAsync(
                        id, dataResolucao, request.Estado, resultado, request.NotasFecho,
                        disputa.Id_Arrendamento.Value, leaveDate, reason, request.Notes, null);
                    if (!resolveResult.Success)
                        return BadRequest(resolveResult.Message ?? "Não foi possível fechar o litígio.");
                }
                else
                {
                    await _service.Resolve(id, dataResolucao, request.Estado, resultado, request.NotasFecho);
                }
                var updated = await _repo.GetByIdAsync(id);
                if (updated is null || updated.Estado != request.Estado)
                {
                    _logger.LogError("Resolve disputa {Id} did not persist state {Estado}.", id, request.Estado);
                    return Conflict("Não foi possível fechar o litígio: o dossier foi alterado entretanto.");
                }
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
                    return BadRequest("A descrição do acontecimento não pode exceder 1000 caracteres.");
                if (passo.Tipo is < 1 or > 5) return BadRequest("Tipo de acontecimento inválido.");

                var disputa = await _repo.GetByIdAsync(passo.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado >= 5) return Conflict("Litígio fechado: os acontecimentos são apenas de leitura.");
                if (passo.Data == default) return BadRequest("A data do acontecimento é obrigatória.");
                if (passo.Data.Date < disputa.DataInicio.Date)
                    return BadRequest("A data do acontecimento não pode ser anterior à data de início do litígio.");

                var id = await _service.InsertPasso(passo);
                if (id <= 0) return Conflict("Litígio fechado: os acontecimentos são apenas de leitura.");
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
                    return BadRequest("A descrição do acontecimento não pode exceder 1000 caracteres.");
                if (passo.Tipo is < 1 or > 5) return BadRequest("Tipo de acontecimento inválido.");

                var disputa = await _repo.GetByIdAsync(passo.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado >= 5) return Conflict("Litígio fechado: os acontecimentos são apenas de leitura.");
                if (passo.Data == default) return BadRequest("A data do acontecimento é obrigatória.");
                if (passo.Data.Date < disputa.DataInicio.Date)
                    return BadRequest("A data do acontecimento não pode ser anterior à data de início do litígio.");

                var affected = await _service.UpdatePasso(passo);
                if (affected == 0) return Conflict("Acontecimento não encontrado, anulado ou litígio fechado.");
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "UpdatePasso failed"); return StatusCode(500, ex.Message); }
        }

        public class AnularPassoRequest
        {
            public string Motivo { get; set; } = string.Empty;
        }

        [HttpPost("AnularPasso/{id:int}")]
        public async Task<IActionResult> AnularPasso(int id, [FromBody] AnularPassoRequest request)
        {
            try
            {
                if (request is null || string.IsNullOrWhiteSpace(request.Motivo))
                    return BadRequest("Indique o motivo da anulação.");
                if (request.Motivo.Trim().Length > 500)
                    return BadRequest("O motivo da anulação não pode exceder 500 caracteres.");

                var affected = await _service.AnularPasso(id, request.Motivo.Trim());
                if (affected == 0) return Conflict("Acontecimento não encontrado, já anulado ou litígio fechado.");
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "AnularPasso failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetAcoes/{idDisputa:int}")]
        public async Task<IActionResult> GetAcoes(int idDisputa)
        {
            try { return Ok(await _service.GetAcoes(idDisputa)); }
            catch (Exception ex) { _logger.LogError(ex, "GetAcoes failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPost("InsertAcao")]
        public async Task<IActionResult> InsertAcao([FromBody] DisputaAcaoVM acao)
        {
            try
            {
                if (acao is null || acao.Id_Disputa <= 0 || string.IsNullOrWhiteSpace(acao.Descricao))
                    return BadRequest("Dados inválidos.");
                if (acao.Descricao.Trim().Length > 500)
                    return BadRequest("A descrição da ação não pode exceder 500 caracteres.");

                var disputa = await _repo.GetByIdAsync(acao.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado >= 5) return Conflict("Litígio fechado: as ações são apenas de leitura.");

                var passoError = await ValidateActionPassoAsync(acao.Id_Disputa, acao.Id_Passo, null);
                if (passoError is not null) return BadRequest(passoError);

                var id = await _service.InsertAcao(acao);
                if (id <= 0) return BadRequest("Não foi possível criar a ação.");
                return Ok(id);
            }
            catch (Exception ex) { _logger.LogError(ex, "InsertAcao failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPut("UpdateAcao/{id:int}")]
        public async Task<IActionResult> UpdateAcao(int id, [FromBody] DisputaAcaoVM acao)
        {
            try
            {
                if (acao is null || id != acao.Id || acao.Id_Disputa <= 0 || string.IsNullOrWhiteSpace(acao.Descricao))
                    return BadRequest("Dados inválidos.");
                if (acao.Descricao.Trim().Length > 500)
                    return BadRequest("A descrição da ação não pode exceder 500 caracteres.");

                var disputa = await _repo.GetByIdAsync(acao.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado >= 5) return Conflict("Litígio fechado: as ações são apenas de leitura.");

                var current = (await _repo.GetAcoesAsync(acao.Id_Disputa)).FirstOrDefault(a => a.Id == acao.Id);
                if (current is null) return Conflict("Ação não encontrada, fechada ou litígio fechado.");

                var passoError = await ValidateActionPassoAsync(acao.Id_Disputa, acao.Id_Passo, current.Id_Passo);
                if (passoError is not null) return BadRequest(passoError);

                var affected = await _service.UpdateAcao(acao);
                if (affected == 0) return Conflict("Ação não encontrada, fechada ou litígio fechado.");
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "UpdateAcao failed"); return StatusCode(500, ex.Message); }
        }

        /// <summary>
        /// An action may only be linked to an event of the same dossier. An annulled event
        /// can only stay linked if it is the association the action already had.
        /// </summary>
        private async Task<string?> ValidateActionPassoAsync(int idDisputa, int? idPasso, int? currentIdPasso)
        {
            if (idPasso is null or <= 0) return null;

            var passos = await _repo.GetPassosAsync(idDisputa);
            var passo = passos.FirstOrDefault(p => p.Id == idPasso.Value);
            if (passo is null) return "O acontecimento associado não pertence a este litígio.";
            if (passo.Anulado && (!currentIdPasso.HasValue || currentIdPasso.Value != idPasso.Value))
                return "O acontecimento associado está anulado.";
            return null;
        }

        public class AcaoEstadoRequest
        {
            public byte Estado { get; set; }
        }

        [HttpPost("SetAcaoEstado/{id:int}")]
        public async Task<IActionResult> SetAcaoEstado(int id, [FromBody] AcaoEstadoRequest request)
        {
            try
            {
                if (request is null || request.Estado is < 1 or > 3) return BadRequest("Estado da ação inválido.");
                var affected = await _service.SetAcaoEstado(id, request.Estado);
                if (affected == 0) return Conflict("Ação não encontrada ou litígio fechado.");
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "SetAcaoEstado failed"); return StatusCode(500, ex.Message); }
        }

        [HttpGet("GetDocumentos/{idDisputa:int}")]
        public async Task<IActionResult> GetDocumentos(int idDisputa)
        {
            try { return Ok(await _service.GetDocumentos(idDisputa)); }
            catch (Exception ex) { _logger.LogError(ex, "GetDocumentos failed"); return StatusCode(500, ex.Message); }
        }

        [HttpPost("InsertDocumento")]
        public async Task<IActionResult> InsertDocumento([FromBody] DisputaDocumentoVM documento)
        {
            try
            {
                if (documento is null || documento.Id_Disputa <= 0
                    || string.IsNullOrWhiteSpace(documento.NomeFicheiro)
                    || string.IsNullOrWhiteSpace(documento.Caminho))
                    return BadRequest("Dados inválidos.");
                if (documento.Descricao is { Length: > 500 })
                    return BadRequest("A descrição do documento não pode exceder 500 caracteres.");
                if (!IsValidDocumentPath(documento.Id_Disputa, documento.NomeFicheiro, documento.Caminho))
                    return BadRequest("Caminho de documento inválido.");

                var disputa = await _repo.GetByIdAsync(documento.Id_Disputa);
                if (disputa is null) return BadRequest("Litígio inválido.");
                if (disputa.Estado >= 5) return Conflict("Litígio fechado: os documentos são apenas de leitura.");

                var id = await _service.InsertDocumento(documento);
                if (id <= 0) return BadRequest("Não foi possível registar o documento.");
                return Ok(id);
            }
            catch (Exception ex) { _logger.LogError(ex, "InsertDocumento failed"); return StatusCode(500, ex.Message); }
        }

        /// <summary>
        /// Documents are stored under uploads/litigios/{disputaId}/{nome} and the saved path must
        /// match that convention (a single file name segment, no traversal).
        /// </summary>
        private static bool IsValidDocumentPath(int disputaId, string nomeFicheiro, string caminho)
        {
            var name = nomeFicheiro.Trim();
            if (name.Length == 0 || name.IndexOfAny(new[] { '/', '\\' }) >= 0 || name is "." or "..")
                return false;

            var normalized = caminho.Replace('\\', '/').Trim().TrimStart('/');
            var prefix = $"uploads/litigios/{disputaId}/";
            if (!normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;

            var pathName = normalized.Substring(prefix.Length);
            return pathName.IndexOf('/') < 0
                && string.Equals(pathName, name, StringComparison.OrdinalIgnoreCase);
        }

        [HttpDelete("DeleteDocumento/{id:int}")]
        public async Task<IActionResult> DeleteDocumento(int id)
        {
            try
            {
                var affected = await _service.DeleteDocumento(id);
                if (affected == 0) return NotFound();
                return NoContent();
            }
            catch (Exception ex) { _logger.LogError(ex, "DeleteDocumento failed"); return StatusCode(500, ex.Message); }
        }

        /// <summary>
        /// Exports the complete dossier (identification, actions, events, documents and lease
        /// letters) as a PDF. The fixed labels follow the optional culture query parameter
        /// (pt/en/es/fr; falls back to pt-PT).
        /// </summary>
        [HttpGet("ExportPdf/{id:int}")]
        public async Task<IActionResult> ExportPdf(int id, [FromQuery] string? culture = null)
        {
            try
            {
                var dossier = await _service.GetById(id);
                if (dossier is null) return NotFound();

                var passos = await _service.GetPassos(id);
                var acoes = await _service.GetAcoes(id);
                var documentos = await _service.GetDocumentos(id);

                ArrendamentoVM? lease = null;
                if (dossier.Id_Arrendamento is > 0)
                {
                    lease = await _repoArrendamentos.GetArrendamento_ById(dossier.Id_Arrendamento.Value);
                }

                var pdf = LitigationDossierPdfBuilder.Build(dossier, passos, acoes, documentos, lease, culture);
                var fileName = string.IsNullOrWhiteSpace(dossier.Referencia)
                    ? $"litigio-{id}.pdf"
                    : $"{dossier.Referencia.Trim()}.pdf";
                return File(pdf, "application/pdf", fileName);
            }
            catch (Exception ex) { _logger.LogError(ex, "ExportPdf disputa {Id} failed", id); return StatusCode(500, ex.Message); }
        }
    }
}
