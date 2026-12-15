using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Application.Interfaces.Services.AppManager
{
    public interface IDisputaService
    {
        Task<IEnumerable<DisputaVM>> GetAll();
        Task<DisputaVM?> GetById(int id);
        Task<IEnumerable<DisputaVM>> GetByFracao(int idFracao);
        Task<IEnumerable<DisputaVM>> GetByInquilino(int idInquilino);
        Task<DisputaVM?> GetAtivaByFracao(int idFracao);
        Task<DisputaVM?> GetAtivaByArrendamento(int idArrendamento);
        Task<DisputaVM?> GetBloqueanteByFracao(int idFracao);
        Task<int> Insert(DisputaVM disputa);
        Task Update(DisputaVM disputa);
        Task Resolve(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho);

        Task<IEnumerable<DisputaPassoVM>> GetPassos(int idDisputa);
        Task<int> InsertPasso(DisputaPassoVM passo);
        Task<int> UpdatePasso(DisputaPassoVM passo);
        Task<int> AnularPasso(int id, string motivo);

        Task<LitigioResumoVM> GetResumo();
        Task<IEnumerable<LitigioCategoriaVM>> GetCategorias();
        Task<int> InsertCategoria(string descricao);
        Task UpdateCategoria(int id, string descricao, bool ativa);

        Task<IEnumerable<DisputaAcaoVM>> GetAcoes(int idDisputa);
        Task<int> InsertAcao(DisputaAcaoVM acao);
        Task<int> UpdateAcao(DisputaAcaoVM acao);
        Task<int> SetAcaoEstado(int id, byte estado);

        Task<IEnumerable<DisputaDocumentoVM>> GetDocumentos(int idDisputa);
        Task<int> InsertDocumento(DisputaDocumentoVM documento);
        Task<int> DeleteDocumento(int id);
    }
}
