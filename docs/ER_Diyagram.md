# ER Diyagramı — KutuphaneOtomasyonuDB

```mermaid
erDiagram
 Kategoriler ||--o{ Kitaplar : siniflandirir
 Kitaplar ||--o{ OduncIslemleri : odunc_verilir
 Uyeler ||--o{ OduncIslemleri : odunc_alir
 Kitaplar ||--o{ KitapStokLog : stok_gecmisi

 Kategoriler { int KategoriID PK; nvarchar KategoriAdi }
 Kitaplar { int KitapID PK; nvarchar KitapAdi; nvarchar Yazar; nvarchar ISBN; int KategoriID FK; smallint YayinYili; int ToplamAdet; int MevcutAdet }
 Uyeler { int UyeID PK; nvarchar Ad; nvarchar Soyad; nvarchar Telefon; nvarchar Email; datetime2 KayitTarihi }
 OduncIslemleri { int OduncID PK; int UyeID FK; int KitapID FK; date OduncTarihi; date SonTeslimTarihi; date IadeTarihi; nvarchar Durum }
 KitapStokLog { int LogID PK; int KitapID FK; int EskiMevcut; int YeniMevcut; datetime2 IslemTarihi }
```

## İlişkiler
- Kategoriler 1-N Kitaplar: Her kitap bir kategoriye bağlıdır.
- Uyeler 1-N OduncIslemleri: Bir üye birden fazla kitap ödünç alabilir.
- Kitaplar 1-N OduncIslemleri: Bir kitabın birden fazla ödünç geçmişi olabilir.
- Kitaplar 1-N KitapStokLog: Ödünç/iade kaynaklı mevcut adet değişiklikleri kaydedilir.

`OduncIslemleri`, üyeler ile kitaplar arasındaki çoktan çoğa ilişkiyi çözen işlem tablosudur.
