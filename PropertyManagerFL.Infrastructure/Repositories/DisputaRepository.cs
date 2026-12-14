using Dapper;
using PropertyManagerFL.Application.Interfaces.DapperContext;
using PropertyManagerFL.Application.Interfaces.Repositories;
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

        public async Task<int> InsertAsync(Disputa disputa)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_Disputas_Insert", new
            {
                Id_Fracao = disputa.Id_Fracao,
                Id_Arrendamento = disputa.Id_Arrendamento,
                disputa.Motivo,
                disputa.Notas,
                DataInicio = disputa.DataInicio.Date
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(Disputa disputa)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("usp_Disputas_Update", new
            {
                disputa.Id,
                disputa.Motivo,
                disputa.Notas,
                DataInicio = disputa.DataInicio.Date
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task ResolveAsync(int id, DateTime dataResolucao, byte resultado)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync("usp_Disputas_Resolve", new
            {
                Id = id,
                DataResolucao = dataResolucao.Date,
                Resultado = resultado
            }, commandType: CommandType.StoredProcedure);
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
                passo.Descricao
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeletePassoAsync(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>("usp_DisputaPassos_Delete", new { Id = id }, commandType: CommandType.StoredProcedure);
        }
    }
}
