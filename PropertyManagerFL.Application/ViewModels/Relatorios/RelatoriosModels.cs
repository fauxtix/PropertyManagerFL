namespace PropertyManagerFL.Application.ViewModels.Relatorios;

public class RentRollVM
{
    public int Id { get; set; }
    public int ID_Fracao { get; set; }
    public string? Fracao { get; set; }
    public string? Andar { get; set; }
    public string? Lado { get; set; }
    public string? Imovel { get; set; }
    public string? Localizacao { get; set; }
    public string? Inquilino { get; set; }
    public string? NIF { get; set; }
    public string? Contacto { get; set; }
    public decimal Renda { get; set; }
    public bool Caucao { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public string? EstadoPagamento { get; set; }
    public int? UltimoAumentoAno { get; set; }
    public string? Notas { get; set; }
}

public abstract class MapaAnualLinhaBase
{
    public decimal Janeiro { get; set; }
    public decimal Fevereiro { get; set; }
    public decimal Marco { get; set; }
    public decimal Abril { get; set; }
    public decimal Maio { get; set; }
    public decimal Junho { get; set; }
    public decimal Julho { get; set; }
    public decimal Agosto { get; set; }
    public decimal Setembro { get; set; }
    public decimal Outubro { get; set; }
    public decimal Novembro { get; set; }
    public decimal Dezembro { get; set; }

    public decimal Total => Janeiro + Fevereiro + Marco + Abril + Maio + Junho
        + Julho + Agosto + Setembro + Outubro + Novembro + Dezembro;

    public decimal GetMes(int mes) => mes switch
    {
        1 => Janeiro,
        2 => Fevereiro,
        3 => Marco,
        4 => Abril,
        5 => Maio,
        6 => Junho,
        7 => Julho,
        8 => Agosto,
        9 => Setembro,
        10 => Outubro,
        11 => Novembro,
        12 => Dezembro,
        _ => 0m
    };

    public void SetMes(int mes, decimal valor)
    {
        switch (mes)
        {
            case 1: Janeiro = valor; break;
            case 2: Fevereiro = valor; break;
            case 3: Marco = valor; break;
            case 4: Abril = valor; break;
            case 5: Maio = valor; break;
            case 6: Junho = valor; break;
            case 7: Julho = valor; break;
            case 8: Agosto = valor; break;
            case 9: Setembro = valor; break;
            case 10: Outubro = valor; break;
            case 11: Novembro = valor; break;
            case 12: Dezembro = valor; break;
        }
    }
}

public class MapaAnualRendimentoVM : MapaAnualLinhaBase
{
    public int ID_Fracao { get; set; }
    public string? Fracao { get; set; }
    public string? Localizacao { get; set; }
}

public class MapaAnualDespesaVM : MapaAnualLinhaBase
{
    public int ID_Categoria { get; set; }
    public string? Categoria { get; set; }
}

public class MapaAnualResultadoVM
{
    public int Ano { get; set; }
    public List<MapaAnualRendimentoVM> RendimentosPorFracao { get; set; } = new();
    public List<MapaAnualDespesaVM> DespesasPorCategoria { get; set; } = new();
    public decimal[] TotaisRendimentosMes { get; set; } = new decimal[12];
    public decimal[] TotaisDespesasMes { get; set; } = new decimal[12];
    public decimal TotalRendimentos { get; set; }
    public decimal TotalDespesas { get; set; }
}

public class FracaoAvaliacaoVM
{
    public int Id { get; set; }
    public int ID_Fracao { get; set; }
    public string? Fracao { get; set; }
    public string? Imovel { get; set; }
    public DateTime DataAvaliacao { get; set; }
    public decimal Valor { get; set; }
    public string? Avaliador { get; set; }
    public string? Notas { get; set; }
    public DateTime RegistadoEm { get; set; }
}

public class FracaoAvaliacaoInputVM
{
    public int Id { get; set; }
    public int ID_Fracao { get; set; }
    public DateTime DataAvaliacao { get; set; }
    public decimal Valor { get; set; }
    public string? Avaliador { get; set; }
    public string? Notas { get; set; }
}
