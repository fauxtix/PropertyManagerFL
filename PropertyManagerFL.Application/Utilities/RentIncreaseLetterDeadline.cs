namespace PropertyManagerFLApplication.Utilities;

/// <summary>Resultado da verificação da janela legal para envio da carta de atualização de rendas.</summary>
public enum RentIncreaseLetterDeadlineStatus
{
    NoDeadlineConfigured,
    Valid,
    TooEarly,
    Expired
}

/// <summary>
/// Regra genérica: a carta só deve ser enviada entre N dias antes do termo do contrato
/// e a própria data de termo (inclusive). N é PrazoEnvioCartaAumento; N &lt;= 0 desativa o aviso.
/// </summary>
public static class RentIncreaseLetterDeadline
{
    public static RentIncreaseLetterDeadlineStatus Evaluate(DateTime today, DateTime leaseEndDate, int noticeDays)
    {
        if (noticeDays <= 0 || leaseEndDate == default)
            return RentIncreaseLetterDeadlineStatus.NoDeadlineConfigured;

        var endDate = leaseEndDate.Date;
        var windowStart = endDate.AddDays(-noticeDays);
        var currentDate = today.Date;

        if (currentDate < windowStart)
            return RentIncreaseLetterDeadlineStatus.TooEarly;

        if (currentDate > endDate)
            return RentIncreaseLetterDeadlineStatus.Expired;

        return RentIncreaseLetterDeadlineStatus.Valid;
    }
}
