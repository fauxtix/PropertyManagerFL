using System.Globalization;
using System.Resources;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.ViewModels.Notifications;
using PropertyManagerFL.UI;
using PropertyManagerFL.UI.Services;

namespace PropertyManagerFL.Tests;

public class NotificationTextFormatterTests
{
    private static readonly Dictionary<string, string> EnglishResources = new()
    {
        ["NotificationLeaseEndedWithDebtTitle"] = "Lease terminated with outstanding rent",
        ["NotificationLeaseEndedWithDebtBody"] = "Lease {0} was terminated on {1}, but outstanding rent totalling {2} € remains.",
        ["NotificationLeaseEndedWithDebtSuggested"] = "Settle the debt before considering the tenant definitively archived.",
        ["NotificationRentDueSoonTitle"] = "Rent due soon - {0} ({1})",
        ["NotificationRentDueSoonBody"] = "Payment date: {0}.",
        ["NotificationRentDueSoonSuggested"] = "Confirm the payment date and prepare the rent entry.",
        ["NotificationContractDocumentMissingSuggested"] = "Generate the contract again."
    };

    [Fact]
    public void Title_Body_And_SuggestedAction_TranslateLeaseEndedWithDebt()
    {
        var formatter = new NotificationTextFormatter(new FakeLocalizer(EnglishResources));
        var notification = new NotificationVM
        {
            Kind = "LeaseEndedWithDebt",
            Title = "Contrato terminado com rendas em dívida",
            Body = "O contrato 42 foi terminado em 04/12/2026, mas existem rendas em dívida no valor de 1.234,56 €.",
            SuggestedAction = "Regularizar a dívida antes de considerar o inquilino definitivamente arquivado."
        };

        Assert.Equal("Lease terminated with outstanding rent", formatter.Title(notification));
        Assert.Equal(
            "Lease 42 was terminated on 04/12/2026, but outstanding rent totalling 1.234,56 € remains.",
            formatter.Body(notification));
        Assert.Equal(
            "Settle the debt before considering the tenant definitively archived.",
            formatter.SuggestedAction(notification));
    }

    [Fact]
    public void PlaceholderRules_StillReplaceValuesAfterRegexEscape()
    {
        var formatter = new NotificationTextFormatter(new FakeLocalizer(EnglishResources));
        var notification = new NotificationVM
        {
            Kind = "RentDueSoon",
            Title = "Renda a vencer — João (A1)",
            Body = "Data de pagamento: 05/12/2026.",
            SuggestedAction = "Confirmar a data de pagamento e preparar o movimento de renda."
        };

        Assert.Equal("Rent due soon - João (A1)", formatter.Title(notification));
        Assert.Equal("Payment date: 05/12/2026.", formatter.Body(notification));
        Assert.Equal(
            "Confirm the payment date and prepare the rent entry.",
            formatter.SuggestedAction(notification));
    }

    [Theory]
    [InlineData("Gerar novamente o contrato.")]
    [InlineData("Gerar novamente o contrato ou corrigir a indicação de emissão.")]
    public void ContractDocumentMissing_OldAndNewSuggestions_AreTranslated(string storedSuggestion)
    {
        var formatter = new NotificationTextFormatter(new FakeLocalizer(EnglishResources));
        var notification = new NotificationVM
        {
            Kind = "ContractDocumentMissing",
            SuggestedAction = storedSuggestion
        };

        Assert.Equal("Generate the contract again.", formatter.SuggestedAction(notification));
    }

    [Theory]
    [InlineData("en-US", "Lease terminated with outstanding rent")]
    [InlineData("es", "Contrato finalizado con rentas pendientes")]
    [InlineData("fr", "Bail terminé avec des loyers impayés")]
    [InlineData("pt-PT", "Contrato terminado com rendas em dívida")]
    public void LeaseEndedWithDebt_Title_IsPresentInEveryCulture(
        string culture, string expected)
    {
        string value = ReadResource("NotificationLeaseEndedWithDebtTitle", culture);

        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("es")]
    [InlineData("fr")]
    [InlineData("pt-PT")]
    public void LeaseEndedWithDebt_BodyContainsAllPlaceholders(string culture)
    {
        string value = ReadResource("NotificationLeaseEndedWithDebtBody", culture);

        Assert.Contains("{0}", value);
        Assert.Contains("{1}", value);
        Assert.Contains("{2}", value);
        Assert.Contains("€", value);
    }

    private static string ReadResource(string key, string culture)
    {
        var manager = new ResourceManager(
            "PropertyManagerFL.UI.Resources.App",
            typeof(PropertyManagerFL.UI.App).Assembly);
        return manager.GetString(key, new CultureInfo(culture))
            ?? throw new InvalidOperationException($"Resource '{key}' not found for '{culture}'.");
    }

    private sealed class FakeLocalizer(Dictionary<string, string> values) : IStringLocalizer<App>
    {
        public LocalizedString this[string name]
            => new(name, values.TryGetValue(name, out var value) ? value : name);

        public LocalizedString this[string name, params object[] arguments]
        {
            get
            {
                string format = values.TryGetValue(name, out var value) ? value : name;
                return new(name, string.Format(CultureInfo.InvariantCulture, format, arguments));
            }
        }

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }
}
