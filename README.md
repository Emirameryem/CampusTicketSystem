# Kampüs Destek & Ticket Yönetim Sistemi

## Proje Açıklaması

Kampüs Destek & Ticket Yönetim Sistemi, öğrencilerin, akademisyenlerin ve idari personelin kampüs içi akademik, teknik ve idari sorunları için destek birimlerine ticket açabildiği ve takip edebildiği bir web uygulamasıdır.

## Teknoloji Stack

- **Framework:** ASP.NET Core 8.0 MVC
- **Veritabanı:** SQL Server (LocalDB)
- **ORM:** Entity Framework Core 8.0
- **Authentication:** ASP.NET Core Identity
- **Mapping:** AutoMapper
- **Frontend:** Bootstrap 5, HTML5, CSS3

## Özellikler

### Kullanıcı Rolleri

1. **Öğrenci/Akademisyen/İdari Personel (Student/Academic/Staff)**
   - Yeni ticket açabilir
   - Kendi ticket'larını görüntüleyebilir
   - Ticket'larına gelen yanıtları görebilir
   - Ticket'lara yorum ekleyebilir

2. **Destek Personeli (Support)**
   - Kendisine atanan ticket'ları yönetir
   - Ticket durumunu değiştirebilir
   - Ticket'a yorum/cevap ekleyebilir
   - Departmana ait açık tüm ticket'ları görebilir

3. **Departman Yöneticisi (Department)**
   - Departmana gelen tüm ticket'ları görür
   - Ticket'ları destek personeline atayabilir
   - Destek personellerinin haftalık performans raporlarını görür
   - Departman istatistiklerini görüntüleyebilir

4. **Yönetici (Admin)**
   - Kategori, kullanıcı rolü, raporlar vb. genel yönetim
   - Tüm ticket'ları görüntüleyebilir
   - Sistem istatistiklerini görüntüleyebilir

### Ticket Yönetimi

- **Ticket Oluşturma:** Başlık, açıklama, departman seçimi, öncelik belirleme
- **Durum Yönetimi:** Open, In Progress, Resolved, Closed
- **Öncelik Seviyeleri:** Low, Medium, High
- **Atama:** Ticket'ları destek personeline atama
- **Yorum Sistemi:** Ticket'lara yorum ekleme ve takip

### Filtreleme ve Sıralama

- Departmana göre filtreleme
- Duruma göre filtreleme
- Önceliğe göre sıralama
- Tarihsel sıralama

### Raporlama

- **Destek Personeli Performansı:** Haftalık performans raporu
  - Tamamlanan ticket sayısı
  - Açık ticket sayısı
  - Ortalama yanıt süresi
  - Ortalama çözüm süresi
  
- **Departman Raporu:** Departman bazlı istatistikler
- **Sistem İstatistikleri:** Genel sistem istatistikleri

## Kurulum

### Gereksinimler

- .NET 8.0 SDK
- SQL Server (LocalDB)
- Visual Studio 2022 (önerilen)

### Adımlar

1. **Projeyi Klonlayın/İndirin**
   ```bash
   cd CampusTicketSystem
   ```

2. **NuGet Paketlerini Yükleyin**
   ```bash
   dotnet restore
   ```

3. **Veritabanı Migrasyonunu Çalıştırın**
   ```bash
   dotnet ef database update
   ```

4. **Uygulamayı Çalıştırın**
   ```bash
   dotnet run
   ```

5. **Tarayıcıda Açın**
   ```
   https://localhost:5001
   ```

## Varsayılan Kullanıcılar

Sistem başlangıçta aşağıdaki test kullanıcılarını oluşturur:

### Admin
- **Kullanıcı Adı:** admin
- **E-posta:** admin@university.edu
- **Şifre:** Admin123!

### Departman Yöneticileri
- **Kullanıcı Adı:** dept1, dept2, dept3, dept4
- **E-posta:** dept1@university.edu, dept2@university.edu, vb.
- **Şifre:** Dept123!

### Destek Personeli
- **Kullanıcı Adı:** support1, support2, support3
- **E-posta:** support1@university.edu, support2@university.edu, vb.
- **Şifre:** Support123!

### Öğrenciler
- **Kullanıcı Adı:** student1, student2, student3
- **E-posta:** student1@university.edu, student2@university.edu, vb.
- **Şifre:** Student123!

## Veritabanı Şeması

### Tablolar

1. **AspNetUsers** - Kullanıcı bilgileri
2. **Departments** - Departman bilgileri
3. **Tickets** - Ticket bilgileri
4. **Comments** - Yorum bilgileri
5. **AspNetRoles** - Rol tanımları
6. **AspNetUserRoles** - Kullanıcı-Rol ilişkileri

## Proje Yapısı

```
CampusTicketSystem/
├── Controllers/
│   ├── HomeController.cs
│   ├── TicketsController.cs
│   ├── CommentsController.cs
│   └── ReportsController.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── Department.cs
│   ├── Ticket.cs
│   ├── Comment.cs
│   └── ErrorViewModel.cs
├── Services/
│   ├── ITicketService.cs
│   ├── TicketService.cs
│   ├── IDepartmentService.cs
│   ├── DepartmentService.cs
│   ├── ICommentService.cs
│   ├── CommentService.cs
│   ├── IReportService.cs
│   └── ReportService.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── DTOs/
│   ├── TicketDto.cs
│   ├── CommentDto.cs
│   ├── DepartmentDto.cs
│   └── ReportDto.cs
├── Views/
│   ├── Home/
│   ├── Tickets/
│   ├── Comments/
│   ├── Reports/
│   └── Shared/
├── wwwroot/
│   ├── css/
│   └── js/
├── Program.cs
├── appsettings.json
└── CampusTicketSystem.csproj
```

## Gelecek Geliştirmeler

- E-posta bildirimleri
- Dosya eki desteği
- Gelişmiş raporlama (PDF export)
- Bildirim sistemi
- Kategori yönetimi
- Ticket şablonları
- Canlı sohbet desteği
- Mobil uygulama

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## İletişim

Sorularınız veya önerileriniz için lütfen iletişime geçiniz.
