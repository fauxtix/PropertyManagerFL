namespace PropertyManagerFL.Application.ViewModels.Recebimentos
{
    public class NovoProcessamentoRendas
    {
        public int Mes { get; set; }
        public int Ano { get; set; }
        public DateTime DataProcessamento { get; set; }
        public decimal TotalRecebido { get; set; }
        public decimal TaxaIRS { get; set; }
        public decimal ValorLiquido { get; set; }
    }
}
