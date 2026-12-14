namespace PropertyManagerFL.Application.ViewModels.Fracoes
{
    public class FracaoVM
    {
        public int Id { get; set; }
        public bool Ativa { get; set; }
        public string? Descricao { get; set; }
        public decimal ValorRenda { get; set; }
        public double AreaBrutaPrivativa { get; set; } = 0;
        public double AreaBrutaDependente { get; set; } = 0;
        public int CasasBanho { get; set; } = 1;
        public bool Varanda { get; set; } = true;
        public bool Terraco { get; set; } = false;
        public bool Garagem { get; set; } = false;
        public bool Arrecadacao { get; set; } = true;
        public bool GasCanalizado { get; set; }
        public bool CozinhaEquipada { get; set; }
        public bool LugarEstacionamento { get; set; } = false;
        public bool Fotos { get; set; } = false;
        public string? Notas { get; set; } = "";
        public string? Matriz { get; set; }
        public string? LicencaHabitacao { get; set; }
        public DateTime DataEmissaoLicencaHabitacao { get; set; }
        public string? Andar { get; set; }
        public string? Lado { get; set; }
        public string? AnoUltAvaliacao { get; set; }
        public decimal ValorUltAvaliacao { get; set; }

        // FK's
        public int Id_Imovel { get; set; }
        public string? DescricaoImovel { get; set; }
        public int Situacao { get; set; }
        public string? SituacaoFracao { get; set; }
        public bool IsAlienada { get; set; }
        public DateTime? DataAlienacao { get; set; }
        public int? TipoAlienacao { get; set; }
        public decimal? AlienacaoValor { get; set; }
        public string? AlienacaoComprador { get; set; }
        public string? AlienacaoNotas { get; set; }
        public bool HasHistory { get; set; }
        public bool EmLitigio { get; set; }
        public bool CanEdit => !IsAlienada && !EmLitigio;
        public bool CanDelete => !IsAlienada && !HasHistory && !EmLitigio;
        public int Conservacao { get; set; }
        public string? EstadoConservacao { get; set; }
        public int Id_TipoPropriedade { get; set; }
        public string? TipoPropriedade { get; set; }
        public int Tipologia { get; set; }
        public string? TipologiaFracao { get; set; }
        public int ID_CertificadoEnergetico { get; set; }
        public string? CertificadoEnergetico { get; set; }
        public DateTime DataEmissaoCertificadoEnergetico { get; set; }


        // Navigation property (unit images)
        public List<NovaImagemFracao>? Imagens { get; set; }
        public SeguroVM? Apolice { get; set; }
    }
}
