using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.UI.Services;

namespace Web.Blazor.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IStringLocalizer<PropertyManagerFL.UI.App> _localizer;

        public ResetPasswordModel(UserManager<IdentityUser> userManager, IStringLocalizer<PropertyManagerFL.UI.App> localizer)
        {
            _userManager = userManager;
            _localizer = localizer;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public class InputModel
        {
            [Required(ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.FieldRequired))]
            [EmailAddress(ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.FieldInvalidEmail))]
            public string Email { get; set; } = default!;

            [Required(ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.FieldRequired))]
            [StringLength(100, ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.PasswordLength), MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = default!;

            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.PasswordsDoNotMatch))]
            public string ConfirmPassword { get; set; } = default!;

            public string Code { get; set; } = default!;
        }

        public IActionResult OnGet(string? code = null)
        {
            if (code == null)
            {
                return BadRequest(_localizer["IdentityResetCodeMissing"].Value);
            }
            else
            {
                Input = new InputModel
                {
                    Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
                };
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }
    }
}
