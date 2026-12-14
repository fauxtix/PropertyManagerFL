namespace PropertyManagerFL.Application.ViewModels.Disputas
{
    public class DisputaVM
    {
        public int Id { get; set; }
        public int Id_Fracao { get; set; }
        public int? Id_Arrendamento { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? Notas { get; set; }
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime? DataResolucao { get; set; }
        public byte Estado { get; set; } = 1; // 1=Aberto, 2=Resolvido
        public byte? Resultado { get; set; } // 1=MantemAlugada, 2=FicouLivre

        // read-only / display
        public string? FracaoDescricao { get; set; }
        public string? ImovelDescricao { get; set; }
        public int? Id_Imovel { get; set; }
        public int? Id_Inquilino { get; set; }
        public string? NomeInquilino { get; set; }
        public bool EmLitigio { get; set; }

        // Contexto de validação (não persistido): preenchido pelo UI/API a partir do
        // arrendamento e dos passos antes de validar as datas.
        public DateTime? DataInicioArrendamento { get; set; }
        public DateTime? DataPrimeiroPasso { get; set; }
        public DateTime? DataUltimoPasso { get; set; }
    }

    public class DisputaPassoVM
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public DateTime Data { get; set; } = DateTime.Today;
        public string Descricao { get; set; } = string.Empty;

        // Contexto de validação (não persistido): data de início do litígio.
        public DateTime? DataInicioDisputa { get; set; }
    }
}
