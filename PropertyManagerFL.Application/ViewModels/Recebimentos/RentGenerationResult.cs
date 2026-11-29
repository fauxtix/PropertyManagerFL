namespace PropertyManagerFL.Application.ViewModels.Recebimentos
{
    public enum RentGenerationStatus
    {
        Generated = 0,
        NoActiveLeases = 1,
        NoEligibleRents = 2,
        Error = 3
    }

    public class RentGenerationResult
    {
        public RentGenerationStatus Status { get; set; }
        public List<RecebimentoVM> Payments { get; set; } = new();
        public string? ErrorDetail { get; set; }
    }
}
