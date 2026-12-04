using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.Application.ViewModels.MailMerge
{
    public class MailMergeModel
    {
        public int CodContrato { get; set; }
        public string WordDocument { get; set; } = string.Empty;
        /// <summary>Cultura escolhida pelo utilizador (ex.: pt-PT, en-US) para escolher o template e formatar os valores.</summary>
        public string Culture { get; set; } = string.Empty;
        public string[]? MergeFields { get; set; }
        public string[]? ValuesFields { get; set; }
        public string DocumentHeader { get; set; } = string.Empty;
        public bool Referral { get; set; }
        public bool SaveFile { get; set; }
        /// <summary>Indica se o contrato tem fiador. Se falso, o bloco do fiador é omitido.</summary>
        public bool HasGuarantor { get; set; } = true;
        public DocumentoEmitido TipoDocumentoEmitido { get; set; }
    }
}
