using PropertyManagerFL.Application.ViewModels.Contabilidade;

namespace PropertyManagerFL.Application.Interfaces.Repositories;

public interface IContabilidadeExportRepository
{
    Task<List<ExportacaoContabilPerfilVM>> GetPerfisAsync();
    Task<int> SavePerfilAsync(ExportacaoContabilPerfilVM perfil);
    Task DeletePerfilAsync(int id);
    Task<List<OrigemMapeamentoVM>> GetOpcoesMapeamentoAsync();
    Task<List<ExportacaoContabilLoteVM>> GetLotesAsync(int take = 50);
    Task<int> InsertLoteAsync(ExportacaoContabilLoteVM lote);
    Task<ExportacaoContabilDadosVM> GetMovimentosAsync(DateTime dataInicio, DateTime dataFim, bool incluirRendas, bool incluirDespesas);
}
