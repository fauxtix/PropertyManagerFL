using PropertyManagerFL.Core.Entities;

namespace PropertyManagerFL.Application.Interfaces.Repositories
{
    public interface IDisputaRepository
    {
        Task<IEnumerable<Disputa>> GetAllAsync();
        Task<Disputa?> GetByIdAsync(int id);
        Task<IEnumerable<Disputa>> GetByFracaoAsync(int idFracao);
        Task<Disputa?> GetAtivaByFracaoAsync(int idFracao);
        Task<Disputa?> GetAtivaByArrendamentoAsync(int idArrendamento);
        Task<int> InsertAsync(Disputa disputa);
        Task UpdateAsync(Disputa disputa);
        Task ResolveAsync(int id, DateTime dataResolucao, byte resultado);

        Task<IEnumerable<DisputaPasso>> GetPassosAsync(int idDisputa);
        Task<int> InsertPassoAsync(DisputaPasso passo);
        Task<int> UpdatePassoAsync(DisputaPasso passo);
        Task<int> DeletePassoAsync(int id);
    }
}
