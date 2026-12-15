using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.Core.Entities;

namespace PropertyManagerFL.Application.Interfaces.Repositories
{
    public interface IDisputaRepository
    {
        Task<IEnumerable<Disputa>> GetAllAsync();
        Task<Disputa?> GetByIdAsync(int id);
        Task<IEnumerable<Disputa>> GetByFracaoAsync(int idFracao);
        Task<IEnumerable<Disputa>> GetByInquilinoAsync(int idInquilino);
        Task<Disputa?> GetAtivaByFracaoAsync(int idFracao);
        Task<Disputa?> GetAtivaByArrendamentoAsync(int idArrendamento);
        Task<Disputa?> GetBloqueanteByFracaoAsync(int idFracao);
        Task<int> InsertAsync(Disputa disputa);
        Task UpdateAsync(Disputa disputa);
        Task ResolveAsync(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho);
        Task<DisputaResolveResult> ResolveWithLeaseEndAsync(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho,
            int idArrendamento, DateTime leaveDate, string reason, string? notes, string? actorUserId);

        Task<IEnumerable<DisputaPasso>> GetPassosAsync(int idDisputa);
        Task<int> InsertPassoAsync(DisputaPasso passo);
        Task<int> UpdatePassoAsync(DisputaPasso passo);
        Task<int> AnularPassoAsync(int id, string motivo);

        Task<LitigioResumo> GetResumoAsync();
        Task<IEnumerable<LitigioCategoria>> GetCategoriasAsync();
        Task<int> InsertCategoriaAsync(string descricao);
        Task UpdateCategoriaAsync(int id, string descricao, bool ativa);

        Task<IEnumerable<DisputaAcao>> GetAcoesAsync(int idDisputa);
        Task<int> InsertAcaoAsync(DisputaAcao acao);
        Task<int> UpdateAcaoAsync(DisputaAcao acao);
        Task<int> SetAcaoEstadoAsync(int id, byte estado);

        Task<IEnumerable<DisputaDocumento>> GetDocumentosAsync(int idDisputa);
        Task<int> InsertDocumentoAsync(DisputaDocumento documento);
        Task<int> DeleteDocumentoAsync(int id);
    }
}
