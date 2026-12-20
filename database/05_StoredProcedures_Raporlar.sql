USE KutuphaneOtomasyonuDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokOduncAlinanKitaplar @Adet INT=5 AS
 SELECT TOP(@Adet) b.KitapAdi,b.Yazar,COUNT(*) OduncSayisi
 FROM dbo.OduncIslemleri o JOIN dbo.Kitaplar b ON b.KitapID=o.KitapID
 GROUP BY b.KitapAdi,b.Yazar ORDER BY COUNT(*) DESC;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnAktifUyeler AS
 SELECT TOP(10) u.UyeID,u.Ad+N' '+u.Soyad Uye,COUNT(*) OduncSayisi
 FROM dbo.OduncIslemleri o JOIN dbo.Uyeler u ON u.UyeID=o.UyeID
 GROUP BY u.UyeID,u.Ad,u.Soyad ORDER BY COUNT(*) DESC;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_GecikenKitaplar AS
 SELECT u.Ad+N' '+u.Soyad Uye,b.KitapAdi,o.OduncTarihi,o.SonTeslimTarihi,
 DATEDIFF(DAY,o.SonTeslimTarihi,CONVERT(date,GETDATE())) GecikmeGun
 FROM dbo.OduncIslemleri o JOIN dbo.Uyeler u ON u.UyeID=o.UyeID JOIN dbo.Kitaplar b ON b.KitapID=o.KitapID
 WHERE o.Durum=N'Ödünçte' AND o.SonTeslimTarihi<CONVERT(date,GETDATE())
 ORDER BY o.SonTeslimTarihi;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_MevcutKitaplar AS
 SELECT KitapAdi,Yazar,ToplamAdet,MevcutAdet,ToplamAdet-MevcutAdet OdunctekiAdet
 FROM dbo.Kitaplar ORDER BY KitapAdi;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TarihAraligi @Baslangic DATE,@Bitis DATE AS
 SELECT u.Ad+N' '+u.Soyad Uye,b.KitapAdi,o.OduncTarihi,o.SonTeslimTarihi,o.IadeTarihi,o.Durum
 FROM dbo.OduncIslemleri o JOIN dbo.Uyeler u ON u.UyeID=o.UyeID JOIN dbo.Kitaplar b ON b.KitapID=o.KitapID
 WHERE o.OduncTarihi BETWEEN @Baslangic AND @Bitis ORDER BY o.OduncTarihi;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_StokHareketleri AS
 SELECT b.KitapAdi,l.EskiMevcut,l.YeniMevcut,l.IslemTarihi
 FROM dbo.KitapStokLog l JOIN dbo.Kitaplar b ON b.KitapID=l.KitapID ORDER BY l.IslemTarihi DESC;
GO
