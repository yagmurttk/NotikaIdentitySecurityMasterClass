# .NET Core 9.0 – Güvenlik Odaklı Kullanıcı Yönetimi ve Mesajlaşma Sistemi

---

## 📘 Proje Hakkında  
Bu proje, .NET Core 9.0 ile tek katmanda geliştirilmiş, güvenlik ve kullanıcı deneyimi odaklı modern bir web uygulamasıdır.  
Kullanıcı kayıt, giriş, rol yönetimi, mesajlaşma ve yorum sistemi gibi temel özellikleri güçlü güvenlik önlemleriyle destekler.

---

## ✨ Öne Çıkan Özellikler  

| Özellik                     | Açıklama                                                                 |
|-----------------------------|---------------------------------------------------------------------------|
| 2 Adımlı Doğrulama          | Kullanıcı kayıt olurken mail doğrulaması zorunlu. Doğrulama yapılmadan giriş yapılamaz. |
| Mesajlaşma Sistemi          | Kullanıcılar kendilerine gelen mesajları görüntüleyip, detayına gidip cevaplayabilir. |
| Rol Yönetimi                | Admin rolü ile kullanıcıya rol atama, rol sayfası erişim kısıtlamaları ve 403 sayfası. |
| JWT Token ile Kimlik Doğrulama | HMAC256 algoritması ile şifrelenmiş tokenlar. Token süresi 5 dk, refresh token ile uzatma. ⏳ |
| Hata Sayfaları              | 401, 403, 404 hata sayfalarıyla güvenli ve kullanıcı dostu hata yönetimi. ⚠️ |
| Şifre Sıfırlama             | “Şifremi unuttum” ile mail adresine reset linki gönderme ve şifre yenileme. |
| Güvenlik Mesajları          | Girişte “kullanıcı adı veya şifre yanlış” gibi genel hata mesajları ile güvenlik sağlama. |
| Yapay Zekâ Destekli Yorum Denetimi – ToxicBERT | Yapay zekâ destekli toksik yorum tespiti, Helsinki-NLP ile çeviri ve admin onayı. |
| Google ile Giriş            | Google OAuth ile hızlı ve güvenli sosyal giriş imkanı. |

---

## 🛠️ Proje Detayları  

### 1. Kullanıcı Kayıt ve Doğrulama  
- Kayıt sırasında MailKit SMTP kullanılarak kullanıcıya doğrulama maili gönderilir.  
- Kullanıcı mail adresini doğrulamadan giriş yapamaz.  
- Doğrulama yapılmadan giriş denemesi yapıldığında uyarı verilir.  

### 2. Mesajlaşma Sistemi  
- Kullanıcılar kendi gelen kutusundaki mesajları görebilir, detayına tıklayabilir ve cevaplayabilir.  
- Gönderilen mesajlar da kullanıcı tarafından listelenebilir.  
- Mesajlaşma UI/UX, kullanıcı deneyimini artıracak şekilde tasarlanmıştır.  

### 3. Rol Yönetimi ve Erişim Kontrolü  
- Admin kullanıcılar roller oluşturabilir ve kullanıcılara rol atayabilir.  
- Örneğin, sadece Admin rolü olan kullanıcılar rol yönetimi sayfalarına erişebilir.  
- Erişim engellenen sayfalarda 403 (Forbidden) hata sayfası gösterilir.  
- Kısıtlanan sayfalar:  
  - Rol listesi, rol atama sayfası  
  - Kullanıcı listesi  
  - Yorum yönetimi  

### 4. JWT ve Token Yönetimi  
- Kullanıcı girişinde JWT token üretilir ve HMAC256 algoritması ile şifrelenir.  
- Token süresi 5 dakika olarak ayarlanmıştır.  
- Bu kısa süre nedeniyle refresh token mekanizması ile kullanıcı yeniden login olmadan token yenileyebilir.  
- Token güvenliği sistemin temelini oluşturur.  

### 5. Hata Sayfaları  
| Hata Kodu | Açıklama                              |
|-----------|----------------------------------------|
| 401       | Yetkisiz erişim (Unauthorized) – Kullanıcı giriş gerektirir |
| 403       | Yasaklanmış erişim (Forbidden) – Rol kısıtlaması sonucu |
| 404       | Sayfa bulunamadı – Yanlış URL veya eksik kaynak |

### 6. Şifre Sıfırlama Akışı  
- Kullanıcı “Şifremi unuttum” butonuna tıklar.  
- Kendi mail adresini girer ve sistemden reset linki gönderilir.  
- Maildeki linke tıklanarak şifre yenileme sayfasına ulaşılır.  
- Bu sayede kullanıcı hesabını güvenli şekilde kurtarabilir.  

### 7. Girişte Güvenlik  
- Kullanıcı adı veya şifreden biri yanlışsa, “Kullanıcı adı veya şifre yanlış” genel hata mesajı verilir.  
- Bu yöntem ile sistemde kayıtlı kullanıcı varlığı hakkında bilgi sızdırılmaz.  
- Brute force ve kullanıcı tahmini saldırılarına karşı önlem alınmıştır.  

### 8. Yapay Zekâ Destekli Yorum Filtreleme – ToxicBERT  
- Kullanıcı forumda yorum yaparken yorum ToxicBERT ile analiz edilir.  
- Toksik skoru 0.5 üzerindeki yorumlar adminin incelemesine düşer.  
- ToxicBERT İngilizce dilinde yüksek doğrulukta olduğu için:  
  - Kullanıcı yorumu önce Helsinki‑NLP modeli ile İngilizceye çevrilir.  
  - Toksik analizi yapılır.  
  - Sonuç Türkçeye çevrilip yayınlama kararı verilir.  

