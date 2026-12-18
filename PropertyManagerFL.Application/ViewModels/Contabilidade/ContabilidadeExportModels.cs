namespace PropertyManagerFL.Application.ViewModels.Contabilidade;

/// <summary>
/// Mapping origin kinds used by the accounting export.
/// </summary>
public static class ContabilidadeExportOrigemTipos
{
    public const string Renda = "Renda";
    public const string TipoRecebimento = "TipoRecebimento";
    public const string CategoriaDespesa = "CategoriaDespesa";
    public const string TipoDespesa = "TipoDespesa";
}

public static class ContabilidadeExportFormatos
{
    public const string Csv = "CSV";
    public const string Xlsx = "XLSX";
}

public class ExportacaoContabilPerfilVM
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Formato { get; set; } = ContabilidadeExportFormatos.Csv;
    public string Separador { get; set; } = ";";
    public string DecimalSeparador { get; set; } = ",";
    public string Codificacao { get; set; } = "utf-8";
    public string FormatoData { get; set; } = "dd/MM/yyyy";
    public List<ExportacaoContabilMapeamentoVM> Mapeamentos { get; set; } = new();
}

public class ExportacaoContabilMapeamentoVM
{
    public int Id { get; set; }
    public int PerfilId { get; set; }
    public string OrigemTipo { get; set; } = string.Empty;
    public int OrigemId { get; set; }
    public string ContaDestino { get; set; } = string.Empty;
    public string? DescricaoDestino { get; set; }
}

public class OrigemMapeamentoVM
{
    public string OrigemTipo { get; set; } = string.Empty;
    public int OrigemId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    /// <summary>Optional grouping/context (e.g. the expense category of an expense type).</summary>
    public string? Contexto { get; set; }
}

public class ContabilidadeExportFiltro
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public bool IncluirRendas { get; set; } = true;
    public bool IncluirDespesas { get; set; } = true;
    public int PerfilId { get; set; }
    /// <summary>Optional override of the profile format: CSV or XLSX.</summary>
    public string? Formato { get; set; }
    /// <summary>Optional display name of the user that requested the export (stored in the batch log).</summary>
    public string? Utilizador { get; set; }
}

public class ExportacaoContabilLinhaVM
{
    public DateTime Data { get; set; }
    /// <summary>Rendimento or Despesa.</summary>
    public string Tipo { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string? Entidade { get; set; }
    public string? NIF { get; set; }
    public string? Fracao { get; set; }
    public string? Localizacao { get; set; }
    public string? Categoria { get; set; }
    public string? Descricao { get; set; }
    public string? FormaPagamento { get; set; }
    public string ContaDestino { get; set; } = string.Empty;
    public string? DescricaoConta { get; set; }
    public decimal Valor { get; set; }
    public decimal? ValorPrevisto { get; set; }
    public decimal? ValorEmFalta { get; set; }
    public string? Notas { get; set; }
    public string? OrigemTipo { get; set; }
    public int? OrigemId { get; set; }
    public string? OrigemFallbackTipo { get; set; }
    public int? OrigemFallbackId { get; set; }
    public bool Mapeado { get; set; }
}

public class ExportacaoContabilDadosVM
{
    public List<ExportacaoContabilLinhaVM> Linhas { get; set; } = new();
    public decimal TotalAppRendimentos { get; set; }
    public decimal TotalAppDespesas { get; set; }
}

public class ExportacaoContabilResumoContaVM
{
    public string Conta { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class ExportacaoContabilTotalVM
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class ExportacaoContabilNaoMapeadoVM
{
    public string OrigemTipo { get; set; } = string.Empty;
    public int OrigemId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }
}

public class ExportacaoContabilPreviewVM
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int TotalLinhas { get; set; }
    public List<ExportacaoContabilLinhaVM> Linhas { get; set; } = new();
    public List<ExportacaoContabilResumoContaVM> TotaisPorConta { get; set; } = new();
    public List<ExportacaoContabilTotalVM> TotaisPorTipo { get; set; } = new();
    public decimal TotalRendimentos { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal TotalGeral { get; set; }
    public decimal TotalAppRendimentos { get; set; }
    public decimal TotalAppDespesas { get; set; }
    public decimal TotalAppGeral { get; set; }
    public bool FechamentoOk { get; set; }
    public List<ExportacaoContabilNaoMapeadoVM> NaoMapeados { get; set; } = new();
    public bool PodeExportar { get; set; }
    public string? MensagemBloqueio { get; set; }
}

public class ExportacaoContabilLoteVM
{
    public int Id { get; set; }
    public int? PerfilId { get; set; }
    public string PerfilNome { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public bool IncluirRendas { get; set; }
    public bool IncluirDespesas { get; set; }
    public string Formato { get; set; } = string.Empty;
    public string FicheiroNome { get; set; } = string.Empty;
    public int NumeroLinhas { get; set; }
    public decimal TotalRendimentos { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal TotalGeral { get; set; }
    public string? Utilizador { get; set; }
    public DateTime DataExportacao { get; set; }
}

public class ContabilidadeExportResultadoVM
{
    public string? Erro { get; set; }
    public bool Sucesso => string.IsNullOrEmpty(Erro);
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public byte[]? Conteudo { get; set; }
}
