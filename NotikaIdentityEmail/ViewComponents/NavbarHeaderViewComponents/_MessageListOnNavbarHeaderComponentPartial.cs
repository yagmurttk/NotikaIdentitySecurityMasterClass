using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.MessageViewModel;

namespace NotikaIdentityEmail.ViewComponents.NavbarHeaderViewComponents
{
    public class _MessageListOnNavbarHeaderComponentPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;
        public _MessageListOnNavbarHeaderComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userValue = await _userManager.FindByNameAsync(User.Identity.Name); // Kullanıcı adını alarak kullanıcıyı bul
            var userEmail = userValue.Email;
            var values = from message in _context.Messages // Mesajlar tablosundan
                         join user in _context.Users // Kullanıcılar tablosundan
                         on message.SenderEmail equals user.Email // E-posta adreslerine göre birleştir
                         where message.ReceiverEmail == userEmail // Alıcı e-posta adresi, oturum açan kullanıcının e-posta adresine eşit olanları filtrele
                         select new MessageListWithUsersInfoViewModel // ViewModel oluştur
                         {
                             FullName = user.Name + " " + user.Surname, 
                             ProfileImageUrl = user.ImageUrl, 
                             SendDate = message.SendDate,
                             MessageDetail = message.MessageDetail
                         };
            return View(values.ToList());
        }
    }
}