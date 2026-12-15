using PropertyManagerFL.Application.Validator;
using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Tests;

/// <summary>
/// Regras do módulo de Litígios. As mensagens dos validators são chaves de recursos
/// (<c>UI/Resources/App*.resx</c>); os testes garantem as regras e que não voltam a
/// aparecer textos fixos em português dentro dos validators.
/// </summary>
public class DisputaValidatorTests
{
    private static DisputaVM ValidDispute() => new()
    {
        Id = 1,
        Id_Fracao = 2,
        Id_Arrendamento = 4,
        Motivo = "Rendas em atraso",
        DataInicio = new DateTime(2026, 12, 1),
        Estado = 1,
        DataInicioArrendamento = new DateTime(2020, 3, 1)
    };

    [Fact]
    public void Valid_dispute_passes()
    {
        var result = new DisputaValidator().Validate(ValidDispute());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Lease_is_optional()
    {
        var dispute = ValidDispute();
        dispute.Id_Arrendamento = null;
        dispute.DataInicioArrendamento = null;

        Assert.True(new DisputaValidator().Validate(dispute).IsValid);
    }

    [Fact]
    public void Category_is_required_for_a_new_dossier()
    {
        var dispute = ValidDispute();
        dispute.Id = 0;
        dispute.Id_Categoria = null;

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioCategoriaObrigatoria");
    }

    [Fact]
    public void Only_open_states_are_valid_for_editing()
    {
        var dispute = ValidDispute();
        dispute.Estado = 5;

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioEstadoInvalido");
    }

    [Fact]
    public void Reason_is_required_and_limited()
    {
        var dispute = ValidDispute();
        dispute.Motivo = "   ";

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioMotivoObrigatorio");

        dispute.Motivo = new string('x', 201);

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioMotivoMaximo");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Sem observações")]
    public void Notes_are_optional(string? notes)
    {
        var dispute = ValidDispute();
        dispute.Notas = notes;

        Assert.True(new DisputaValidator().Validate(dispute).IsValid);
    }

    [Fact]
    public void Notes_respect_the_column_limit()
    {
        var dispute = ValidDispute();
        dispute.Notas = new string('x', 2001);

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioNotasMaximo");
    }

    [Fact]
    public void Start_date_cannot_be_in_the_future()
    {
        var dispute = ValidDispute();
        dispute.DataInicio = DateTime.Today.AddDays(1);

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioDataFutura");
    }

    [Fact]
    public void Start_date_cannot_be_before_the_lease_start()
    {
        var dispute = ValidDispute();
        dispute.DataInicio = new DateTime(2019, 12, 31);

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioDataAntesArrendamento");
    }

    [Fact]
    public void Start_date_cannot_be_after_the_earliest_step()
    {
        var dispute = ValidDispute();
        dispute.DataInicio = new DateTime(2026, 12, 3);
        dispute.DataPrimeiroPasso = new DateTime(2026, 12, 2);

        Assert.Contains(
            new DisputaValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValLitigioDepoisPrimeiroPasso");
    }

    [Fact]
    public void Step_before_the_dispute_start_fails()
    {
        var passo = new DisputaPassoVM
        {
            Id_Disputa = 1,
            Data = new DateTime(2026, 11, 30),
            Descricao = "Carta enviada ao inquilino",
            DataInicioDisputa = new DateTime(2026, 12, 1)
        };

        Assert.Contains(
            new DisputaPassoValidator().Validate(passo).Errors,
            e => e.ErrorMessage == "ValPassoDataAntesInicio");
    }

    [Fact]
    public void Step_on_the_dispute_start_day_passes()
    {
        var passo = new DisputaPassoVM
        {
            Id_Disputa = 1,
            Data = new DateTime(2026, 12, 1),
            Descricao = "Carta enviada ao inquilino",
            DataInicioDisputa = new DateTime(2026, 12, 1)
        };

        Assert.True(new DisputaPassoValidator().Validate(passo).IsValid);
    }

    [Fact]
    public void Step_description_is_required_and_limited()
    {
        var passo = new DisputaPassoVM
        {
            Id_Disputa = 1,
            Data = DateTime.Today,
            Descricao = " ",
            DataInicioDisputa = DateTime.Today
        };

        Assert.Contains(
            new DisputaPassoValidator().Validate(passo).Errors,
            e => e.ErrorMessage == "ValPassoDescricaoObrigatoria");

        passo.Descricao = new string('x', 1001);

        Assert.Contains(
            new DisputaPassoValidator().Validate(passo).Errors,
            e => e.ErrorMessage == "ValPassoDescricaoMaximo");
    }

    [Fact]
    public void Resolution_date_cannot_be_before_the_start()
    {
        var dispute = ValidDispute();
        dispute.DataResolucao = new DateTime(2026, 11, 30);

        Assert.Contains(
            new DisputaResolucaoValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValResolucaoAntesInicio");
    }

    [Fact]
    public void Resolution_date_cannot_be_before_the_last_step()
    {
        var dispute = ValidDispute();
        dispute.DataResolucao = new DateTime(2026, 12, 5);
        dispute.DataUltimoPasso = new DateTime(2026, 12, 10);

        Assert.Contains(
            new DisputaResolucaoValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValResolucaoAntesUltimoPasso");
    }

    [Fact]
    public void Resolution_date_cannot_be_in_the_future()
    {
        var dispute = ValidDispute();
        dispute.DataResolucao = DateTime.Today.AddDays(1);

        Assert.Contains(
            new DisputaResolucaoValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValResolucaoDataFutura");
    }

    [Fact]
    public void Resolution_date_is_required()
    {
        var dispute = ValidDispute();
        dispute.DataResolucao = null;

        Assert.Contains(
            new DisputaResolucaoValidator().Validate(dispute).Errors,
            e => e.ErrorMessage == "ValResolucaoDataObrigatoria");
    }
}
