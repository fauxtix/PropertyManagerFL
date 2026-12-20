using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Users;

namespace PropertyManagerFL.Application.Validator
{
	public class UtilizadorValidator : AbstractValidator<UserWithConfirmPwd>
	{
		public UtilizadorValidator()
		{
			//CascadeMode = CascadeMode.StopOnFirstFailure;
			RuleFor(p => p.RoleId)
				.NotNull()
				.GreaterThanOrEqualTo(0).WithMessage("ValUtilizadorRoleObrigatoria");

			RuleFor(p => p.User_Name)
				.NotNull()
				.NotEmpty().WithMessage("ValUtilizadorUsernameObrigatorio")
				.Length(5, 50).WithMessage("ValUtilizadorUsernameTamanho")
				.Must(BeAValidString).WithMessage("ValUtilizadorUsernameCaracteresInvalidos");

			RuleFor(p => p.First_Name)
				.NotNull()
				.NotEmpty().WithMessage("ValUtilizadorPrimeiroNomeObrigatorio")
				.Length(8, 50).WithMessage("ValUtilizadorPrimeiroNomeTamanho")
				.Must(BeAValidString).WithMessage("ValUtilizadorPrimeiroNomeCaracteresInvalidos");

			RuleFor(p => p.Pwd)
				.NotNull()
				.NotEmpty().WithMessage("ValUtilizadorPasswordObrigatoria")
				.Length(8, 50).WithMessage("ValUtilizadorPasswordTamanho")
				.Must(BeAValidString).WithMessage("ValUtilizadorPasswordCaracteresInvalidos");

			RuleFor(p => p.ConfirmPwd)
				.NotNull()
				.NotEmpty().WithMessage("ValUtilizadorConfirmacaoPasswordObrigatoria")
				.Length(8, 50).WithMessage("ValUtilizadorConfirmacaoPasswordTamanho")
				.Must(BeAValidString).WithMessage("ValUtilizadorConfirmacaoPasswordCaracteresInvalidos");

			RuleFor(p => p).Custom((p, contexto) =>
			{
				if (p.Pwd != p.ConfirmPwd)
				{
					contexto.AddFailure(nameof(p.Pwd), "ValUtilizadorPasswordsDiferentes");
				}
			});

		}

		#region Custom Validators
		protected bool BeAValidString(string name)
		{
			name = name.Replace("'", " ").Replace("-", "").Replace(" ", "");
			return name.All(char.IsLetterOrDigit);
		}

		#endregion
	}
}
