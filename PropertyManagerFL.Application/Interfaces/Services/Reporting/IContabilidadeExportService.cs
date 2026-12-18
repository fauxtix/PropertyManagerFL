using PropertyManagerFL.Application.ViewModels.Contabilidade;

namespace PropertyManagerFL.Application.Interfaces.Services.Reporting;

public interface IContabilidadeExportService
{
    Task<List<ExportacaoContabilPerfilVM>> GetPerfis();
    Task<int> SavePerfil(ExportacaoContabilPerfilVM perfil);
    Task DeletePerfil(int id);
    Task<List<OrigemMapeamentoVM>> GetOpcoesMapeamento();
    Task<List<ExportacaoContabilLoteVM>> GetLotes(int take = 50);
    Task<ExportacaoContabilPreviewVM> PreviewAsync(ContabilidadeExportFiltro filtro);
    Task<ContabilidadeExportResultadoVM> ExportarAsync(ContabilidadeExportFiltro filtro);
}
