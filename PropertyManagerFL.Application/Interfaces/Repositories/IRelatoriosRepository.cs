using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.Application.ViewModels.Relatorios;

namespace PropertyManagerFL.Application.Interfaces.Repositories;

public interface IRelatoriosRepository
{
    Task<List<RentRollVM>> GetRentRollAsync();
    Task<MapaAnualResultadoVM> GetMapaAnualAsync(int ano);
    Task<List<FracaoAvaliacaoVM>> GetAvaliacoesAsync(int? idFracao = null);
    Task<int> InsertAvaliacaoAsync(FracaoAvaliacaoInputVM input);
    Task<bool> UpdateAvaliacaoAsync(int id, FracaoAvaliacaoInputVM input);
    Task<bool> DeleteAvaliacaoAsync(int id);
    Task<PortfolioDashboardVM> GetDashboardAsync(int ano);
}
