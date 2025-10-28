using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.IdentityModels;

namespace NotikaIdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(RegisterUserViewModel model)
        {
            Random rnd = new Random();
            int code = rnd.Next(100000, 1000000);
            AppUser appUser = new AppUser()
            {
                Name = model.Name,
                Surname = model.Surname,
                UserName = model.Username,
                Email = model.Email,
                ActivationCode = code
            };

            var result = await _userManager.CreateAsync(appUser, model.Password);
            if (result.Succeeded)
            {
                //Buraya mail kodları gelecek (rajy vcnj cvmx gnvz)

                MimeMessage mimeMessage = new MimeMessage();

                MailboxAddress mailboxAddressFrom = new MailboxAddress("Admin", "yagmurrkeserr1@gmail.com"); //mailin kimden gideceğini yazdım
                mimeMessage.From.Add(mailboxAddressFrom); //Ekledim

                MailboxAddress mailboxAddressTo = new MailboxAddress("User", model.Email); //mailin kime gideceğini yazdım
                mimeMessage.To.Add(mailboxAddressTo); //Ekledim

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.TextBody = "Kayıt işleminiz başarıyla gerçekleşmiştir. Hesabınızı aktifleştirmek için kodunuz: " + code;
                mimeMessage.Body = bodyBuilder.ToMessageBody(); //Mesajın içeriği eklendi

                mimeMessage.Subject = "Notika Identity Aktivasyon Kodu"; //Mailin konusu

                SmtpClient client = new SmtpClient();
                client.Connect("smtp.gmail.com", 587, false); //Bağlandım
                client.Authenticate("yagmurrkeserr1@gmail.com", "rajy vcnj cvmx gnvz");
                client.Send(mimeMessage);
                client.Disconnect(true); //Bağlantıyı kapat

                TempData["EmailMove"] = model.Email;

                return RedirectToAction("UserActivation", "Activation");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return View();
        }
    }
}

