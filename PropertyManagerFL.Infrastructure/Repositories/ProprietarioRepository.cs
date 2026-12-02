using Dapper;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.Application.ViewModels.Proprietarios;
using PropertyManagerFL.Infrastructure.Context;

using System.Data;

namespace PropertyManagerFL.Infrastructure.Repositories
{
    public class ProprietarioRepository : IProprietarioRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<ProprietarioRepository> _logger;

        public ProprietarioRepository(DapperContext context, ILogger<ProprietarioRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> Insert(NovoProprietario entity)
        {
            try
            {
                var parameters = BuildParameters(entity);

                using (var connection = _context.CreateConnection())
                {
                    int insertedId = await connection.QueryFirstAsync<int>("usp_Proprietarios_Insert",
                         param: parameters, commandType: CommandType.StoredProcedure);

                    if (insertedId > 0)
                    {
                        await connection.ExecuteAsync(
                            "UPDATE Proprietarios SET IBAN = @IBAN WHERE Id = @Id",
                            new { IBAN = entity.IBAN, Id = insertedId });
                    }

                    return insertedId;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed");
                return -1;
            }
        }

        public async Task<bool> Update(AlteraProprietario entity)
        {
            try
            {
                var parameters = BuildParameters(entity);
                parameters.Add("@Id", entity.Id);

                using (var connection = _context.CreateConnection())
                {
                    var updateOk = await connection.ExecuteAsync("usp_Proprietarios_Update",
                         param: parameters, commandType: CommandType.StoredProcedure);

                    await connection.ExecuteAsync(
                        "UPDATE Proprietarios SET IBAN = @IBAN WHERE Id = @Id",
                        new { IBAN = entity.IBAN, Id = entity.Id });

                    return updateOk > 0;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed");
                return false;
            }
        }

        private static DynamicParameters BuildParameters(NovoProprietario entity)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Nome", entity.Nome);
            parameters.Add("@Morada", entity.Morada);
            parameters.Add("@CodPostal", entity.CodPostal);
            parameters.Add("@Naturalidade", entity.Naturalidade);
            parameters.Add("@ID_EstadoCivil", entity.ID_EstadoCivil);
            parameters.Add("@DataNascimento", entity.DataNascimento);
            parameters.Add("@Identificacao", entity.Identificacao);
            parameters.Add("@ValidadeCC", entity.ValidadeCC);
            parameters.Add("@NIF", entity.NIF);
            parameters.Add("@Contacto", entity.Contacto);
            parameters.Add("@eMail", entity.eMail);
            parameters.Add("@Notas", entity.Notas);
            return parameters;
        }

        public async Task Delete(int id)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Id", id);

                using (var connection = _context.CreateConnection())
                {
                    await connection.ExecuteAsync("usp_Proprietarios_Delete",
                    param: parameters, commandType: CommandType.StoredProcedure);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed");
            }
        }

        public int GetFistId()
        {
            throw new NotImplementedException();
        }


        public IEnumerable<Proprietario> Query(string where = "")
        {
            throw new NotImplementedException();
        }

        public async Task<Proprietario> Query_ById(int Id)
        {
            throw new NotImplementedException();
        }

        public string RegistoComErros(Proprietario proprietario)
        {
            throw new NotImplementedException();
        }

        public async Task< bool> TableHasData()
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var output = await connection.QueryFirstOrDefaultAsync<bool>("usp_Proprietarios_Existe",
                        commandType: CommandType.StoredProcedure);
                    return output;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed");
                return false;
            }

        }
        public int GetFirstId()
        {
            var query = "SELECT TOP 1 Id FROM Proprietarios";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var output = connection.QueryFirstOrDefault<int>(query);
                    return output;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed");
                return -1;
            }

        }

        public async Task<ProprietarioVM> GetProprietario_ById(int id)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var output = await connection.QueryFirstOrDefaultAsync<ProprietarioVM>("usp_Proprietarios_GetById",
                        param: new { Id = id }, commandType: CommandType.StoredProcedure);

                    if (output is not null)
                    {
                        output.IBAN = await connection.QueryFirstOrDefaultAsync<string>(
                            "SELECT IBAN FROM Proprietarios WHERE Id = @Id", new { Id = id });
                    }

                    return output!;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed");
                return null!;
            }
        }
    }
}
