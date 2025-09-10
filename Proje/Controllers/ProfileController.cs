using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proje.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Proje.Controllers
{
    [Authorize] // Ensure the user is authenticated
    public class ProfileController : Controller
    {
        public readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(userIdValue);

            var userEntity = _userService.GetById(userId);

            if (userEntity == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ProfileViewModel
            {
                FirstName = userEntity.FirstName,
                LastName = userEntity.LastName,
                Email = userEntity.Email,
                DateOfBirth = userEntity.DateOfBirth
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (string.IsNullOrEmpty(model.NewPassword) && string.IsNullOrEmpty(model.ConfirmNewPassword))
            {
                ModelState.Remove("NewPassword");
                ModelState.Remove("ConfirmNewPassword");
                ModelState.Remove("CurrentPassword");
            }

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userToUpdate = _userService.GetById(int.Parse(userId!));

                if (userToUpdate != null)
                {
                    // Email Kontrolü
                    if (userToUpdate.Email != model.Email)
                    {
                        var existingUser = _userService.GetUserByEmail(model.Email);
                        if (existingUser != null)
                        {
                            ModelState.AddModelError("Email", "Bu e-posta adresi zaten kayıtlı.");
                            return View(model);
                        }
                    }

                    if (!string.IsNullOrEmpty(model.NewPassword))
                    {

                        if (string.IsNullOrEmpty(model.CurrentPassword))
                        {
                            ModelState.AddModelError("CurrentPassword", "Mevcut parola gereklidir.");
                            return View(model);
                        }


                        var validationResult = _userService.ValidateUser(userToUpdate.Email, model.CurrentPassword);
                        if (validationResult == null)
                        {
                            ModelState.AddModelError("CurrentPassword", "Mevcut parola yanlış.");
                            return View(model);
                        }

                        userToUpdate.PasswordHash = model.NewPassword;                        
                    }

                    _userService.UpdateUser(userToUpdate);

                    ViewBag.SuccessMessage = "Profiliniz başarıyla güncellendi.";
                    await UpdateAuthenticationCookie(userToUpdate);

                }
                    
            }
                // ModelState.IsValid ise, güncelleme işlemi yapılmaz ve mevcut model ile sayfa tekrar gösterilir.
                return View(model);
        }

        
        

        private async Task UpdateAuthenticationCookie(User User)
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            var claims = new List<Claim>    
            {
                new Claim(ClaimTypes.Name, User.Email),
                new Claim("FullName", User.FirstName + " " + User.LastName),
                new Claim(ClaimTypes.NameIdentifier, User.Id.ToString()),
                new Claim(ClaimTypes.Role, "User") // Rol ekleyebilirsiniz
            };
            var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            await HttpContext.SignInAsync("MyCookieAuth", claimsPrincipal, new AuthenticationProperties { IsPersistent = true });

        }


    }
}
