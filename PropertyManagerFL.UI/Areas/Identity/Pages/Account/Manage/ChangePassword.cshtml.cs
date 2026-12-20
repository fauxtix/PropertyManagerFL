using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.UI.Services;
namespace Web.Blazor.Areas.Identity.Pages.Account.Manage
{
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<ChangePasswordModel> _logger;
        private readonly IStringLocalizer<PropertyManagerFL.UI.App> _localizer;

        public ChangePasswordModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<ChangePasswordModel> logger,
            IStringLocalizer<PropertyManagerFL.UI.App> localizer)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _localizer = localizer;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        [TempData]
        public string StatusMessage { get; set; } = default!;

        public class InputModel
        {
            [Required(ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.FieldRequired))]
            [DataType(DataType.Password)]
            public string OldPassword { get; set; } = default!;

            [Required(ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.FieldRequired))]
            [StringLength(100, ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.PasswordLength), MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string NewPassword { get; set; } = default!;

            [DataType(DataType.Password)]
            [Compare("NewPassword", ErrorMessageResourceType = typeof(IdentityValidationResources), ErrorMessageResourceName = nameof(IdentityValidationResources.PasswordsDoNotMatch))]
            public string ConfirmPassword { get; set; } = default!;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var hasPassword = await _userManager.HasPasswordAsync(user);
            if (!hasPassword)
            {
                return RedirectToPage("./SetPassword");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var changePasswordResult = await _userManager.ChangePasswordAsync(user, Input.OldPassword, Input.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                foreach (var error in changePasswordResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            await _signInManager.RefreshSignInAsync(user);
            _logger.LogInformation("User changed their password successfully.");
                        StatusMessage = _localizer["ManagePasswordChanged"].Value;

            return RedirectToPage();
        }
    }
}
