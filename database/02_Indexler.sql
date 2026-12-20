USE KutuphaneOtomasyonuDB;
GO
CREATE INDEX IX_Kitaplar_Ad ON dbo.Kitaplar(KitapAdi);
CREATE INDEX IX_Kitaplar_Yazar ON dbo.Kitaplar(Yazar);
CREATE INDEX IX_Odunc_Uye ON dbo.OduncIslemleri(UyeID) INCLUDE(KitapID,Durum,OduncTarihi);
CREATE INDEX IX_Odunc_Kitap ON dbo.OduncIslemleri(KitapID) INCLUDE(UyeID,Durum);
CREATE INDEX IX_Odunc_Teslim ON dbo.OduncIslemleri(SonTeslimTarihi,Durum);
CREATE INDEX IX_Uyeler_SoyadAd ON dbo.Uyeler(Soyad,Ad);
GO
