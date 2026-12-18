using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.Application.ViewModels.Relatorios;

namespace PropertyManagerFL.Application.Interfaces.Services.Reporting;

public interface IRelatoriosService
{
    Task<IEnumerable<RentRollVM>> GetRentRoll();
    Task<MapaAnualResultadoVM> GetMapaAnual(int ano);
    Task<IEnumerable<FracaoAvaliacaoVM>> GetAvaliacoes(int? idFracao = null);
    Task<int> InsertAvaliacao(FracaoAvaliacaoInputVM input);
    Task UpdateAvaliacao(int id, FracaoAvaliacaoInputVM input);
    Task DeleteAvaliacao(int id);
    Task<PortfolioDashboardVM> GetDashboard(int ano);
}
