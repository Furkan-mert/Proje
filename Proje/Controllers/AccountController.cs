using BusinessLayer.Abstract; // Assuming you have IUserService in this namespace
using DataAccessLayer.Concrete.EntityFramework; // Assuming you have a UserRepository in this namespace 
using EntityLayer.Concrete; // Assuming you have a User class in this namespace
using Microsoft.AspNetCore.Mvc;
using Proje.Models; // Assuming you have a RegisterViewModel in this namespace
using System.Linq;
using System.Security.Cryptography; //Hashleme için
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;


namespace Proje.Controllers
{
    
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }
            try
            {
                var user = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    DateOfBirth = model.BirthDate,
                    PasswordHash = model.Password // Ensure you hash the password in a real application
                };

                
                _userService.  AddUser(user);

                return Json(new { success = true, redirectUrl = Url.Action("Login", "Account") });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetUserByEmail(model.Email);
                if (user != null)
                {
                    // Parola Hashleme ve karşılaştırma
                    using (SHA256 sha256Hash = SHA256.Create())
                    {
                        byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                        StringBuilder builder = new StringBuilder();
                        for (int i = 0; i < bytes.Length; i++)
                        {
                            builder.Append(bytes[i].ToString("x2"));
                        }
                        var hashedInputPassword = builder.ToString();
                        if (user.PasswordHash == hashedInputPassword)
                        {
                            // Parolalar eşleşiyor, oturum açma işlemleri burada yapılabilir


                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Name, user.Email),
                                new Claim("FullName", user.FirstName + " " + user.LastName),
                                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                                new Claim(ClaimTypes.Role, "User") // Rol ekleyebilirsiniz
                            };
                            var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
                            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(claimsIdentity);


                            var authProperties = new AuthenticationProperties
                            {
                                IsPersistent = model.RememberMe // Beni hatırla seçeneği
                            };

                            await HttpContext.SignInAsync("MyCookieAuth", claimsPrincipal);

                            return RedirectToAction("Index", "Home");
                        }
                    }
                    
                    
                }
                ModelState.AddModelError(string.Empty, "Geçersiz e-posta veya parola.");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login", "Account");

        }
        
    }
}
