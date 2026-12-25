# 📚 Kütüphane Otomasyonu

C# Windows Forms, .NET 8 ve Microsoft SQL Server ile hazırlanmış masaüstü kütüphane yönetim sistemi.

## Özellikler
- Kategori yönetimi: ekleme, listeleme, güncelleme, silme.
- Kitap yönetimi: kitap adı, yazar, ISBN, kategori, yayın yılı ve toplam/mevcut adet.
- Üye yönetimi: üye kayıt ve iletişim bilgileri.
- Ödünç/iade: kitap ödünç verme, iade alma ve işlem geçmişi.
- Raporlar: en çok ödünç alınan kitaplar, aktif üyeler, geciken kitaplar, mevcut kitaplar ve stok hareketleri.

## Teknolojiler
C# / .NET 8, Windows Forms, SQL Server, SSMS, Microsoft.Data.SqlClient, Stored Procedure, Trigger, Index, Foreign Key.

## Veritabanı
Beş ilişkili tablo bulunur: `Kategoriler`, `Kitaplar`, `Uyeler`, `OduncIslemleri`, `KitapStokLog`.

- 17 CRUD Stored Procedure
- 6 rapor Stored Procedure
- 2 Trigger
- 8 Index
- Primary Key, Foreign Key ve CHECK kısıtları

### Triggerlar
- `trg_Odunc_StokGuncelle`: Ödünç verildiğinde mevcut adedi azaltır; iade edildiğinde artırır. Stok yetersizse işlemi iptal eder.
- `trg_Kitap_StokLog`: Kitabın mevcut adedi değiştiğinde önceki ve sonraki adedi loglar.

## Kurulum
1. SQL Server ve SSMS'i açıp sunucunuza bağlanın.
2. `database` klasöründeki SQL dosyalarını **sırasıyla** çalıştırın:
   1. `01_Veritabani_ve_Tablolar.sql`
   2. `02_Indexler.sql`
   3. `03_Triggerlar.sql`
   4. `04_StoredProcedures_CRUD.sql`
   5. `05_StoredProcedures_Raporlar.sql`
   6. `06_OrnekVeriler.sql`
3. `src/KutuphaneOtomasyonu/App.config` dosyasında `Server=localhost` kısmını kendi SQL Server örneğinize göre değiştirin. Örnek: `localhost\\SQLEXPRESS`.
4. `src/KutuphaneOtomasyonu/KutuphaneOtomasyonu.csproj` dosyasını Visual Studio 2022 ile açın.
5. NuGet paketleri yüklendikten sonra F5 ile çalıştırın.

## GitHub teslim planı
Ödev şartındaki gibi en az 3 commit'i farklı günlerde yapın. Gerçekten yaptığınız değişiklikleri ilgili günlerde commit edin; tarihleri geriye dönük göstermeyin.
- Commit 1: Proje iskeleti ve veritabanı
- Commit 2: Formlar ve ödünç/iade işlemleri
- Commit 3: Raporlar, ER diyagramı, README ve ekran görüntüleri

## Ekran görüntüleri
Gerçek uygulama ekran görüntülerini `docs/screenshots/` klasörüne ekleyin. Örneğin ana ekran, kitaplar, üyeler, ödünç/iade ve raporlar.

## Klasör yapısı
```text
KutuphaneOtomasyonu/
├── database/
├── docs/
│   ├── ER_Diyagram.md
│   └── screenshots/
└── src/
    └── KutuphaneOtomasyonu/
        ├── AnaForm.cs
        ├── Db.cs
        ├── Program.cs
        ├── App.config
        └── KutuphaneOtomasyonu.csproj
```

## 🖼️ Uygulama Ekran Görüntüleri

### Ana Ekran
![Ana Ekran](docs/screenshots/ana-ekran.jpg)

### Kategoriler
![Ürünler](docs/screenshots/kategoriler.jpg)

### Ödünc ve İade
![Müşteriler](docs/screenshots/odunc-iade.jpg)

### Raporlar
![Kategoriler](docs/screenshots/raporlar.jpg)

### Üyeler
![Satışlar](docs/screenshots/üyeler.jpg)


---

## Test Dokümantasyonu

Projenin test senaryolarına ve test süreçlerine aşağıdaki dosyadan ulaşabilirsiniz.

[TESTLER.md - Test Dokümantasyonu](docs/TESTLER.md)


---