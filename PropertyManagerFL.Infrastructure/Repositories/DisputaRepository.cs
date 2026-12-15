using Dapper;
using PropertyManagerFL.Application.Interfaces.DapperContext;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.Core.Entities;
using System.Data;

namespace PropertyManagerFL.Infrastructure.Repositories
{
    public class DisputaRepository : IDisputaRepository
    {
        private readonly IDapperContext _context;

        public DisputaRepository(IDapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Disputa>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Disputa>("usp_Disputas_GetAll", commandType: CommandType.StoredProcedure);
        }

        public async Task<Disputa?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Disputa>("usp_Disputas_GetById", new { Id = id }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Disputa>> GetByFracaoAsync(int idFracao)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Disputa>("usp_Disputas_GetByFracao", new { IdFracao = idFracao }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Disputa>> GetByInquilinoAsync(int idInquilino)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Disputa>("usp_Disputas_GetByInquilino", new { IdInquilino = idInquilino }, commandType: CommandType.StoredProcedure);
        }

        public async Task<Disputa?> GetAtivaByFracaoAsync(int idFracao)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Disputa>("usp_Disputas_GetAtivaByFracao", new { IdFracao = idFracao }, commandType: CommandType.StoredProcedure);
        }

        public async Task<Disputa?> GetAtivaByArrendamentoAsync(int idArrendamento)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Disputa>("usp_Disputas_GetAtivaByArrendamento", new { IdArrendamento = idArrendamento }, commandType: CommandType.StoredProcedure);
        }

