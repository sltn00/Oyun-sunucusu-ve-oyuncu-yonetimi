# Oyun-sunucusu-ve-oyuncu-yonetimi
Bu proje çok oyunculu oyunlarda oyuncuların ELO puanlarını, maç istatistiklerini, envanterlerini, katıldıkları turnuvaları ve görev başarımlarını yönetmek için tasarlanmış bir veritabanı sistemidir. Sistem üzerinden oyuncuların performansları takip edilmekte, hile/şikayet durumları kontrol edilmektedir ve anlık sıralamalar listelenmektedir.

## Kullanılan Teknolojiler

- **Programlama Dili:** C#
- **Arayüz Teknolojisi:** Windows Forms
- **IDE:** Visual Studio 2022
- **Framework:** .NET Framework 4.7.2
- **Veritabanı:** Microsoft SQL Server
- **Veritabanı Bağlantısı:** Microsoft.Data.SqlClient
- **Şifre Güvenliği:** BCrypt parola hashleme

## Uygulama Özellikleri

### 1. Kullanıcı Giriş ve Kayıt Sistemi
- Kullanıcı kaydı oluşturma
- Kullanıcı girişi yapma
- Şifrelerin BCrypt ile hashlenerek saklanması
- Şifre doğrulama işlemleri

### 2. Oyuncu Yönetimi
- Oyuncu ekleme
- Oyuncu bilgilerini güncelleme
- Oyuncu silme
- Oyuncu arama ve listeleme
- ELO puanı ve seviye bilgilerinin görüntülenmesi

### 3. Sunucu Yönetimi
- Oyun sunucusu ekleme
- Sunucu bilgilerini güncelleme ve silme
- Sunucu arama ve listeleme
- Sunucu bölgesi ve oyuncu kapasitesi bilgilerinin takibi

### 4. Maç Yönetimi
- Maç kayıtlarını oluşturma
- Maç bilgilerini güncelleme ve silme
- Maç arama ve listeleme
- Sunucu ve sezon bilgileriyle maç kayıtlarının ilişkilendirilmesi

### 5. Turnuva Yönetimi
- Turnuva oluşturma
- Turnuva bilgilerini güncelleme ve silme
- Ödül havuzu ve başlangıç tarihi bilgilerini yönetme
- Kazanan oyuncuyu belirleme
- Turnuvaları listeleme ve arama

### 6. İstatistik ve Raporlama
- Oyuncu performanslarını görüntüleme
- ELO sıralaması oluşturma
- Maç istatistiklerini inceleme
- Turnuva raporlarını görüntüleme
- Oyuncuların öldürme, ölüm, asist ve KDA gibi performans verilerini inceleme

### 7. Ban Yönetimi
- Oyunculara ban kaydı oluşturma
- Ban sebebi ve tarih bilgilerini kaydetme
- Ban kayıtlarını listeleme, arama ve silme

### 8. Şikayet Yönetimi
- Oyuncular arasında şikayet kaydı oluşturma
- Şikayet sebebini kaydetme
- Şikayet durumunu güncelleme
- Şikayetleri listeleme, arama ve silme

### 9. Envanter Yönetimi
- Karakterlere eşya ekleme
- Eşya bilgilerini güncelleme ve silme
- Eşya adetlerini takip etme
- Eşyaları nadirlik seviyelerine göre yönetme
- Envanter kayıtlarını listeleme ve arama

### 10. Hile Tespit ve Şüpheli Oyuncu Analizi
- Oyuncuların maç istatistiklerini inceleme
- Öldürme, ölüm ve asist değerlerinden KDA hesaplama
- Belirlenen istatistiksel eşiklere göre şüpheli performansları işaretleme

**Not:** Bu modül, istatistiksel eşiklere dayalı basit bir ön değerlendirme mekanizmasıdır. Şüpheli olarak işaretlenen oyuncunun kesinlikle hile yaptığı anlamına gelmez.

### 11. Görev Yönetimi
- Yeni görev oluşturma
- Görev bilgilerini güncelleme ve silme
- Oyunculara görev atama
- Görevlerin tamamlanma durumunu takip etme
- Tamamlanma tarihini kaydetme
- Görev ödülü olarak XP değerlerini yönetme

### 12. Mikro Ödeme Yönetimi
- Oyuncuların mikro ödeme kayıtlarını oluşturma
- Ürün adı, fiyat ve tarih bilgilerini kaydetme
- Ödeme kayıtlarını güncelleme ve silme
- Oyuncu veya ürün adına göre arama
- Toplam harcama tutarını görüntüleme

**Not:** Bu modül ödeme kayıtlarının yönetilmesini sağlar; gerçek banka veya kart üzerinden ödeme işlemi gerçekleştirmez.

## Veritabanı Yapısı

Proje ilişkisel veritabanı yaklaşımıyla tasarlanmıştır. Tablolar arasında birincil anahtar (Primary Key) ve yabancı anahtar (Foreign Key) ilişkileri kullanılarak veri bütünlüğü sağlanmıştır.

Veritabanında bulunan temel tablolar:

- Ban
- Envanter
- Gorev
- Karakter
- Mac
- MacOyuncu
- Microtransaction
- Oyuncu
- OyuncuGorev
- Sezon
- Sikayet
- Stat
- Sunucu
- Turnuva

Veritabanında oyuncu, maç, sunucu, turnuva, karakter, görev ve diğer oyun işlemleri birbiriyle ilişkili şekilde tutulmaktadır.

## Kullanılan Veritabanı İşlemleri

Uygulama geliştirilirken aşağıdaki SQL işlemlerinden yararlanılmıştır:

- INSERT: Yeni kayıt ekleme
- SELECT: Verileri listeleme ve görüntüleme
- UPDATE: Kayıt güncelleme
- DELETE: Kayıt silme
- WHERE ve LIKE: Filtreleme ve arama
- JOIN: İlişkili tablolardan veri çekme
- GROUP BY: Gruplandırma ve istatistiksel raporlama
- SUM, COUNT ve AVG: Toplama, sayma ve ortalama hesaplama

## Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden bilgisayarınıza indirin veya klonlayın.
2. SQL Server üzerinde `Oyun_sunucu_ve_oyuncu_yonetimi` isimli veritabanını oluşturun.
3. Projede bulunan SQL dosyalarını kullanarak veritabanı tablolarını oluşturun ve gerekli başlangıç verilerini ekleyin.
4. Visual Studio 2022 ile `OyunSunucuYonetimi.sln` çözüm dosyasını açın.
5. Gerekli NuGet paketlerinin yüklendiğinden emin olun.
6. `Veritabani.cs` dosyasındaki bağlantı ayarlarını kendi SQL Server ortamınıza göre düzenleyin.
7. Projeyi derleyin ve çalıştırın.

## Projenin Amacı ve Kazanımları

Bu proje kapsamında ilişkisel veritabanı tasarımı, SQL sorguları, C# ile masaüstü uygulama geliştirme, veritabanı bağlantısı, kullanıcı doğrulama, CRUD işlemleri, tablolar arası ilişkiler ve raporlama konularında uygulamalı çalışmalar gerçekleştirilmiştir.

Geliştirilen sistem sayesinde çok oyunculu oyun ortamlarında ihtiyaç duyulan farklı yönetim işlemlerinin tek bir masaüstü uygulaması üzerinden yürütülmesi hedeflenmiştir.

## Geliştirici

**Proje:** Oyun Sunucusu ve Oyuncu Yönetim Sistemi  
**Geliştirme Ortamı:** Visual Studio 2022  
**Dil:** C#  
**Veritabanı:** Microsoft SQL Server
