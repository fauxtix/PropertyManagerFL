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

        public async Task<int> Insert(DisputaVM disputa)
        {
            var entity = _mapper.Map<Disputa>(disputa);
            entity.Estado = 1;
            return await _repo.InsertAsync(entity);
        }

        public async Task Update(DisputaVM disputa)
        {
            var entity = _mapper.Map<Disputa>(disputa);
            await _repo.UpdateAsync(entity);
        }

        public async Task Resolve(int id, DateTime dataResolucao, byte resultado)
        {
            await _repo.ResolveAsync(id, dataResolucao, resultado);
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

        public async Task<int> DeletePasso(int id)
        {
            return await _repo.DeletePassoAsync(id);
        }
    }
}
