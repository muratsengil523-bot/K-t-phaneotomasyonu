USE KutuphaneOtomasyonuDB;
GO
IF EXISTS(SELECT 1 FROM dbo.Kategoriler) BEGIN PRINT N'Örnek veriler zaten mevcut.'; RETURN; END;
INSERT dbo.Kategoriler(KategoriAdi) VALUES(N'Roman'),(N'Bilim'),(N'Tarih'),(N'Kişisel Gelişim'),(N'Çocuk');
INSERT dbo.Kitaplar(KitapAdi,Yazar,ISBN,KategoriID,YayinYili,ToplamAdet,MevcutAdet)
SELECT v.KitapAdi,v.Yazar,v.ISBN,k.KategoriID,v.Yil,v.Adet,v.Adet
FROM (VALUES
(N'Suç ve Ceza',N'Fyodor Dostoyevski',N'9789750718533',N'Roman',1866,5),
(N'1984',N'George Orwell',N'9789750719387',N'Roman',1949,4),
(N'Sapiens',N'Yuval Noah Harari',N'9786055029357',N'Tarih',2011,3),
(N'Küçük Prens',N'Antoine de Saint-Exupéry',N'9789750721574',N'Çocuk',1943,6),
(N'İnsan Neyle Yaşar',N'Lev Tolstoy',NULL,N'Roman',1885,3)
) v(KitapAdi,Yazar,ISBN,Kategori,Yil,Adet)
JOIN dbo.Kategoriler k ON k.KategoriAdi=v.Kategori;
INSERT dbo.Uyeler(Ad,Soyad,Telefon,Email) VALUES
(N'Ahmet',N'Yılmaz',N'05321112233',N'ahmet@example.com'),
(N'Ayşe',N'Kaya',N'05332223344',N'ayse@example.com'),
(N'Mehmet',N'Demir',N'05343334455',N'mehmet@example.com');
GO
