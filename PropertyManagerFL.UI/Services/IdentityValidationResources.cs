using System.Globalization;
using System.Resources;

namespace PropertyManagerFL.UI.Services;

/// <summary>
/// Recursos para atributos de DataAnnotations das páginas Identity (os atributos não podem
/// receber IStringLocalizer; esta classe lê as mesmas chaves de <c>Resources/App*.resx</c>).
/// </summary>
public static class IdentityValidationResources
{
    private static readonly ResourceManager Resources =
        new("PropertyManagerFL.UI.Resources.App", typeof(IdentityValidationResources).Assembly);

    private static string Get(string key) =>
        Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    public static string FieldRequired => Get("IdentityFieldRequired");
    public static string FieldInvalidEmail => Get("IdentityFieldInvalidEmail");
    public static string FieldInvalidPhone => Get("IdentityFieldInvalidPhone");
    public static string PasswordLength => Get("IdentityPasswordLength");
    public static string AuthenticatorCodeLength => Get("IdentityAuthenticatorCodeLength");
    public static string PasswordsDoNotMatch => Get("IdentityPasswordsDoNotMatch");

    public static string Email => Get("IdentityEmail");
    public static string Password => Get("Password");
    public static string ConfirmPassword => Get("IdentityConfirmPassword");
    public static string AuthenticatorCode => Get("IdentityAuthenticatorCode");
    public static string RememberMachine => Get("IdentityRememberMachine");
    public static string RecoveryCode => Get("IdentityRecoveryCode");
}
