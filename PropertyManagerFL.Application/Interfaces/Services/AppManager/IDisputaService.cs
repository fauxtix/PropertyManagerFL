using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Application.Interfaces.Services.AppManager
{
    public interface IDisputaService
    {
        Task<IEnumerable<DisputaVM>> GetAll();
        Task<DisputaVM?> GetById(int id);
        Task<IEnumerable<DisputaVM>> GetByFracao(int idFracao);
        Task<DisputaVM?> GetAtivaByFracao(int idFracao);
        Task<DisputaVM?> GetAtivaByArrendamento(int idArrendamento);
        Task<int> Insert(DisputaVM disputa);
        Task Update(DisputaVM disputa);
        Task Resolve(int id, DateTime dataResolucao, byte resultado);

        Task<IEnumerable<DisputaPassoVM>> GetPassos(int idDisputa);
        Task<int> InsertPasso(DisputaPassoVM passo);
        Task<int> UpdatePasso(DisputaPassoVM passo);
        Task<int> DeletePasso(int id);
    }
}
