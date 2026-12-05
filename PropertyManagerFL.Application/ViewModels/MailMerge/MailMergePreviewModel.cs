using System;

namespace PropertyManagerFL.Application.ViewModels.MailMerge
{
    public class MailMergePreviewModel
    {
        public string TemplateBase64 { get; set; } = string.Empty;
        public string[] MergeFields { get; set; } = Array.Empty<string>();
        public string[] ValuesFields { get; set; } = Array.Empty<string>();
        /// <summary>
        /// Cultura do documento pré-visualizado. Fora de português a pré-visualização
        /// é marcada como tradução de cortesia (marca de água e rodapé).
        /// </summary>
        public string Culture { get; set; } = string.Empty;
    }
}
