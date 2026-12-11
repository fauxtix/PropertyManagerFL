namespace PropertyManagerFL.Application.ViewModels.Fracoes
{
    /// <summary>
    /// Dados do diálogo de alienação. O tipo é o enum AppDefinitions.TipoAlienacao (1..4).
    /// </summary>
    public class AlienarFracaoRequest
    {
        public int Id { get; set; }
        public DateTime DataAlienacao { get; set; } = DateTime.Today;
        public int TipoAlienacao { get; set; } = 1;
        public decimal? Valor { get; set; }
        public string? Comprador { get; set; }
        public string? Notas { get; set; }
    }

    /// <summary>
    /// Resumo read-only para o alerta antes da alienação.
    /// </summary>
    public class AlienacaoPreflightVM
    {
        public int UnitId { get; set; }
        public string? UnitDescricao { get; set; }
        public int PropertyId { get; set; }
        public string? PropertyDescricao { get; set; }
        public int? ActiveLeaseId { get; set; }
        public int? ActiveLeaseTenantId { get; set; }
        public decimal OutstandingDebt { get; set; }
        public int PendingTempCount { get; set; }
        public int ContractsCount { get; set; }
        public int ReceiptsCount { get; set; }
        public int DocumentsCount { get; set; }
        public int ImagesCount { get; set; }
        public int InsuranceCount { get; set; }
        public int CondoCount { get; set; }
        public int MessagesCount { get; set; }
        public int NotificationsCount { get; set; }
        public int LettersCount { get; set; }
        public int TotalUnits { get; set; }
        public int OwnedUnits { get; set; }
        public int AlienatedUnits { get; set; }
        public bool IsLastOwnedFraction { get; set; }

        public bool HasActiveLease => ActiveLeaseId.HasValue;
        public bool HasDebt => OutstandingDebt > 0;
        public bool HasPendingRents => PendingTempCount > 0;
        public bool CanAlienate => !HasActiveLease && !HasDebt && !HasPendingRents;
    }

    public class AlienacaoResult
    {
        public bool Success { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int AlienacaoId { get; set; }
    }
}
