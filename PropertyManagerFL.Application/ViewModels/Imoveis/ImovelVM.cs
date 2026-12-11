namespace PropertyManagerFL.Application.ViewModels.Imoveis
{
	public class ImovelVM
	{
		public int Id { get; set; }
		public string? Descricao { get; set; }
		public string? Morada { get; set; }
		public string? Numero { get; set; }
		public string? CodPst { get; set; }
		public string? CodPstEx { get; set; }
		public string? FreguesiaImovel { get; set; }
		public string? ConcelhoImovel { get; set; }
		public string? AnoConstrucao { get; set; }
        public DateTime DataUltimaInspecaoGas { get; set; }
        public bool Elevador { get; set; } = false;
		public string? Notas { get; set; }
		public string? Foto { get; set; }
		public int Conservacao { get; set; }
        public string? EstadoConservacao { get; set; }

        public int TotalUnits { get; set; }
        public int OwnedUnits { get; set; }
        public int AlienatedUnits { get; set; }
        public int RentedUnits { get; set; }

        public bool IsHistorical => AlienatedUnits > 0 && OwnedUnits == 0;
        public bool IsEmpty => TotalUnits == 0;
        public bool HasRentedUnits => RentedUnits > 0;
        public bool CanEdit => !IsHistorical;
        public bool CanAddUnit => !IsHistorical;
        public bool CanDelete => TotalUnits == 0;
    }
}
