using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace NotikaIdentityEmail.Controllers
{
    public class CommentController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        public CommentController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult UserComments()
        {
            var values = _context.Comments.Include(x => x.AppUser).ToList(); // AppUser ile ilişki kurarak yorumları alıyoruz
            return View(values);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult UserCommentList()
        {
            var values = _context.Comments.Include(x => x.AppUser).ToList();
            return View(values);
        }

        [HttpGet]
        public PartialViewResult CreateComment()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(Comment comment)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            comment.AppUserId = user.Id;
            comment.CommentDate = DateTime.Now;

            //toxic bert
            using (var client = new HttpClient())
            {
                var apiKey = Environment.GetEnvironmentVariable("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"); // "TOXIC_BERT_KEY"
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey); // API anahtarını başlığa ekle

                try
                {
                    var translateRequestBody = new
                    {
                        inputs = comment.CommentDetail
                    };

                    var translateJson = JsonSerializer.Serialize(translateRequestBody); // JSON serileştirme
                    var translateContent = new StringContent(translateJson, Encoding.UTF8, "application/json"); // İçerik oluşturma
                    var translateResponse = await client.PostAsync("https://api-inference.huggingface.co/models/Helsinki-NLP/opus-mt-tr-en", translateContent); // API'ye POST isteği gönderme
                    var translateResponseString = await translateResponse.Content.ReadAsStringAsync(); // Yanıtı okuma
                    string englishText = comment.CommentDetail; // Varsayılan olarak orijinal metin
                    if (translateResponseString.TrimStart().StartsWith("[")) // Yanıtın geçerli olup olmadığını kontrol et
                    {
                        var translateDoc = JsonDocument.Parse(translateResponseString); // JSON ayrıştırma
                        englishText = translateDoc.RootElement[0].GetProperty("translation_text").GetString(); // Çevirilmiş metni alma
                    }

                    var toxicRequestBody = new
                    {
                        inputs = englishText
                    };

                    var toxicJson = JsonSerializer.Serialize(toxicRequestBody); // JSON serileştirme
                    var toxicContent = new StringContent(toxicJson, Encoding.UTF8, "application/json"); // İçerik oluşturma
                    var toxicResponse = await client.PostAsync("https://api-inference.huggingface.co/models/Helsinki-NLP/opus-mt-tr-en", toxicContent); // API'ye POST isteği gönderme
                    var toxicResponseString = await toxicResponse.Content.ReadAsStringAsync(); // Yanıtı okuma

                    if (toxicResponseString.TrimStart().StartsWith("[")) // Yanıtın geçerli olup olmadığını kontrol et
                    {
                        var toxicDoc = JsonDocument.Parse(toxicResponseString);
                        foreach (var item in toxicDoc.RootElement[0].EnumerateArray())
                        {
                            string label = item.GetProperty("label").GetString(); // etiketi al
                            double score = item.GetProperty("score").GetDouble(); // skoru al
                            if (score > 0.5)
                            {
                                comment.CommentStatus = "Toxic Yorum"; // toxic yorum olarak işaretle
                                break;
                            }
                        }
                    }
                    if (string.IsNullOrEmpty(comment.CommentStatus)) // Eğer yorum durumu hala boşsa
                    {
                        comment.CommentStatus = "Onay Bekliyor"; // normal yorum olarak işaretle
                    }
                }
                catch (Exception ex) // Hata yakalama
                {
                    comment.CommentStatus = "Onay Bekliyor"; // Hata durumunda yorumu normal olarak işaretle
                }

                _context.Comments.Add(comment);
                _context.SaveChanges();
                return RedirectToAction("UserCommentList");
            }
        }
        public IActionResult DeleteComment(int id)
        {
            var value = _context.Comments.Find(id);
            _context.Comments.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("UserCommentList");
        }

        public IActionResult CommentStatusChangeToToxic(int id)
        {
            var value = _context.Comments.Find(id);
            value.CommentStatus = "Toxic Yorum";
            _context.SaveChanges();
            return RedirectToAction("UserCommentList");
        }

        public IActionResult CommentStatusChangeToPassive(int id)
        {
            var value = _context.Comments.Find(id);
            value.CommentStatus = "Yorum Kaldırıldı";
            _context.SaveChanges();
            return RedirectToAction("UserCommentList");
        }

        public IActionResult CommentStatusChangeToActive(int id)
        {
            var value = _context.Comments.Find(id);
            value.CommentStatus = "Yorum Onaylandı";
            _context.SaveChanges();
            return RedirectToAction("UserCommentList");
        }
    }
}


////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 Token