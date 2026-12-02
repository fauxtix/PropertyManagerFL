using Dapper;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.DapperContext;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Core.Entities;
using System.Data;

namespace PropertyManagerFL.Infrastructure.Repositories;
public class AppSettingsRepository : IAppSettingsRepository
{
    private readonly IDapperContext _context;
    private readonly ILogger<AppSettingsRepository> _logger;

    public AppSettingsRepository(IDapperContext context, ILogger<AppSettingsRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApplicationSettings> GetSettingsAsync()
    {
        try
        {
            using (var connection = _context.CreateConnection())
            {
                string sql = "SELECT TOP 1 * FROM ApplicationSettings";
                var result = (await connection.QueryFirstOrDefaultAsync<ApplicationSettings>(sql));
                return result;
            }

        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Operation failed");
            return new ApplicationSettings();
        }
    }

    public async Task UpdateSettingsAsync(ApplicationSettings settings)
    {

        var parameters = new DynamicParameters();

        parameters.Add("@DisplayName", settings?.DisplayName);
        parameters.Add("@Username", settings?.Username);
        parameters.Add("@Password", settings?.Password);
        parameters.Add("@Port", settings?.Port);
        parameters.Add("@Host", settings?.Host);

        parameters.Add("@FromEmail", settings?.FromEmail);
        parameters.Add("@SmtpServer", settings?.SmtpServer);
        parameters.Add("@EmailPort", settings?.EmailPort);
        parameters.Add("@EmailUsername", settings?.EmailUsername);
        parameters.Add("@EmailPassword", settings?.EmailPassword);

        parameters.Add("@HotMailHostname", settings?.HotmailHostname);
        parameters.Add("@HotmailPort", settings?.HotmailPort);
        parameters.Add("@UseSSL", settings?.UseSSL);
        parameters.Add("@HotmailUsername", settings?.HotmailUsername);
        parameters.Add("@HotmailPassword", settings?.HotmailPassword);

        parameters.Add("@PaperCutSmtpServer", settings?.PaperCutSmtpServer);
        parameters.Add("@PaperCutPort", settings?.PaperCutPort);
        parameters.Add("@EnableSsl", settings?.EnableSSL);

        try
        {
            using (var connection = _context.CreateConnection())
            {
                string sp_Name = "usp_AppSettings_Update";
                var result = (await connection.ExecuteAsync(sp_Name, param: parameters, commandType: CommandType.StoredProcedure));
                return;
            }

        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Operation failed");
        }
    }

    public async Task UpdateOtherSettingsAsync(ApplicationSettings settings)
    {

        var parameters = new DynamicParameters();

        parameters.Add("@PrazoContratoEmAnos", settings.PrazoContratoEmAnos);
        parameters.Add("@PrazoEnvioCartaAtraso", settings?.PrazoEnvioCartaAtraso);
        parameters.Add("@PrazoEnvioCartaAumento", settings?.PrazoEnvioCartaAumento);
        parameters.Add("@CartasAumentoAutomaticas", settings?.CartasAumentoAutomaticas);
        parameters.Add("@PrazoEnvioCartaRevogacao", settings?.PrazoEnvioCartaRevogacao);
        parameters.Add("@PrazoRespostaCartaAtraso", settings?.PrazoRespostaCartaAtraso);
        parameters.Add("@PrazoRespostaCartaAumento", settings?.PrazoRespostaCartaAumento);
        parameters.Add("@PrazoRespostaCartaRevogacao", settings?.PrazoRespostaCartaRevogacao);

        parameters.Add("@RenovacaoAutomatica", settings?.RenovacaoAutomatica);
        parameters.Add("@ComprovativoIRS", settings?.ComprovativoIRS);
        parameters.Add("@ComprovativoReciboVencimento", settings?.ComprovativoReciboVencimento);
        parameters.Add("@CaucaoRequerida", settings?.CaucaoRequerida);

        parameters.Add("@PrazoInspecaoGas", settings?.PrazoInspecaoGas);

        parameters.Add("@PercentagemMultaPorAtrasoPagamento", settings?.PercentagemMultaPorAtrasoPagamento);

        parameters.Add("@TaxaIRS", settings?.TaxaIRS);

        parameters.Add("@BackupBaseDados", settings?.BackupBaseDados);
        parameters.Add("@BackupOutrosFicheiros", settings?.BackupOutrosFicheiros);
        parameters.Add("@DefaultLanguage", settings?.DefaultLanguage);
        parameters.Add("@ApiKey", settings?.ApiKey);

        try
        {
            using (var connection = _context.CreateConnection())
            {
                string sp_Name = "usp_AppOtherSettings_Update";
                var result = (await connection.ExecuteAsync(sp_Name, param: parameters, commandType: CommandType.StoredProcedure));

                await connection.ExecuteAsync(
                    "UPDATE ApplicationSettings SET MesesCaucao = @MesesCaucao, ValidadeCertificadoEnergeticoEmAnos = @ValidadeCertificadoEnergeticoEmAnos, MarketProfile = @MarketProfile",
                    new
                    {
                        MesesCaucao = settings!.MesesCaucao,
                        ValidadeCertificadoEnergeticoEmAnos = settings!.ValidadeCertificadoEnergeticoEmAnos,
                        MarketProfile = string.IsNullOrWhiteSpace(settings.MarketProfile) ? "PT" : settings.MarketProfile
                    });

                return;
            }

        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Operation failed");
        }
    }

    public async Task InitializeRentProcessingTables()
    {
        try
        {
            using (var connection = _context.CreateConnection())
            {
                string sp_Name = "usp_Development_ResetRentsYearUpdate";
                var result = (await connection.ExecuteAsync(sp_Name, commandType: CommandType.StoredProcedure));
                sp_Name = "usp_Development_initializeRentPaymentTables";
                result = (await connection.ExecuteAsync(sp_Name, commandType: CommandType.StoredProcedure));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Operation failed initializing rent processing tables");
            throw;
        }
    }

    public async Task UpdateLanguageAsync(string language)
    {
        try
        {
            using (var connection = _context.CreateConnection())
            {
                string sp_Name = "usp_AppSettings_UpdateLanguage";
                var result = (await connection.ExecuteAsync(sp_Name, 
                    new { DefaultLanguage = language},
                    commandType: CommandType.StoredProcedure));
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
}

