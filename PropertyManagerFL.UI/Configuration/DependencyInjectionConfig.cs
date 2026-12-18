using EmailService;
using PropertyManagerFL.Application.Interfaces.DapperContext;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.Security;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.Interfaces.Services.Contract;
using PropertyManagerFL.Application.Interfaces.Services.Email;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.Interfaces.Services.Stats;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.Validator;
using PropertyManagerFL.Infrastructure.Adapters;
using PropertyManagerFL.Infrastructure.Context;
using PropertyManagerFL.Infrastructure.Repositories;
using PropertyManagerFL.Infrastructure.Services.CommonServices;
using PropertyManagerFL.Infrastructure.Security;
using PropertyManagerFL.UI.ApiWrappers;
using PropertyManagerFL.UI.Services;
using PropertyManagerFL.UI.Services.ClientApi;

namespace PropertyManagerFL.UI;

/// <summary>
/// Dependency Injection
/// </summary>
public static class DependencyInjectionConfig
{
    /// <summary>
    /// Add Dependency Injection Configuration
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    public static void AddServicesDependencyInjectionConfiguration(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddTransient<IValidationService, ValidationService>();
        services.AddScoped<IDapperContext, DapperContext>();
        services.AddScoped<IAppSettingsRepository, AppSettingsRepository>();
        services.AddScoped<IDataSecurityRepository, DataSecurityRepository>();
        services.AddTransient<ILookupTableService, WrapperLookupTables>();

        services.AddTransient<IInquilinoService, WrapperInquilinos>();
        services.AddTransient<IFiadorService, WrapperFiadores>();

        services.AddTransient<IProprietarioService, WrapperProprietario>();
        services.AddTransient<IFracaoService, WrapperFracoes>();
        services.AddTransient<IArrendamentoService, WrapperArrendamentos>();
        services.AddTransient<WrapperDisputas>();
        services.AddTransient<IDisputaService>(sp => sp.GetRequiredService<WrapperDisputas>());
        services.AddTransient<IDisputaExportService>(sp => sp.GetRequiredService<WrapperDisputas>());
        services.AddTransient<IContratoService, WrapperContratos>();
        services.AddTransient<IImovelService, WrapperImoveis>();
        services.AddTransient<IDocumentosService, WrapperDocumentos>();
        services.AddTransient<IHistoricoEnvioCartasService, WrapperHistoricoEnvioCartas>();
        services.AddTransient<IContactosService, WrapperContactos>();
        services.AddTransient<IDespesaService, WrapperDespesas>();
        services.AddTransient<IRecebimentoService, WrapperRecebimentos>();
        services.AddTransient<ICC_InquilinoService, WrapperCC_Inquilinos>();
        services.AddTransient<ITipoDespesaService, WrapperTipoDespesa>();
        services.AddTransient<ITipoContactoService, WrapperTipoContacto>();
        services.AddTransient<ITipoDespesaService, WrapperTipoDespesa>();
        services.AddTransient<ITipoPropriedadeService, WrapperTipoPropriedade>();
        services.AddTransient<ITipoRecebimentoService, WrapperTipoRecebimento>();
        services.AddTransient<IUtilizadorService, WrapperUtilizadores>();
        services.AddTransient<iHelpManagerService, WrapperHelpManager>();
        services.AddTransient<ILogService, WrapperAppLogs>();

        services.AddTransient<ICodigosPostais, WrapperCodigosPostais>();

        services.AddTransient<IMailMergeService, WrapperMailMerge>();
        services.AddTransient<IBackupDatabaseService, WrapperBackupDatabase>();
        services.AddTransient<IStatsService, WrapperStats>();
        services.AddTransient<IMessagesService, WrapperMessages>();
        services.AddTransient<IClientEmailService, WrapperEMail>();

        services.AddTransient<ILetterTemplatesService, WrapperLetterTemplates>();
        services.AddTransient<IDistritosConcelhosService, WrapperDistritosConcelhos>();
        services.AddTransient<HttpClientConfigurationService>();

        if (environment.IsDevelopment())
        {
            // Em Development não há SMTP: o e-mail (incluindo o link de confirmação)
            // vai para o log e o registo fica utilizável sem servidor de correio.
            services.AddScoped<IEmailSender, DevelopmentEmailSender>();
        }
        else
        {
            services.AddScoped<IEmailSender, EmailSender>();
        }

        services.AddScoped<IAppSettingsService, WrapperAppSettings>();
        services.AddScoped<IAppointmentsService, WrapperAppointments>();
        services.AddScoped<AppointmentAdaptor>();
        services.AddScoped<ThemeStateService>();
        services.AddScoped<WrapperNotifications>();
        services.AddScoped<INotificationService, WrapperNotifications>();
        services.AddScoped<NotificationClientService>();
        services.AddScoped<INotificationTextFormatter, NotificationTextFormatter>();
        services.AddTransient<IContabilidadeExportService, WrapperContabilidadeExport>();
        services.AddTransient<IRelatoriosService, WrapperRelatorios>();

    }
}