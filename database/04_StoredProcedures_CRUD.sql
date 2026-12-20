USE KutuphaneOtomasyonuDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Listele AS
 SELECT k.KategoriID,k.KategoriAdi,COUNT(b.KitapID) KitapSayisi
 FROM dbo.Kategoriler k LEFT JOIN dbo.Kitaplar b ON b.KategoriID=k.KategoriID
 GROUP BY k.KategoriID,k.KategoriAdi ORDER BY k.KategoriAdi;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Ekle @KategoriAdi NVARCHAR(60) AS
BEGIN SET NOCOUNT ON; SET @KategoriAdi=LTRIM(RTRIM(@KategoriAdi));
 IF NULLIF(@KategoriAdi,N'') IS NULL THROW 51010,N'Kategori adı boş olamaz.',1;
 INSERT dbo.Kategoriler(KategoriAdi) VALUES(@KategoriAdi); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Guncelle @KategoriID INT,@KategoriAdi NVARCHAR(60) AS
BEGIN SET NOCOUNT ON; SET @KategoriAdi=LTRIM(RTRIM(@KategoriAdi));
 IF NULLIF(@KategoriAdi,N'') IS NULL THROW 51010,N'Kategori adı boş olamaz.',1;
 UPDATE dbo.Kategoriler SET KategoriAdi=@KategoriAdi WHERE KategoriID=@KategoriID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Sil @KategoriID INT AS
BEGIN SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM dbo.Kitaplar WHERE KategoriID=@KategoriID) THROW 51011,N'Kategoriye bağlı kitaplar var.',1;
 DELETE dbo.Kategoriler WHERE KategoriID=@KategoriID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kitap_Listele AS
 SELECT b.KitapID,b.KitapAdi,b.Yazar,b.ISBN,b.KategoriID,k.KategoriAdi,b.YayinYili,b.ToplamAdet,b.MevcutAdet
 FROM dbo.Kitaplar b JOIN dbo.Kategoriler k ON k.KategoriID=b.KategoriID ORDER BY b.KitapAdi;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kitap_Ara @Aranan NVARCHAR(150) AS
 SELECT b.KitapID,b.KitapAdi,b.Yazar,b.ISBN,b.KategoriID,k.KategoriAdi,b.YayinYili,b.ToplamAdet,b.MevcutAdet
 FROM dbo.Kitaplar b JOIN dbo.Kategoriler k ON k.KategoriID=b.KategoriID
 WHERE b.KitapAdi LIKE N'%'+@Aranan+N'%' OR b.Yazar LIKE N'%'+@Aranan+N'%' OR k.KategoriAdi LIKE N'%'+@Aranan+N'%';
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kitap_Ekle
 @KitapAdi NVARCHAR(150),@Yazar NVARCHAR(100),@ISBN NVARCHAR(20)=NULL,@KategoriID INT,@YayinYili SMALLINT=NULL,@ToplamAdet INT
AS BEGIN SET NOCOUNT ON;
 SET @KitapAdi=LTRIM(RTRIM(@KitapAdi)); SET @Yazar=LTRIM(RTRIM(@Yazar)); SET @ISBN=NULLIF(LTRIM(RTRIM(@ISBN)),N'');
 IF NULLIF(@KitapAdi,N'') IS NULL OR NULLIF(@Yazar,N'') IS NULL THROW 51020,N'Kitap adı ve yazar boş olamaz.',1;
 IF @ToplamAdet<0 THROW 51021,N'Kitap adedi negatif olamaz.',1;
 INSERT dbo.Kitaplar(KitapAdi,Yazar,ISBN,KategoriID,YayinYili,ToplamAdet,MevcutAdet)
 VALUES(@KitapAdi,@Yazar,@ISBN,@KategoriID,@YayinYili,@ToplamAdet,@ToplamAdet); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kitap_Guncelle
 @KitapID INT,@KitapAdi NVARCHAR(150),@Yazar NVARCHAR(100),@ISBN NVARCHAR(20)=NULL,@KategoriID INT,@YayinYili SMALLINT=NULL,@ToplamAdet INT