### 9. Google ile Sosyal Giriş  
- Kullanıcı “Google ile giriş yap” butonuna tıklayarak Google OAuth sayfasına yönlendirilir.  
- Google ile başarılı giriş sonrası, kullanıcının GoogleKey bilgisi veritabanında saklanır.  
- Böylece sosyal giriş ile hızlı ve güvenli oturum açma sağlanır.  

---

## 📦 Kullanılan Teknolojiler ve Kütüphaneler  
| Teknoloji / Kütüphane            | Açıklama                                          |
|----------------------------------|---------------------------------------------------|
| .NET Core 9.0                    | Ana backend framework                             |
| MailKit                          | SMTP üzerinden mail gönderme ve doğrulama        |
| JWT (System.IdentityModel.Tokens.Jwt) | Token yönetimi ve güvenlik                    |
| Helsinki-NLP                     | Makine çevirisi (Türkçe → İngilizce)             |
| ToxicBERT                        | Yapay zekâ toksik yorum analizi                   |
| Google OAuth                     | Sosyal giriş API                                  |

---

## 🏗️ Proje Mimarisi  
Uygulama, aşağıdaki katmanları tek katmanda birleştiren bir mimariyle geliştirilmiştir:

- Kullanıcı Arayüzü (Views, Controllers) — Kullanıcının sistemle etkileşimini sağlar.  
- İş Mantığı (Kullanıcı Kayıt, Rol Yönetimi, Mesajlaşma) — Uygulamanın temel davranışları ve kuralları burada uygulanır.  
- Veri Katmanı (Entity Framework veya ORM) — Veritabanı işlemleri için kullanılır.  
- Güvenlik Katmanı (JWT, HMAC256, 2FA, Mail Doğrulama) — Kimlik doğrulama, şifreleme, token yönetimi ve mail doğrulama işlemleri bu alanda yapılır.  
- Üçüncü Parti Entegrasyonlar — Google OAuth, MailKit, Helsinki-NLP, ToxicBERT gibi dış sistemlerle entegrasyon sağlanır.

-----
![Register](https://github.com/user-attachments/assets/375c7a1b-ce6a-4328-aba8-912b39a99d1a)
![UserLogin](https://github.com/user-attachments/assets/55f48726-cd3b-4de0-8f97-04f5f4558c66)
![Email Validasyon](https://github.com/user-attachments/assets/1811b292-d03f-4d10-baf3-a7938884a56a)
![Şifre Talebi](https://github.com/user-attachments/assets/bfe9e27e-4b02-40d8-8e14-0c72eb59f805)
![Şifre Talebi Link](https://github.com/user-attachments/assets/ddc8dd77-7530-408e-8a06-e88c8b3eece4)
![Şifre Yenileme Sayfası](https://github.com/user-attachments/assets/0a693333-0980-4018-869b-47d656df9d2f)
![Profil Düzenleme Sayfası](https://github.com/user-attachments/assets/2741cc65-96af-4c8c-810e-fe2e79088e3f)
![Google Giriş](https://github.com/user-attachments/assets/11f9a100-9c12-4a27-baa9-466bbd39a2b3)
![Token](https://github.com/user-attachments/assets/396dd627-355a-409e-bd37-c957900e7498)
![JWT Debugger](https://github.com/user-attachments/assets/a12437ea-7579-415a-99a0-3d08294f51ee)
![Yeni Mesaj Oluştur](https://github.com/user-attachments/assets/8ddd81fc-9dd9-4929-89bf-6266e3b1b195)
![Gelen Kutusu](https://github.com/user-attachments/assets/fba1cd9e-3390-4b6a-ae32-3d7f679f7733)
![Kategoriye Göre Filtreleme](https://github.com/user-attachments/assets/9e8e1733-7c65-4f8a-a5de-7f9235ca8f51)
![Kullanıcı Listesi](https://github.com/user-attachments/assets/d9cc31b6-b007-4d6f-8684-7c11bb0ca076)
![Yeni Yorum Ekle](https://github.com/user-attachments/assets/480e890f-dbae-44dd-9a7f-49fdf7aca533)
![Yorum Listesi](https://github.com/user-attachments/assets/8ce8c8d4-6579-4f1b-bdc4-47fefdb2a3ec)
![Kategori Listesi](https://github.com/user-attachments/assets/1c164459-7043-4774-848c-8ae1f467c3c4)
![Yeni Kategori Ekleme ](https://github.com/user-attachments/assets/59685f42-52d6-4190-973c-ef02f809c1c2)
![Kategori Güncelleme](https://github.com/user-attachments/assets/698f4aa3-4e31-478e-b1b7-7c127889bd71)
![Rol Listesi](https://github.com/user-attachments/assets/1295d14c-ece0-442b-8afd-0049e61c5319)
![Rol Oluşturma Sayfası](https://github.com/user-attachments/assets/d566bfb7-fc8b-4ee4-a20a-4734ce46d8a6)
![401](https://github.com/user-attachments/assets/bd7f264f-0120-43bf-8abc-c0ffffe65266)
![403](https://github.com/user-attachments/assets/0fb460bc-a514-43df-8de4-28b38107d9ad)
![404](https://github.com/user-attachments/assets/f6c756ea-c909-4351-b6ce-3f5757546211)









