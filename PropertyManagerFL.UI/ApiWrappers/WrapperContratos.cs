using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.Interfaces.Services.Contract;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Fiadores;
using PropertyManagerFL.Application.ViewModels.Fracoes;
using PropertyManagerFL.Application.ViewModels.Imoveis;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using PropertyManagerFL.Application.ViewModels.MailMerge;
using PropertyManagerFL.Application.ViewModels.Proprietarios;
using PropertyManagerFLApplication.Utilities;
using System.Globalization;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.UI.ApiWrappers
{
    public class WrapperContratos : IContratoService
    {
        private readonly ILogger<WrapperContratos> _logger;
        readonly IProprietarioService _svcProprietarios;
        readonly IInquilinoService _svcInquilinos;
        readonly IFiadorService _svcFiadores;
        readonly IImovelService _svcImoveis;
        readonly IFracaoService _svcFracoes;
        readonly IMailMergeService _MailMergeSvc;
        readonly ILookupTableService _svcLookupTable;
        private readonly IAppSettingsService _appSettingsService;


        ArrendamentoVM _arrendamento = default!;

        public WrapperContratos(ILogger<WrapperContratos> logger,
                                IProprietarioService repoProprietarios,
                                IInquilinoService repoInquilinos,
                                IImovelService repoImoveis,
                                IFracaoService repoFracoes,
                                IMailMergeService mailMergeSvc,
                                ILookupTableService repoLookupTable,
                                IArrendamentoService svcArrendamentos,
                                IFiadorService svcFiadores,
                                IAppSettingsService appSettingsService)
        {
            _logger = logger;
            _svcProprietarios = repoProprietarios;
            _svcInquilinos = repoInquilinos;
            _svcImoveis = repoImoveis;
            _svcFracoes = repoFracoes;
            _MailMergeSvc = mailMergeSvc;
            _svcLookupTable = repoLookupTable;
            _svcFiadores = svcFiadores;
            _appSettingsService = appSettingsService;
        }

        private Task<CultureInfo> GetLetterCultureAsync()
        {
            // O idioma dos documentos emitidos é sempre o português. As versões
            // em inglês, espanhol e francês existem apenas como traduções de
            // cortesia na pré-visualização de modelos de carta.
            return Task.FromResult(DocumentCulture.GetCultureInfo(DocumentCulture.DefaultCultureName));
        }

        public async Task AtualizaSituacaoFracao(int IdFracao)
        {
            await _svcFracoes.MarcaFracaoComoAlugada(IdFracao);
        }

        public async Task<string> EmiteContrato(Contrato? contrato)
        {
            var letterCulture = await GetLetterCultureAsync();

            string[] aCampos = new string[] {
                "LocalEmissao",
                "NomeOutorgante_1", "NomeOutorgante_2", "NomeOutorgante_3",
                "DtNasc_O_1", "DtNasc_O_2", "DtNasc_O_3",
                "MoradaOutorgante_1", "MoradaOutorgante_2", "MoradaOutorgante_3",
                "NaturalidadeOutorgante_1", "NaturalidadeOutorgante_2", "NaturalidadeOutorgante_3",
                "EC_Outorgante_1", "EC_Outorgante_2", "EC_Outorgante_3",
                "CC_Outorgante_1", "CC_Outorgante_2", "CC_Outorgante_3",
                "ValidadeCC_Outorgante_1", "ValidadeCC_Outorgante_2", "ValidadeCC_Outorgante_3",
                "NIF_Outorgante_1", "NIF_Outorgante_2", "NIF_Outorgante_3",
                "Letra", "Andar", "Lado", 
                "MoradaImovel", "Freguesia", "Concelho",
                "Artigo", "LicencaHabitacao", "DataLicencaHabitacao", "Quartos", "MesesContrato", 
                "DataInicioContrato", "DiaInicioContrato", "MesInicioContrato", "AnoInicioContrato",
                "ValorRenda", "ValorRendaExtenso"
            };


            string[] aDados = new string[] {
                contrato.LocalEmissao ?? string.Empty,
                contrato!.Proprietario!.Nome,
                contrato!.Inquilino!.Nome,
                contrato!.Fiador!.Nome,

                contrato.Proprietario.DataNascimento.ToString("d", letterCulture),
                contrato.Inquilino.DataNascimento.ToString("d", letterCulture),
                contrato.Fiador.DataNascimento.ToString("d", letterCulture),

                contrato.Proprietario.Morada,
                contrato.Inquilino.Morada,
                contrato.Fiador.Morada,

                contrato.Proprietario.Naturalidade,
                contrato.Inquilino.Naturalidade,
                contrato.Fiador.Naturalidade,

                contrato.Proprietario.EstadoCivil,
                contrato.Inquilino.EstadoCivil,
                contrato.Fiador.EstadoCivil,

                contrato.Proprietario.Identificação,
                contrato.Inquilino.Identificação,
                contrato.Fiador.Identificação,

                contrato.Proprietario.Validade_CC.ToString("d", letterCulture),
                contrato.Inquilino.Validade_CC.ToString("d", letterCulture),
                contrato.Fiador.Validade_CC.ToString("d", letterCulture),

                contrato.Proprietario.NIF,
                contrato.Inquilino.NIF,
                contrato.Fiador.NIF,

                contrato.LetraFracao!,
                contrato.Andar!,
                contrato.Lado!,

                contrato.MoradaImovel + ", " + contrato.Numero,
                contrato.FreguesiaFracao!,
                contrato.ConcelhoFracao!,

                contrato.Artigo!,
                contrato.LicencaHabitacao!,
                contrato.DataEmissaoLicencaHabitacao.ToString("d", letterCulture),
                contrato.Quartos!,
                "36",

                contrato.Inicio.ToString("d", letterCulture),
                contrato.Inicio.ToString("dd", letterCulture),
                contrato.Inicio.ToString("MMMM", letterCulture).ToTitleCase(letterCulture),
                contrato.Inicio.ToString("yyyy", letterCulture),

                contrato.Valor_Renda.ToString("N2", letterCulture),
                contrato.Valor_Renda_Extenso!
            };

            try
            {
                if (!contrato.ContratoEmitido) 
                {
                    var mergeModel = new MailMergeModel()
                    {
                        CodContrato = _arrendamento.Id,
                        TipoDocumentoEmitido = DocumentoEmitido.ContratoArrendamento,
                        DocumentHeader = "",
                        MergeFields = aCampos,
                        ValuesFields = aDados,
                        WordDocument = "ContratoArrendamento.dotx",
                        Culture = letterCulture.Name,
                        SaveFile = true,
                        Referral = true,
                        HasGuarantor = contrato.HasGuarantor
                    };

                    var result = await _MailMergeSvc.MailMergeLetter(mergeModel); // returns the full path of the generated file (docx)

                    return result;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                // Devolver "" (e não "Error") para que Emite_Contrato trate isto como falha
                // e não marque o contrato como emitido com um caminho inválido.
                _logger.LogError(ex, "Falha ao emitir o contrato. Contrato={Contrato}; Inquilino={Inquilino}",
                    _arrendamento?.Id, _arrendamento?.NomeInquilino);
                return string.Empty;
            }
        }

        public async Task<Contrato> GetDadosContrato(ArrendamentoVM DadosArrendamento)
        {
            _arrendamento = DadosArrendamento;
            var letterCulture = await GetLetterCultureAsync();

            int IdProprietario = await _svcProprietarios.GetFirstId(); // nesta versão da aplicação, só existe um proprietário...
            ProprietarioVM DadosProprietario = await _svcProprietarios.GetProprietario_ById(IdProprietario);

            InquilinoVM DadosInquilino = await _svcInquilinos.GetInquilino_ById(_arrendamento.ID_Inquilino);


            FracaoVM DadosFracao = await _svcFracoes.GetFracao_ById(_arrendamento.ID_Fracao);
            ImovelVM DadosImovel = await _svcImoveis.GetImovel_ById(DadosFracao.Id_Imovel);

            FiadorVM DadosFiador = await _svcFiadores.GetFiador_ById(_arrendamento.ID_Fiador);
            var hasGuarantor = DadosFiador is not null && DadosFiador.Id > 0;

            string tipologia = await NormalizeLookupDescription(DadosFracao.Tipologia, "TipologiaFracao"); 
            string estadoCivilProprietario = await NormalizeLookupDescription(DadosProprietario.ID_EstadoCivil, "EstadoCivil");
            string estadoCivilInquilino = await NormalizeLookupDescription(DadosInquilino.ID_EstadoCivil, "EstadoCivil"); 
            string estadoCivilFiador = hasGuarantor
                ? await NormalizeLookupDescription(DadosFiador!.ID_EstadoCivil, "EstadoCivil")
                : string.Empty;

            string quartos = tipologia.Length > 1 ? tipologia.Substring(1) : ""; // T1, T2, ...

            var settings = await _appSettingsService.GetSettingsAsync();
            var mesesCaucao = settings.MesesCaucao > 0 ? settings.MesesCaucao : (byte)1;
            var validadeCertificadoAnos = settings.ValidadeCertificadoEnergeticoEmAnos > 0 ? settings.ValidadeCertificadoEnergeticoEmAnos : (byte)10;

            Contrato contrato = new Contrato()
            {
                Proprietario = new DadosOutorgante()
                {
                    Nome = DadosProprietario.Nome!,
                    DataNascimento = DadosProprietario.DataNascimento,
                    Morada = DadosProprietario.Morada!,
                    Naturalidade = DadosProprietario.Naturalidade!,
                    EstadoCivil = estadoCivilProprietario,
                    Identificação = DadosProprietario.Identificacao!,
                    Validade_CC = DadosProprietario.ValidadeCC,
                    NIF = DadosProprietario.NIF!
                },
                Inquilino = new DadosOutorgante()
                {
                     Id = DadosInquilino.Id,
                    Nome = DadosInquilino.Nome,
                    DataNascimento = DadosInquilino.DataNascimento,
                    Morada = DadosInquilino.Morada,
                    Naturalidade = DadosInquilino.Naturalidade,
                    EstadoCivil = estadoCivilInquilino,
                    Identificação = DadosInquilino.Identificacao!,
                    Validade_CC = DadosInquilino.ValidadeCC,
                    NIF = DadosInquilino.NIF!
                },
                Fiador = hasGuarantor
                    ? new DadosOutorgante()
                    {
                        Nome = DadosFiador!.Nome!,
                        Morada = DadosFiador.Morada!,
                        EstadoCivil = estadoCivilFiador,
                        Identificação = DadosFiador.Identificacao!,
                        Validade_CC = DadosFiador.ValidadeCC,
                        NIF = DadosFiador.NIF!
                    }
                    : new DadosOutorgante
                    {
                        Nome = string.Empty,
                        Morada = string.Empty,
                        EstadoCivil = string.Empty,
                        Identificação = string.Empty,
                        NIF = string.Empty
                    },
                IdFracao = DadosFracao.Id,
                LetraFracao = DadosFracao.Lado,  // TODO - não existe esta informação, será necessária?
                Andar = DadosFracao.Andar,
                Lado = DadosFracao.Lado,
                MoradaImovel = DadosImovel.Morada,
                Numero = DadosImovel.Numero,
                FreguesiaFracao = DadosImovel.FreguesiaImovel,
                ConcelhoFracao = DadosImovel.ConcelhoImovel,
                LocalEmissao = DadosImovel.ConcelhoImovel,
                CamaraEmissoraLicencaHabitacao = DadosImovel.ConcelhoImovel,
                EmissorCertificadoEnergetico = DadosImovel.ConcelhoImovel,
                CertificadoEnergetico = DadosFracao.CertificadoEnergetico, 
                ValidadeEmissaoCertificadoEnergetico = (DadosFracao.DataEmissaoCertificadoEnergetico == default
                    ? DateTime.UtcNow
                    : DadosFracao.DataEmissaoCertificadoEnergetico.AddYears(validadeCertificadoAnos)).ToString("d", letterCulture),
                Artigo = DadosFracao.Matriz, // TODO alterar bd, criar entrada para recolha desta informação                
                MatrizPredial = DadosFracao.Matriz,
                Quartos = quartos,
                LicencaHabitacao = DadosFracao.LicencaHabitacao,
                DataEmissaoLicencaHabitacao = DadosFracao.DataEmissaoLicencaHabitacao,
                Prazo = DadosArrendamento.Prazo_Meses,
                Inicio = DadosArrendamento.Data_Inicio,
                Termo = DadosArrendamento.Data_Fim,
                ContratoEmitido = DadosArrendamento.ContratoEmitido,
                HasGuarantor = hasGuarantor,
                Valor_Renda = DadosArrendamento.Valor_Renda,
                Valor_Renda_Extenso = ValorPorExtenso.ToEuro(DadosArrendamento.Valor_Renda, letterCulture),
                Valor_Caucao = DadosArrendamento.Valor_Renda * mesesCaucao,
                IBAN = DadosProprietario.IBAN
            };

            return contrato;
        }

        private async Task<string> NormalizeLookupDescription(int fkId, string tableToSearch)
        {
            if (fkId <= 0)
            {
                return string.Empty;
            }

            try
            {
                var normalizedString = await _svcLookupTable.GetDescription(fkId, tableToSearch);
                return normalizedString.Replace("\"", "").Replace("\\\\", "\\");
            }
            catch (HttpRequestException ex)
            {
                // Um código de lookup inválido não deve impedir a emissão do
                // contrato; o campo fica vazio e o utilizador corrige os dados.
                _logger.LogWarning(ex, "Lookup {Table} com o id {Id} não encontrado", tableToSearch, fkId);
                return string.Empty;
            }
        }
    }
}
