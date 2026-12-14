namespace PropertyManagerFL.Core.Entities
{
    public class Disputa
    {
        public int Id { get; set; }
        public int Id_Fracao { get; set; }
        public int? Id_Arrendamento { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? Notas { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataResolucao { get; set; }
        public byte Estado { get; set; } // 1=Aberto, 2=Resolvido
        public byte? Resultado { get; set; } // 1=MantemAlugada, 2=FicouLivre

        // read/display (populated by SPs)
        public string? FracaoDescricao { get; set; }
        public string? ImovelDescricao { get; set; }
        public int? Id_Imovel { get; set; }
        public int? Id_Inquilino { get; set; }
        public string? NomeInquilino { get; set; }
        public bool EmLitigio { get; set; }
    }

    public class DisputaPasso
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public DateTime Data { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }
}
