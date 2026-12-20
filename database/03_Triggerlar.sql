USE KutuphaneOtomasyonuDB;
GO
CREATE OR ALTER TRIGGER dbo.trg_Odunc_StokGuncelle ON dbo.OduncIslemleri
AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @D TABLE(KitapID INT PRIMARY KEY, Degisim INT);
 INSERT @D
 SELECT KitapID,SUM(Degisim) FROM(
   SELECT KitapID,-1 Degisim FROM inserted WHERE Durum=N'Ödünçte'
   UNION ALL
   SELECT KitapID,1 FROM deleted WHERE Durum=N'Ödünçte'
 ) X GROUP BY KitapID;
 IF EXISTS(SELECT 1 FROM dbo.Kitaplar k JOIN @D d ON d.KitapID=k.KitapID WHERE k.MevcutAdet+d.Degisim<0)
 THROW 51001,N'Bu kitap için yeterli mevcut kopya yok.',1;
 UPDATE k SET MevcutAdet=MevcutAdet+d.Degisim
 FROM dbo.Kitaplar k JOIN @D d ON d.KitapID=k.KitapID WHERE d.Degisim<>0;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_Kitap_StokLog ON dbo.Kitaplar
AFTER UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF NOT UPDATE(MevcutAdet) RETURN;
 INSERT dbo.KitapStokLog(KitapID,EskiMevcut,YeniMevcut)
 SELECT i.KitapID,d.MevcutAdet,i.MevcutAdet
 FROM inserted i JOIN deleted d ON i.KitapID=d.KitapID
 WHERE i.MevcutAdet<>d.MevcutAdet;
END;
GO
