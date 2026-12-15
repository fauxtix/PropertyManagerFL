using AutoMapper;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.Core.Entities;

namespace PropertyManagerFL.Application.Services.AppManager
{
    public class DisputaService : IDisputaService
    {
        private readonly IDisputaRepository _repo;
        private readonly IMapper _mapper;

        public DisputaService(IDisputaRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DisputaVM>> GetAll()
        {
            var data = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<DisputaVM>>(data);
        }

        public async Task<DisputaVM?> GetById(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            return data is null ? null : _mapper.Map<DisputaVM>(data);
        }

        public async Task<IEnumerable<DisputaVM>> GetByFracao(int idFracao)
        {
            var data = await _repo.GetByFracaoAsync(idFracao);
            return _mapper.Map<IEnumerable<DisputaVM>>(data);
        }

        public async Task<IEnumerable<DisputaVM>> GetByInquilino(int idInquilino)
        {
            var data = await _repo.GetByInquilinoAsync(idInquilino);
            return _mapper.Map<IEnumerable<DisputaVM>>(data);
        }

        public async Task<DisputaVM?> GetAtivaByFracao(int idFracao)
        {
            var data = await _repo.GetAtivaByFracaoAsync(idFracao);
            return data is null ? null : _mapper.Map<DisputaVM>(data);
        }

        public async Task<DisputaVM?> GetAtivaByArrendamento(int idArrendamento)
        {
            var data = await _repo.GetAtivaByArrendamentoAsync(idArrendamento);
            return data is null ? null : _mapper.Map<DisputaVM>(data);
        }

        public async Task<DisputaVM?> GetBloqueanteByFracao(int idFracao)
        {
            var data = await _repo.GetBloqueanteByFracaoAsync(idFracao);
            return data is null ? null : _mapper.Map<DisputaVM>(data);
        }

        public async Task<int> Insert(DisputaVM disputa)
        {
            var entity = _mapper.Map<Disputa>(disputa);
            return await _repo.InsertAsync(entity);
        }

        public async Task Update(DisputaVM disputa)
        {
            var entity = _mapper.Map<Disputa>(disputa);
            await _repo.UpdateAsync(entity);
        }

        public async Task Resolve(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho)
        {
            await _repo.ResolveAsync(id, dataResolucao, estado, resultado, notasFecho);
        }

        public async Task<IEnumerable<DisputaPassoVM>> GetPassos(int idDisputa)
        {
            var data = await _repo.GetPassosAsync(idDisputa);
            return _mapper.Map<IEnumerable<DisputaPassoVM>>(data);
        }

        public async Task<int> InsertPasso(DisputaPassoVM passo)
        {
            var entity = _mapper.Map<DisputaPasso>(passo);
            return await _repo.InsertPassoAsync(entity);
        }

        public async Task<int> UpdatePasso(DisputaPassoVM passo)
        {
            var entity = _mapper.Map<DisputaPasso>(passo);
            return await _repo.UpdatePassoAsync(entity);
        }

        public async Task<int> AnularPasso(int id, string motivo)
        {
            return await _repo.AnularPassoAsync(id, motivo);
        }

        public async Task<LitigioResumoVM> GetResumo()
        {
            var data = await _repo.GetResumoAsync();
            return _mapper.Map<LitigioResumoVM>(data);
        }

        public async Task<IEnumerable<LitigioCategoriaVM>> GetCategorias()
        {
            var data = await _repo.GetCategoriasAsync();
            return _mapper.Map<IEnumerable<LitigioCategoriaVM>>(data);
        }

        public async Task<int> InsertCategoria(string descricao)
        {
            return await _repo.InsertCategoriaAsync(descricao);
        }

        public async Task UpdateCategoria(int id, string descricao, bool ativa)
        {
            await _repo.UpdateCategoriaAsync(id, descricao, ativa);
        }

        public async Task<IEnumerable<DisputaAcaoVM>> GetAcoes(int idDisputa)
        {
            var data = await _repo.GetAcoesAsync(idDisputa);
            return _mapper.Map<IEnumerable<DisputaAcaoVM>>(data);
        }

        public async Task<int> InsertAcao(DisputaAcaoVM acao)
        {
            var entity = _mapper.Map<DisputaAcao>(acao);
            return await _repo.InsertAcaoAsync(entity);
        }

        public async Task<int> UpdateAcao(DisputaAcaoVM acao)
        {
            var entity = _mapper.Map<DisputaAcao>(acao);
            return await _repo.UpdateAcaoAsync(entity);
        }

        public async Task<int> SetAcaoEstado(int id, byte estado)
        {
            return await _repo.SetAcaoEstadoAsync(id, estado);
        }

        public async Task<IEnumerable<DisputaDocumentoVM>> GetDocumentos(int idDisputa)
        {
            var data = await _repo.GetDocumentosAsync(idDisputa);
            return _mapper.Map<IEnumerable<DisputaDocumentoVM>>(data);
        }

        public async Task<int> InsertDocumento(DisputaDocumentoVM documento)
        {
            var entity = _mapper.Map<DisputaDocumento>(documento);
            return await _repo.InsertDocumentoAsync(entity);
        }

        public async Task<int> DeleteDocumento(int id)
        {
            return await _repo.DeleteDocumentoAsync(id);
        }
    }
}
