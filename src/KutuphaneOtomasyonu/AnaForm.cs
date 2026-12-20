
using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;

namespace KutuphaneOtomasyonu;

public class AnaForm : Form
{
    TabControl tabs = new() { Dock = DockStyle.Fill };
    DataGridView gridKitap = new(), gridUye = new(), gridKat = new(), gridOdunc = new(), gridRapor = new();
    TextBox kitapAra = new(), kitapAd = new(), yazar = new(), isbn = new(), yil = new(), adet = new(), katAd = new();
    TextBox uyeAd = new(), uyeSoyad = new(), tel = new(), email = new();
    ComboBox kitapKat = new(), odUye = new(), odKitap = new();
    DateTimePicker teslim = new() { Format = DateTimePickerFormat.Short };
    int kitapId, uyeId, katId, oduncId;
    readonly Color lacivert = Color.FromArgb(25, 48, 82);
    readonly Color mavi = Color.FromArgb(43, 105, 170);
    readonly Color arkaPlan = Color.FromArgb(243, 246, 250);

    public AnaForm()
    {
        Text = "Kütüphane Otomasyonu";
        Width = 1450; Height = 900; MinimumSize = new Size(1180, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = arkaPlan;
        Font = new Font("Segoe UI", 9.5F);

        var header = new Panel { Dock = DockStyle.Top, Height = 0, BackColor = Color.White };
        var logo = new Label
        {
            Text = "📚",
            Font = new Font("Segoe UI Emoji", 23),
            ForeColor = lacivert,
            Location = new Point(24, 14),
            AutoSize = true
        };
        var baslik = new Label
        {
            Text = "KÜTÜPHANE YÖNETİM SİSTEMİ",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = lacivert,
            Location = new Point(82, 13),
            AutoSize = true
        };
        var altBaslik = new Label
        {
            Text = "Kitap, üye ve ödünç işlemlerinizi tek yerden yönetin",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(105, 119, 137),
            Location = new Point(84, 43),
            AutoSize = true
        };
        header.Controls.AddRange(new Control[] { logo, baslik, altBaslik });

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 225, BackColor = lacivert };
        var sideTitle = new Label
        {
            Text = "MENÜ",
            ForeColor = Color.FromArgb(170, 190, 214),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Location = new Point(22, 28),
            AutoSize = true
        };
        sidebar.Controls.Add(sideTitle);
        sidebar.Controls.Add(NavButton("  ▦   Kitaplar", 75, 0));
        sidebar.Controls.Add(NavButton("  ♙   Üyeler", 130, 1));
        sidebar.Controls.Add(NavButton("  ▤   Kategoriler", 185, 2));
        sidebar.Controls.Add(NavButton("  ⇄   Ödünç / İade", 240, 3));
        sidebar.Controls.Add(NavButton("  ▥   Raporlar", 295, 4));
        var sideFooter = new Label
        {
            Text = "KÜTÜPHANE OTOMASYONU\nMasaüstü Yönetim Paneli",
            ForeColor = Color.FromArgb(170, 190, 214),
            Font = new Font("Segoe UI", 8),
            Location = new Point(20, 760),
            AutoSize = true,
            Anchor = AnchorStyles.Left | AnchorStyles.Bottom
        };
        sidebar.Controls.Add(sideFooter);

        tabs.Dock = DockStyle.Fill;
        tabs.Appearance = TabAppearance.FlatButtons;
        tabs.ItemSize = new Size(0, 1);
        tabs.SizeMode = TabSizeMode.Fixed;
        tabs.Multiline = true;
        tabs.TabStop = false;

        Controls.Add(tabs);
        Controls.Add(sidebar);
        Controls.Add(header);
        header.BringToFront();

        KitapSekme(); UyeSekme(); KategoriSekme(); OduncSekme(); RaporSekme();
        foreach (var combo in new[] { kitapKat, odUye, odKitap })
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = new Font("Segoe UI", 10);
            combo.FlatStyle = FlatStyle.Flat;
        }
        teslim.Font = new Font("Segoe UI", 10);
        try { KitaplariYukle(); UyeleriYukle(); KategorileriYukle(); OduncleriYukle(); }
        catch (Exception ex) { Hata(ex); }
    }

    Button NavButton(string text, int y, int pageIndex)
    {
        var b = new Button
        {
            Text = text,
            Location = new Point(12, y),
            Size = new Size(201, 45),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = pageIndex == 0 ? mavi : lacivert,
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 76, 119);
        b.Click += (s, e) =>
        {
            tabs.SelectedIndex = pageIndex;
            foreach (Control c in b.Parent.Controls)
                if (c is Button nav) nav.BackColor = nav == b ? mavi : lacivert;
        };
        return b;
    }
    TabPage Sayfa(string s)
    {
        var p = new TabPage(s) { BackColor = Color.FromArgb(243, 246, 250), Padding = new Padding(8), AutoScroll = true };
        tabs.TabPages.Add(p); return p;
    }
    void Grid(DataGridView g, Control parent, int top = 15)
    {
        g.ReadOnly = true; g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false;
        g.MultiSelect = false; g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None;
        g.EnableHeadersVisualStyles = false; g.RowHeadersVisible = false;
        g.ColumnHeadersHeight = 42; g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 238, 246);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 54, 78);
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        g.DefaultCellStyle.ForeColor = Color.FromArgb(48, 59, 73);
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 231, 250);
        g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 48, 82);
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
        g.RowTemplate.Height = 36;
        g.Location = new Point(18, top); g.Size = new Size(690, 570);
        // Grid yalnızca sol bölümü kaplar; sağdaki işlem panelinin üzerine taşmaz.
        g.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        g.Width = 690;
        parent.BackColor = Color.FromArgb(243, 246, 250);
        parent.Controls.Add(g);
    }
    TextBox Alan(Control p, string label, int x, int y, int w = 300)
    {
        p.Controls.Add(new Label
        {
            Text = label,
            Location = new Point(x, y),
            AutoSize = true,
            ForeColor = Color.FromArgb(65, 78, 96),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        });
        var t = new TextBox
        {
            Location = new Point(x, y + 22),
            Width = w,
            Height = 30,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(40, 52, 68)
        };
        p.Controls.Add(t); return t;
    }
    Button Btn(Control p, string s, int x, int y, Action a, Color? c = null)
    {
        var b = new Button
        {
            Text = s,
            Location = new Point(x, y),
            Size = new Size(138, 40),
            BackColor = c ?? mavi,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 83, 139);
        b.Click += (sender, e) => { try { a(); } catch (Exception ex) { Hata(ex); } };
        p.Controls.Add(b); return b;
    }
    void Hata(Exception ex) => MessageBox.Show(ex.Message, "İşlem / Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    void KitapSekme()
    {
        var p = Sayfa("Kitaplar"); Grid(gridKitap, p); gridKitap.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = gridKitap.Rows[e.RowIndex]; kitapId = V(r, "KitapID"); kitapAd.Text = S(r, "KitapAdi"); yazar.Text = S(r, "Yazar"); isbn.Text = S(r, "ISBN"); yil.Text = S(r, "YayinYili"); adet.Text = S(r, "ToplamAdet"); kitapKat.SelectedValue = V(r, "KategoriID"); };
        kitapAra = Alan(p, "Kitap / yazar ara", 730, 18); kitapAra.TextChanged += (s, e) => KitaplariYukle();
        kitapAd = Alan(p, "Kitap adı", 730, 78); yazar = Alan(p, "Yazar", 730, 138); isbn = Alan(p, "ISBN", 730, 198); yil = Alan(p, "Yayın yılı", 730, 258); adet = Alan(p, "Toplam adet", 730, 318);
        p.Controls.Add(new Label { Text = "Kategori", Location = new Point(730, 378), AutoSize = true }); kitapKat.Location = new Point(730, 400); kitapKat.Width = 300; p.Controls.Add(kitapKat);
        Btn(p, "Ekle", 730, 450, () => { Db.Calistir("sp_Kitap_Ekle", Db.P("@KitapAdi", kitapAd.Text), Db.P("@Yazar", yazar.Text), Db.P("@ISBN", isbn.Text), Db.P("@KategoriID", kitapKat.SelectedValue), Db.P("@YayinYili", NullableInt(yil.Text)), Db.P("@ToplamAdet", Int(adet.Text))); KitaplariYukle(); TemizKitap(); }, Color.SeaGreen);
        Btn(p, "Güncelle", 875, 450, () => { Sec(kitapId); Db.Calistir("sp_Kitap_Guncelle", Db.P("@KitapID", kitapId), Db.P("@KitapAdi", kitapAd.Text), Db.P("@Yazar", yazar.Text), Db.P("@ISBN", isbn.Text), Db.P("@KategoriID", kitapKat.SelectedValue), Db.P("@YayinYili", NullableInt(yil.Text)), Db.P("@ToplamAdet", Int(adet.Text))); KitaplariYukle(); TemizKitap(); });
        Btn(p, "Sil", 730, 495, () => { Sec(kitapId); if (Onay("Seçili kitap silinsin mi?")) { Db.Calistir("sp_Kitap_Sil", Db.P("@KitapID", kitapId)); KitaplariYukle(); TemizKitap(); } }, Color.Firebrick);
        Btn(p, "Temizle", 875, 495, TemizKitap, Color.Gray);
    }
    void UyeSekme()
    {
        var p = Sayfa("Üyeler"); Grid(gridUye, p); gridUye.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = gridUye.Rows[e.RowIndex]; uyeId = V(r, "UyeID"); uyeAd.Text = S(r, "Ad"); uyeSoyad.Text = S(r, "Soyad"); tel.Text = S(r, "Telefon"); email.Text = S(r, "Email"); };
        uyeAd = Alan(p, "Ad", 730, 45); uyeSoyad = Alan(p, "Soyad", 730, 115); tel = Alan(p, "Telefon", 730, 185); email = Alan(p, "E-posta", 730, 255);
        Btn(p, "Üye Ekle", 730, 325, () => { Db.Calistir("sp_Uye_Ekle", Db.P("@Ad", uyeAd.Text), Db.P("@Soyad", uyeSoyad.Text), Db.P("@Telefon", tel.Text), Db.P("@Email", email.Text)); UyeleriYukle(); TemizUye(); }, Color.SeaGreen);
        Btn(p, "Güncelle", 875, 325, () => { Sec(uyeId); Db.Calistir("sp_Uye_Guncelle", Db.P("@UyeID", uyeId), Db.P("@Ad", uyeAd.Text), Db.P("@Soyad", uyeSoyad.Text), Db.P("@Telefon", tel.Text), Db.P("@Email", email.Text)); UyeleriYukle(); TemizUye(); });
        Btn(p, "Sil", 730, 370, () => { Sec(uyeId); if (Onay("Üye silinsin mi?")) { Db.Calistir("sp_Uye_Sil", Db.P("@UyeID", uyeId)); UyeleriYukle(); TemizUye(); } }, Color.Firebrick);
        Btn(p, "Temizle", 875, 370, TemizUye, Color.Gray);
    }
    void KategoriSekme()
    {
        var p = Sayfa("Kategoriler"); Grid(gridKat, p); gridKat.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = gridKat.Rows[e.RowIndex]; katId = V(r, "KategoriID"); katAd.Text = S(r, "KategoriAdi"); };
        katAd = Alan(p, "Kategori adı", 730, 55);
        Btn(p, "Ekle", 730, 120, () => { Db.Calistir("sp_Kategori_Ekle", Db.P("@KategoriAdi", katAd.Text)); KategorileriYukle(); katAd.Clear(); }, Color.SeaGreen);
        Btn(p, "Güncelle", 875, 120, () => { Sec(katId); Db.Calistir("sp_Kategori_Guncelle", Db.P("@KategoriID", katId), Db.P("@KategoriAdi", katAd.Text)); KategorileriYukle(); });
        Btn(p, "Sil", 730, 165, () => { Sec(katId); if (Onay("Kategori silinsin mi?")) { Db.Calistir("sp_Kategori_Sil", Db.P("@KategoriID", katId)); KategorileriYukle(); } }, Color.Firebrick);
    }
    void OduncSekme()
    {
        var p = Sayfa("Ödünç / İade"); Grid(gridOdunc, p); gridOdunc.CellClick += (s, e) => { if (e.RowIndex >= 0) oduncId = V(gridOdunc.Rows[e.RowIndex], "OduncID"); };
        p.Controls.Add(new Label { Text = "Üye", Location = new Point(730, 45) }); odUye.Location = new Point(730, 68); odUye.Width = 300; p.Controls.Add(odUye);
        p.Controls.Add(new Label { Text = "Kitap", Location = new Point(730, 115) }); odKitap.Location = new Point(730, 138); odKitap.Width = 300; p.Controls.Add(odKitap);
        p.Controls.Add(new Label { Text = "Son teslim tarihi", Location = new Point(730, 185) }); teslim.Location = new Point(730, 208); p.Controls.Add(teslim);
        Btn(p, "Ödünç Ver", 730, 260, () => { Db.Calistir("sp_Odunc_Ekle", Db.P("@UyeID", odUye.SelectedValue), Db.P("@KitapID", odKitap.SelectedValue), Db.P("@SonTeslimTarihi", teslim.Value.Date)); OduncleriYukle(); KitaplariYukle(); }, Color.SeaGreen);
        Btn(p, "İade Al", 875, 260, () => { Sec(oduncId); Db.Calistir("sp_Odunc_Iade", Db.P("@OduncID", oduncId)); OduncleriYukle(); KitaplariYukle(); });
        Btn(p, "Kaydı Sil", 730, 305, () => { Sec(oduncId); if (Onay("Ödünç kaydı silinsin mi?")) { Db.Calistir("sp_Odunc_Sil", Db.P("@OduncID", oduncId)); OduncleriYukle(); KitaplariYukle(); } }, Color.Firebrick);
    }
    void RaporSekme()
    {
        var p = Sayfa("Raporlar"); Grid(gridRapor, p);
        string[] sp = { "sp_Rapor_EnCokOduncAlinanKitaplar", "sp_Rapor_EnAktifUyeler", "sp_Rapor_GecikenKitaplar", "sp_Rapor_MevcutKitaplar", "sp_Rapor_StokHareketleri" };
        string[] labels = { "En çok ödünç alınan kitaplar", "En aktif üyeler", "Geciken kitaplar", "Kitap mevcudu", "Stok hareketleri" };
        for (int i = 0; i < sp.Length; i++) { int ix = i; Btn(p, labels[i], 730, 25 + i * 52, () => gridRapor.DataSource = Db.Tablo(sp[ix])); }
    }
    void KitaplariYukle() { var q = kitapAra.Text.Trim(); gridKitap.DataSource = q == "" ? Db.Tablo("sp_Kitap_Listele") : Db.Tablo("sp_Kitap_Ara", Db.P("@Aranan", q)); if (gridKitap.Columns.Contains("KategoriID")) gridKitap.Columns["KategoriID"].Visible = false; }
    void UyeleriYukle() { gridUye.DataSource = Db.Tablo("sp_Uye_Listele"); }
    void KategorileriYukle() { gridKat.DataSource = Db.Tablo("sp_Kategori_Listele"); kitapKat.DisplayMember = "KategoriAdi"; kitapKat.ValueMember = "KategoriID"; kitapKat.DataSource = Db.Tablo("sp_Kategori_Listele"); }
    void OduncleriYukle() { gridOdunc.DataSource = Db.Tablo("sp_Odunc_Listele"); odUye.DisplayMember = "AdSoyad"; odUye.ValueMember = "UyeID"; odUye.DataSource = Db.Tablo("sp_Uye_Listele"); odKitap.DisplayMember = "KitapAdi"; odKitap.ValueMember = "KitapID"; odKitap.DataSource = Db.Tablo("sp_Kitap_Listele"); }
    void TemizKitap() { kitapId = 0; kitapAd.Clear(); yazar.Clear(); isbn.Clear(); yil.Clear(); adet.Clear(); }
    void TemizUye() { uyeId = 0; uyeAd.Clear(); uyeSoyad.Clear(); tel.Clear(); email.Clear(); }
    static int Int(string s) => int.TryParse(s, out int n) ? n : 0;
    static object NullableInt(string s) => int.TryParse(s, out int n) ? n : DBNull.Value;
    static int V(DataGridViewRow r, string c) => Convert.ToInt32(r.Cells[c].Value);
    static string S(DataGridViewRow r, string c) => Convert.ToString(r.Cells[c].Value) ?? "";
    static void Sec(int id) { if (id <= 0) throw new Exception("Önce tablodan bir kayıt seçin."); }

    private void InitializeComponent()
    {

    }

    static bool Onay(string m) => MessageBox.Show(m, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