AS BEGIN SET NOCOUNT ON;
 DECLARE @Odunc INT=(SELECT COUNT(*) FROM dbo.OduncIslemleri WHERE KitapID=@KitapID AND Durum=N'Ödünçte');
 IF @ToplamAdet<@Odunc THROW 51022,N'Toplam adet, ödünçteki kitap sayısından az olamaz.',1;
 UPDATE dbo.Kitaplar SET KitapAdi=@KitapAdi,Yazar=@Yazar,ISBN=NULLIF(@ISBN,N''),KategoriID=@KategoriID,
 YayinYili=@YayinYili,ToplamAdet=@ToplamAdet,MevcutAdet=@ToplamAdet-@Odunc WHERE KitapID=@KitapID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Kitap_Sil @KitapID INT AS
BEGIN SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM dbo.OduncIslemleri WHERE KitapID=@KitapID) THROW 51023,N'Ödünç geçmişi bulunan kitap silinemez.',1;
 DELETE dbo.Kitaplar WHERE KitapID=@KitapID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Uye_Listele AS
 SELECT UyeID,Ad,Soyad,Ad+N' '+Soyad AdSoyad,Telefon,Email,KayitTarihi FROM dbo.Uyeler ORDER BY Soyad,Ad;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Uye_Ekle @Ad NVARCHAR(50),@Soyad NVARCHAR(50),@Telefon NVARCHAR(20)=NULL,@Email NVARCHAR(100)=NULL AS
BEGIN SET NOCOUNT ON;
 IF NULLIF(LTRIM(RTRIM(@Ad)),N'') IS NULL OR NULLIF(LTRIM(RTRIM(@Soyad)),N'') IS NULL THROW 51030,N'Ad ve soyad boş olamaz.',1;
 INSERT dbo.Uyeler(Ad,Soyad,Telefon,Email) VALUES(LTRIM(RTRIM(@Ad)),LTRIM(RTRIM(@Soyad)),NULLIF(@Telefon,N''),NULLIF(@Email,N'')); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Uye_Guncelle @UyeID INT,@Ad NVARCHAR(50),@Soyad NVARCHAR(50),@Telefon NVARCHAR(20)=NULL,@Email NVARCHAR(100)=NULL AS
 UPDATE dbo.Uyeler SET Ad=@Ad,Soyad=@Soyad,Telefon=NULLIF(@Telefon,N''),Email=NULLIF(@Email,N'') WHERE UyeID=@UyeID;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Uye_Sil @UyeID INT AS
BEGIN SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM dbo.OduncIslemleri WHERE UyeID=@UyeID) THROW 51031,N'Ödünç geçmişi olan üye silinemez.',1;
 DELETE dbo.Uyeler WHERE UyeID=@UyeID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Odunc_Listele AS
 SELECT o.OduncID,o.UyeID,u.Ad+N' '+u.Soyad Uye,o.KitapID,b.KitapAdi,o.OduncTarihi,o.SonTeslimTarihi,o.IadeTarihi,o.Durum
 FROM dbo.OduncIslemleri o JOIN dbo.Uyeler u ON u.UyeID=o.UyeID JOIN dbo.Kitaplar b ON b.KitapID=o.KitapID
 ORDER BY o.OduncTarihi DESC,o.OduncID DESC;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Odunc_Ekle @UyeID INT,@KitapID INT,@SonTeslimTarihi DATE AS
BEGIN SET NOCOUNT ON;
 IF @SonTeslimTarihi<CONVERT(date,GETDATE()) THROW 51040,N'Teslim tarihi geçmiş bir gün olamaz.',1;
 INSERT dbo.OduncIslemleri(UyeID,KitapID,SonTeslimTarihi) VALUES(@UyeID,@KitapID,@SonTeslimTarihi); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Odunc_Iade @OduncID INT AS
BEGIN SET NOCOUNT ON;
 UPDATE dbo.OduncIslemleri SET Durum=N'İade Edildi',IadeTarihi=CONVERT(date,GETDATE())
 WHERE OduncID=@OduncID AND Durum=N'Ödünçte';
 IF @@ROWCOUNT=0 THROW 51041,N'Aktif ödünç kaydı bulunamadı.',1; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Odunc_Sil @OduncID INT AS DELETE dbo.OduncIslemleri WHERE OduncID=@OduncID;
GO