        public async Task<Disputa?> GetBloqueanteByFracaoAsync(int idFracao)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Disputa>("usp_Disputas_GetBloqueanteByFracao", new { IdFracao = idFracao }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertAsync(Disputa disputa)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_Disputas_Insert", new
            {
                Id_Fracao = disputa.Id_Fracao,
                Id_Arrendamento = disputa.Id_Arrendamento,
                Id_Inquilino = disputa.Id_Inquilino,
                Id_Categoria = disputa.Id_Categoria,
                disputa.Motivo,
                disputa.Notas,
                DataInicio = disputa.DataInicio.Date,
                Estado = disputa.Estado is >= 1 and <= 4 ? disputa.Estado : (byte)1
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(Disputa disputa)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("usp_Disputas_Update", new
            {
                disputa.Id,
                Id_Fracao = disputa.Id_Fracao,
                Id_Arrendamento = disputa.Id_Arrendamento,
                Id_Inquilino = disputa.Id_Inquilino,
                Id_Categoria = disputa.Id_Categoria,
                disputa.Motivo,
                disputa.Notas,
                DataInicio = disputa.DataInicio.Date,
                Estado = disputa.Estado is >= 1 and <= 4 ? disputa.Estado : (byte)1
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task ResolveAsync(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("usp_Disputas_Resolve", new
            {
                Id = id,
                DataResolucao = dataResolucao.Date,
                Estado = estado,
                Resultado = resultado,
                NotasFecho = notasFecho
            }, commandType: CommandType.StoredProcedure);
        }

        /// <summary>
        /// Ends the lease and closes the dossier in a single database transaction so a
        /// failure in either step leaves both unchanged (used when the unit is freed).
        /// </summary>
        public async Task<DisputaResolveResult> ResolveWithLeaseEndAsync(int id, DateTime dataResolucao, byte estado, byte? resultado, string? notasFecho,
            int idArrendamento, DateTime leaveDate, string reason, string? notes, string? actorUserId)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var leaseParams = new DynamicParameters();
                leaseParams.Add("@Id", idArrendamento);
                leaseParams.Add("@LeaveDate", leaveDate.Date);
                leaseParams.Add("@Reason", reason ?? string.Empty);
                leaseParams.Add("@Notes", notes ?? string.Empty);
                leaseParams.Add("@ActorUserId", actorUserId);

                var leaseResult = await connection.QueryFirstOrDefaultAsync<EndLeaseResult>(
                    "usp_Arrendamentos_EndLease",
                    param: leaseParams,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure);

                if (leaseResult is null || !leaseResult.Success)
                {
                    TryRollback(transaction);
                    return new DisputaResolveResult
                    {
                        Success = false,
                        Message = string.IsNullOrWhiteSpace(leaseResult?.Message)
                            ? "Não foi possível terminar o contrato."
                            : leaseResult!.Message
                    };
                }

                await connection.ExecuteAsync("usp_Disputas_Resolve", new
                {
                    Id = id,
                    DataResolucao = dataResolucao.Date,
                    Estado = estado,
                    Resultado = resultado,
                    NotasFecho = notasFecho
                }, transaction, commandType: CommandType.StoredProcedure);

                var persistedState = await connection.ExecuteScalarAsync<byte?>(
                    "SELECT Estado FROM dbo.Disputas WHERE Id = @Id",
                    new { Id = id },
                    transaction);

                if (persistedState != estado)
                {
                    TryRollback(transaction);
                    return new DisputaResolveResult
                    {
                        Success = false,
                        Message = "Não foi possível fechar o litígio: os dados do processo não cumprem as regras."
                    };
                }

                transaction.Commit();
                return new DisputaResolveResult { Success = true };
            }
            catch (Exception ex)
            {
                TryRollback(transaction);
                return new DisputaResolveResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        private static void TryRollback(IDbTransaction transaction)
        {
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // The server-side transaction may already have been rolled back (e.g. inside the SP).
            }
        }

        public async Task<IEnumerable<DisputaPasso>> GetPassosAsync(int idDisputa)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<DisputaPasso>("usp_DisputaPassos_GetByDisputa", new { IdDisputa = idDisputa }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertPassoAsync(DisputaPasso passo)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<int>("usp_DisputaPassos_Insert", new
            {
                Id_Disputa = passo.Id_Disputa,
                Data = passo.Data.Date,
                passo.Tipo,
                passo.Descricao
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdatePassoAsync(DisputaPasso passo)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_DisputaPassos_Update", new
            {
                passo.Id,
                Data = passo.Data.Date,
                passo.Tipo,
                passo.Descricao
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> AnularPassoAsync(int id, string motivo)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_DisputaPassos_Anular", new { Id = id, Motivo = motivo }, commandType: CommandType.StoredProcedure);
        }

        public async Task<LitigioResumo> GetResumoAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstAsync<LitigioResumo>("usp_Disputas_GetResumo", commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<LitigioCategoria>> GetCategoriasAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<LitigioCategoria>("usp_LitigioCategorias_GetAll", commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertCategoriaAsync(string descricao)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_LitigioCategorias_Insert", new { Descricao = descricao }, commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateCategoriaAsync(int id, string descricao, bool ativa)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("usp_LitigioCategorias_Update", new { Id = id, Descricao = descricao, Ativa = ativa }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<DisputaAcao>> GetAcoesAsync(int idDisputa)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<DisputaAcao>("usp_DisputaAcoes_GetByDisputa", new { IdDisputa = idDisputa }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertAcaoAsync(DisputaAcao acao)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<int>("usp_DisputaAcoes_Insert", new
            {
                Id_Disputa = acao.Id_Disputa,
                acao.Descricao,
                DataLimite = acao.DataLimite?.Date,
                Id_Passo = acao.Id_Passo
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateAcaoAsync(DisputaAcao acao)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_DisputaAcoes_Update", new
            {
                acao.Id,
                acao.Descricao,
                DataLimite = acao.DataLimite?.Date,
                Id_Passo = acao.Id_Passo
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> SetAcaoEstadoAsync(int id, byte estado)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_DisputaAcoes_SetEstado", new { Id = id, Estado = estado }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<DisputaDocumento>> GetDocumentosAsync(int idDisputa)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<DisputaDocumento>("usp_DisputaDocumentos_GetByDisputa", new { IdDisputa = idDisputa }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertDocumentoAsync(DisputaDocumento documento)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<int>("usp_DisputaDocumentos_Insert", new
            {
                Id_Disputa = documento.Id_Disputa,
                documento.NomeFicheiro,
                documento.Caminho,
                documento.Descricao,
                documento.Tamanho,
                documento.Tipo
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteDocumentoAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_DisputaDocumentos_Delete", new { Id = id }, commandType: CommandType.StoredProcedure);
        }
    }
}
