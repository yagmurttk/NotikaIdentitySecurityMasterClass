using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.IdentityModels;
using NotikaIdentityEmail.Models.JwtModels;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NotikaIdentityEmail.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly JwtSettingsModel _jwtSettingsModel;

        public LoginController(SignInManager<AppUser> signInManager, EmailContext context, UserManager<AppUser> userManager, IOptions<JwtSettingsModel> jwtSettingsModel)
        {
            _signInManager = signInManager;
            _context = context;
            _userManager = userManager;
            _jwtSettingsModel = jwtSettingsModel.Value;
        }

        [HttpGet]
        public IActionResult UserLogin()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UserLogin(UserLoginViewModel model) // Klasik kullanıcı giriş işlemi
        {
            var value = _context.Users.FirstOrDefault(x => x.UserName == model.Username); // kullanıcı adı ile kullanıcıyı veritabanından bulur

            SimpleUserViewModel simpleUserViewModel = new SimpleUserViewModel
            {
                Name = value.Name,
                Surname = value.Surname,
                City = value.City,
                Username = value.UserName,
                Id = value.Id,
                Email = value.Email
            };


            if (value == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı.");
                return View(model);
            }

            if (!value.EmailConfirmed)
            {
                ModelState.AddModelError(string.Empty, "E-Mail Adresiniz henüz onaylanmamış.");
                return View(model);
            }

            if (!value.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı Pasif Durumda, Giriş Yapılamaz..");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, true, true); // kullanıcı adı ve şifre ile giriş yapmayı dener
            if (result.Succeeded)
            {
                var token = GenerateJwtToken(simpleUserViewModel);
                Response.Cookies.Append("jwtToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(_jwtSettingsModel.ExpireMinutes)
                });

                return RedirectToAction("EditProfile", "Profile");
            }
            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre yanlış");
            return View(model);
        }
        public string GenerateJwtToken(SimpleUserViewModel simpleUserViewModel)
        {
            var claims = new[]
            {
               new Claim("name", simpleUserViewModel.Name),
               new Claim("surname", simpleUserViewModel.Surname),
               new Claim("city", simpleUserViewModel.City),
               new Claim("username", simpleUserViewModel.Username),
               new Claim(ClaimTypes.NameIdentifier, simpleUserViewModel.Id),
               new Claim(ClaimTypes.Email, simpleUserViewModel.Email),
               new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()), //Tokenı ürettiğimizde her token için rastgele benzersiz bir id oluşturur.
           };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettingsModel.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); //Token imzalamak için kullanılacak şifreleme algoritması.

            var token = new JwtSecurityToken( //Token oluşturma
            issuer: _jwtSettingsModel.Issuer,
                audience: _jwtSettingsModel.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettingsModel.ExpireMinutes), //Token'ın geçerlilik süresi
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpGet]
        public IActionResult LoginWithGoogle()
        {
            return View();
        }

        //Sosyal medya(Google) ile giriş işlemleri

       [HttpPost]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null) // dış sağlayıcı ile giriş işlemini başlatır
        {
            var redirectUrl = Url.Action("ExternalLoginCallBack", "Login", new { returnUrl }); // dış sağlayıcıdan döndürülecek URL'i oluşturur
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl); // dış sağlayıcı için kimlik doğrulama özelliklerini yapılandırır
            return Challenge(properties, provider); // dış sağlayıcıya yönlendirir
        }

        // Google'dan dönen kullanıcı verileriyle işlem

        [HttpPost]
        public async Task<IActionResult> ExternalLoginCallBack(string? returnUrl = null, string? remoteError = null) // dış sağlayıcıdan döndürülen bilgileri işler
        {
            returnUrl ??= Url.Content("~/"); // varsayılan geri dönüş URL'si ana sayfa olarak ayarlanır
            if (remoteError != null) // dış sağlayıcıdan bir hata döndüyse
            {
                ModelState.AddModelError(string.Empty, $"External Provider Error: {remoteError}"); // hata mesajı eklenir
                return RedirectToAction("UserLogin");
            }

            var info = await _signInManager.GetExternalLoginInfoAsync(); // dış sağlayıcıdan giriş bilgilerini alır
            if (info == null)
            {
                return RedirectToAction("UserLogin");
            }

            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false); // dış sağlayıcı bilgileri ile giriş yapmayı dener
            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }

            // Kullanıcı veritabanında yoksa yeni kullanıcı oluşturma

            var email = info.Principal.FindFirstValue(ClaimTypes.Email); // dış sağlayıcıdan e-posta adresini alır
            var user = new AppUser
            {
                UserName = email,
                Email = email,
                Name = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "Google", // dış sağlayıcıdan isim bilgisi alınamazsa "Google" olarak ayarlanır
                Surname = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "User" // dış sağlayıcıdan soyisim bilgisi alınamazsa "User" olarak ayarlanır
            };

            var identityResult = await _userManager.CreateAsync(user); // yeni kullanıcı oluşturur
            if (identityResult.Succeeded)
            {
                await _userManager.AddLoginAsync(user, info); // dış sağlayıcı bilgilerini kullanıcıya ekler
                await _signInManager.SignInAsync(user, isPersistent: false); // kullanıcıyı oturum açmış olarak işaretler
                return RedirectToAction("Inbox", "Message");
            }

            return RedirectToAction("UserLogin");
        }
        //[HttpPost]
        //public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        //{
        //    var redirectUrl = Url.Action("ExternalLoginCallBack", "Login", new { ReturnUrl = returnUrl });
        //    var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        //    return Challenge(properties, provider);
        //}

        //[HttpPost]
        //public async Task<IActionResult> ExternalLoginCallBack(string? returnUrl = null, string? remoteError = null)
        //{
        //    returnUrl ??= Url.Content("~/");
        //    if (remoteError != null)
        //    {
        //        ModelState.AddModelError("", $"External Provider Error: {remoteError}");
        //        return RedirectToAction("Login");
        //    }

        //    var info = await _signInManager.GetExternalLoginInfoAsync();
        //    if (info == null)
        //    {
        //        return RedirectToAction("UserLogin");
        //    }

        //    var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false);
        //    if (result.Succeeded)
        //    {
        //        return RedirectToAction("Inbox", "Message");
        //    }

        //    var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        //    var user = new AppUser
        //    {
        //        UserName = email,
        //        Email = email,
        //        Name = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "Google",
        //        Surname = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "User"
        //    };

        //    var identityResult = await _userManager.CreateAsync(user);
        //    if (identityResult.Succeeded)
        //    {
        //        await _userManager.AddLoginAsync(user, info);
        //        await _signInManager.SignInAsync(user, isPersistent: false);
        //        return RedirectToAction("Inbox", "Message");
        //    }

        //    return RedirectToAction("UserLogin");
    }
}