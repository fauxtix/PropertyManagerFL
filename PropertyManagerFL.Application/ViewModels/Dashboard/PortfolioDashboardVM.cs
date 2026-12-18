namespace PropertyManagerFL.Application.ViewModels.Dashboard;

public class PortfolioDashboardVM
{
    public int Ano { get; set; }
    public int TotalFracoes { get; set; }
    public int FracoesOcupadas { get; set; }
    public decimal TaxaOcupacao => TotalFracoes > 0
        ? Math.Round((decimal)FracoesOcupadas * 100m / TotalFracoes, 1)
        : 0m;
    public List<AgingBucketVM> Aging { get; set; } = new();
    public decimal TotalEmFalta => Aging.Sum(a => a.Valor);
    public List<TopDevedorVM> TopDevedores { get; set; } = new();
    public List<VencimentoProximoVM> ProximosVencimentos { get; set; } = new();
    public List<ContratoATerminarVM> ContratosATerminar { get; set; } = new();
    public List<FluxoMensalVM> FluxoMensal { get; set; } = new();
    public decimal TotalRecebidoAno => FluxoMensal.Sum(f => f.Recebido);
    public decimal TotalDespesasAno => FluxoMensal.Sum(f => f.Despesas);
}

public class AgingBucketVM
{
    /// <summary>0 = 0-30 days, 1 = 31-60, 2 = 61-90, 3 = more than 90 days.</summary>
    public int Escalao { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }
}

public class TopDevedorVM
{
    public int ID_Inquilino { get; set; }
    public string? Inquilino { get; set; }
    public decimal ValorEmFalta { get; set; }
}

public class VencimentoProximoVM
{
    public int Id { get; set; }
    public string? Fracao { get; set; }
    public string? Imovel { get; set; }
    public string? Inquilino { get; set; }
    public DateTime DataPagamento { get; set; }
    public decimal Renda { get; set; }
}

public class ContratoATerminarVM
{
    public int Id { get; set; }
    public string? Fracao { get; set; }
    public string? Imovel { get; set; }
    public string? Inquilino { get; set; }
    public DateTime DataFim { get; set; }
    public decimal Renda { get; set; }
    public int DiasRestantes { get; set; }
}

public class FluxoMensalVM
{
    public int Mes { get; set; }
    public decimal Recebido { get; set; }
    public decimal Despesas { get; set; }
}
