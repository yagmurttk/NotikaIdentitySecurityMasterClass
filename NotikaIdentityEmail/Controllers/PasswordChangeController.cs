using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.ForgetPasswordModels;

namespace NotikaIdentityEmail.Controllers
{
    public class PasswordChangeController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public PasswordChangeController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel forgetPasswordViewModel) // Email ile şifre sıfırlama
        {
            var user = await _userManager.FindByEmailAsync(forgetPasswordViewModel.Email); // email ile kullanıcıyı bulma
            string passwordResetToken = await _userManager.GeneratePasswordResetTokenAsync(user); // şifre sıfırlama tokenı oluşturma

            var passwordResetTokenLink = Url.Action("ResetPassword", "PasswordChange", new // şifre sıfırlama linki oluşturma
            {
                userId = user.Id, // kullanıcı id'si
                token = passwordResetToken // tokenı linke ekleme
            }, HttpContext.Request.Scheme); // linkin tam url'sini oluşturma

            MimeMessage mimeMessage = new MimeMessage(); // email oluşturma

            MailboxAddress mailboxAddressFrom = new MailboxAddress("Notika Admin", "yagmurrkeserr1@gmail.com"); // gönderici email
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress("User", forgetPasswordViewModel.Email); // kullanıcının emaili
            mimeMessage.To.Add(mailboxAddressTo);

            var bodyBuilder = new BodyBuilder(); // email içeriği oluşturma
            bodyBuilder.TextBody = passwordResetTokenLink; // email içeriğine şifre sıfırlama linkini ekleme
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            mimeMessage.Subject = "Şifre Değişiklik Talebi"; // email konusu
            SmtpClient client = new SmtpClient();
            client.Connect("smtp.gmail.com", 587, false);
            client.Authenticate("yagmurrkeserr1@gmail.com", "rajy vcnj cvmx gnvz");
            client.Send(mimeMessage);
            client.Disconnect(true);

            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string userId, string token) // şifre sıfırlama sayfası
        {
            TempData["userId"] = userId; // kullanıcı id'sini geçici olarak saklama
            TempData["token"] = token; // tokenı geçici olarak saklama
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            var userid = TempData["userId"]; // geçici olarak saklanan kullanıcı id'sini alma
            var token = TempData["token"]; // geçici olarak saklanan tokenı alma

            if (userid == null || token == null) // kullanıcı id'si veya token null ise hata mesajı gösterme
            {
                ViewBag.v = "Hata Oluştu"; 
            }
            var user = await _userManager.FindByIdAsync(userid.ToString()); // kullanıcıyı id'si ile bulma
            var result = await _userManager.ResetPasswordAsync(user, token.ToString(), resetPasswordViewModel.Password); // şifre sıfırlama işlemi
            if (result.Succeeded) // şifre sıfırlama başarılı ise giriş sayfasına yönlendirme
            {
                return RedirectToAction("UserLogin", "Login"); 
            }
            return View();

        }
    }
}