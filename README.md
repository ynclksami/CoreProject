# 📝 CoreProject | Katmanlı Blog ve İçerik Yönetimi

![.NET 5](https://img.shields.io/badge/.NET-5.0-512BD4?style=for-the-badge)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-0078D4?style=for-the-badge)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core%205-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge)

## 📌 Proje Hakkında

Bu projeyi, Murat Yücedağ’ın YouTube kanalında yayımladığı ASP.NET Core eğitimindeki blog projesini adım adım uygulayarak geliştirdim.
CoreProject, blog yazılarının yayımlanması, ziyaretçi yorumlarının alınması ve site içeriğinin yönetilmesi için geliştirdiğim bir ASP.NET Core MVC uygulamasıdır. Ziyaretçiler blog yazılarını okuyabilir ve iletişim sayfası üzerinden mesaj gönderebilir. Uygulamadaki `Admin` ve `Member` alanları, yönetim ve üye ekranlarını kendi MVC Areas yapıları içinde düzenler.

Projede web arayüzünü, iş mantığını, veri erişimini ve varlık sınıflarını ayrı projelere ayırdım. Çözümde MVC uygulamasının yanında Web API ve JWT üzerine ayrı örnek projeler de bulunur.

## ✨ Proje Özellikleri

| Modül | Açıklama |
| --- | --- |
| 📰 Blog | Blog yazılarının listelenmesi ve yazı detaylarının görüntülenmesi |
| 💬 Yorum ve Puanlama | Yorum kayıtları üzerinden yazıların toplam puanının ve yorum sayısının güncellenmesi |
| 📄 Site Sayfaları | Ana sayfa, hakkında ve iletişim bölümleri |
| ⚙️ Admin ve Üye Alanları | Yönetim ve üye ekranlarının ayrı MVC Areas altında düzenlenmesi |
| 🔐 Kullanıcı İşlemleri | ASP.NET Core Identity ile kullanıcı ve oturum işlemleri |
| 🧪 API Örnekleri | Web API ve JWT kimlik doğrulaması için çözümde yer alan ayrı uygulamalar |

## 🧱 Proje Yapısı

| Proje | Sorumluluğu |
| --- | --- |
| `CoreProject` | MVC web uygulaması, Razor görünümleri, ViewComponent’ler ve Admin/Member alanları |
| `BusinessLayer` | İş mantığı ve servisler |
| `DataAccessLayer` | Entity Framework Core ile veri erişimi |
| `EntityLayer` | Blog, yorum ve kullanıcı gibi uygulama varlıkları |
| `CoreProjectApi` | Ayrı Web API örneği |
| `JasonWTCoreProjectApi` | JWT üzerine ayrı API örneği |

## 🗄️ SQL Trigger’ları

Repodaki `Trigger.txt`, blog yazıları ve yorum puanları için üç SQL Server tetikleyicisi içerir.

- `AddBlogInRatingTable` yeni bir blog yazısı eklendiğinde değerlendirme kaydı oluşturur.
- `AddBlogRatingInBlog` değerlendirme kaydını ilgili blog yazısıyla ilişkilendirir.
- `UpdateBlogRating` yeni yorum eklendiğinde ilgili yazının toplam puanını ve yorum sayısını günceller.

## 🛠️ Kullanılan Teknolojiler

- **C# ve ASP.NET Core MVC** ile web uygulaması
- **Entity Framework Core 5 ve SQL Server** ile veri erişimi
- **ASP.NET Core Identity** ile kullanıcı yönetimi
- **Razor, MVC Areas ve ViewComponent’ler** ile arayüz yapısı
- **FluentValidation** ile veri doğrulama
- **X.PagedList** ile sayfalama
- **ClosedXML** ile Excel dosyası işlemleri

## 🚀 Yerelde Çalıştırma

1. Repoyu klonlayın.

   ```bash
   git clone https://github.com/ynclksami/CoreProject.git
   ```

2. `CoreProject.sln` dosyasını Visual Studio’da açın. Ana MVC projesi için .NET 5 ile uyumlu SDK ve çalışma zamanını hazırlayın, ardından NuGet paketlerini geri yükleyin.
3. SQL Server bağlantısını yerel ortamınıza göre düzenleyin ve uygulamanın veritabanı şemasını oluşturun.
4. Yorum ve puanlama akışını kullanmak için şema oluşturulduktan sonra `Trigger.txt` içindeki SQL komutlarını ilgili veritabanında uygulayın.
5. `CoreProject` projesini başlangıç projesi olarak seçip çalıştırın. API örneklerini incelemek için ilgili API projesini ayrıca başlatın.
