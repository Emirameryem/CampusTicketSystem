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

