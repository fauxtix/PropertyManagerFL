using PropertyManagerFL.Application.Validator;
using PropertyManagerFL.Application.ViewModels.Proprietarios;

namespace PropertyManagerFL.Tests;

/// <summary>
/// Regras do Proprietário (senhorio único). As mensagens são chaves de recursos dos
/// quatro <c>UI/Resources/App*.resx</c> (traduzidas na UI) e os campos validados são
/// os usados no bloco remetente das cartas e como primeiro outorgante do contrato.
/// </summary>
public class ProprietarioValidatorTests
{
    private static ProprietarioVM ValidOwner() => new()
    {
        Id = 1,
        Nome = "Maria Silva",
        Morada = "Rua das Flores, 12",
        CodPostal = "1000-001",
        Naturalidade = "Lisboa",
        ID_EstadoCivil = 1,
        DataNascimento = new DateTime(1970, 5, 10),
        Contacto = "912345678",
        Identificacao = "12345678",
        ValidadeCC = new DateTime(2030, 1, 1),
        NIF = "123456789",
        eMail = "maria@example.com",
        IBAN = "PT50000201231234567890154",
        Notas = ""
    };

    [Fact]
    public void Valid_owner_passes()
    {
        var result = new ProprietarioValidator().Validate(ValidOwner());

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }

    [Fact]
    public void New_owner_defaults_report_clear_required_messages()
    {
        var owner = ValidOwner();
        owner.DataNascimento = default;

        var result = new ProprietarioValidator().Validate(owner);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioDataNascimentoObrigatoria");
        Assert.DoesNotContain(result.Errors, e => e.ErrorMessage == "ValProprietarioDataNascimentoFutura");
    }

    [Fact]
    public void Sender_block_fields_are_required()
    {
        var owner = ValidOwner();
        owner.Nome = "";
        owner.Morada = "";
        owner.CodPostal = "";

        var result = new ProprietarioValidator().Validate(owner);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioNomeObrigatorio");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioMoradaObrigatoria");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioCodPostalObrigatorio");
    }

    [Theory]
    [InlineData("2870 - 348 Montijo")]
    [InlineData("2870-348 Montijo")]
    [InlineData("1000-001")]
    [InlineData("Montijo")]
    public void Postal_code_accepts_free_text_with_locality(string postalCode)
    {
        var owner = ValidOwner();
        owner.CodPostal = postalCode;

        var result = new ProprietarioValidator().Validate(owner);

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_postal_code_is_rejected(string postalCode)
    {
        var owner = ValidOwner();
        owner.CodPostal = postalCode;

        var result = new ProprietarioValidator().Validate(owner);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioCodPostalObrigatorio");
    }

    [Fact]
    public void Contract_fields_are_required()
    {
        var owner = ValidOwner();
        owner.Naturalidade = "";
        owner.Identificacao = "";
        owner.ValidadeCC = default;
        owner.ID_EstadoCivil = 0;
        owner.NIF = "";

        var result = new ProprietarioValidator().Validate(owner);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioNaturalidadeObrigatoria");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioIdentificacaoObrigatoria");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioValidadeCCObrigatoria");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioEstadoCivilObrigatorio");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioNifObrigatorio");
    }

    [Fact]
    public void Past_document_expiry_date_is_still_valid()
    {
        var owner = ValidOwner();
        owner.ValidadeCC = new DateTime(1999, 12, 31);

        var result = new ProprietarioValidator().Validate(owner);

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }

    [Fact]
    public void Future_birth_date_is_rejected()
    {
        var owner = ValidOwner();
        owner.DataNascimento = DateTime.Today.AddDays(1);

        var result = new ProprietarioValidator().Validate(owner);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioDataNascimentoFutura");
    }

    [Fact]
    public void Invalid_nif_is_rejected()
    {
        var owner = ValidOwner();
        owner.NIF = "123456788";

        var result = new ProprietarioValidator().Validate(owner);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioNifInvalido");
    }

    [Fact]
    public void Iban_is_optional_but_validated_when_filled()
    {
        var validator = new ProprietarioValidator();

        var withoutIban = ValidOwner();
        withoutIban.IBAN = "";
        Assert.True(validator.Validate(withoutIban).IsValid);

        var withInvalidIban = ValidOwner();
        withInvalidIban.IBAN = "PT50000201231234567890153";
        var invalid = validator.Validate(withInvalidIban);
        Assert.Contains(invalid.Errors, e => e.ErrorMessage == "ValProprietarioIbanInvalido");

        var withFormattedIban = ValidOwner();
        withFormattedIban.IBAN = "pt50 0002 0123 1234 5678 9015 4";
        Assert.True(validator.Validate(withFormattedIban).IsValid);
    }

    [Fact]
    public void Column_length_limits_and_email_format_are_enforced()
    {
        var owner = ValidOwner();
        owner.Nome = "Ana";
        owner.Morada = new string('x', 61);
        owner.Naturalidade = new string('x', 51);
        owner.Identificacao = new string('x', 76);
        owner.Contacto = new string('1', 21);
        owner.eMail = new string('a', 120) + "@example.com";

        var result = new ProprietarioValidator().Validate(owner);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioNomeTamanho");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioMoradaMax");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioNaturalidadeMax");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioIdentificacaoMax");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioContactoMax");
        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioEmailMax");
    }

    [Fact]
    public void Invalid_email_format_is_rejected()
    {
        var owner = ValidOwner();
        owner.eMail = "nao-e-um-email";

        var result = new ProprietarioValidator().Validate(owner);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "ValProprietarioEmailInvalido");
    }

    [Fact]
    public void Messages_are_resource_keys_not_hardcoded_text()
    {
        var result = new ProprietarioValidator().Validate(new ProprietarioVM());

        Assert.NotEmpty(result.Errors);
        Assert.All(result.Errors, error => Assert.StartsWith("ValProprietario", error.ErrorMessage));
    }
}
