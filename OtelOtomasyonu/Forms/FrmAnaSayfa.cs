using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OtelOtomasyonu.Models;
using OtelOtomasyonu.Services;

namespace OtelOtomasyonu.Forms
{
    public class FrmAnaSayfa : XtraForm
    {
        private readonly Kullanici _aktifKullanici;
        private readonly OtelServisi _otelServisi = new();

        private readonly Color _lacivert = Color.FromArgb(20, 33, 61);
        private readonly Color _lacivertButon = Color.FromArgb(30, 48, 86);
        private readonly Color _bordo = Color.FromArgb(128, 24, 48);
        private readonly Color _altin = Color.FromArgb(198, 156, 109);
        private readonly Color _kremZemin = Color.FromArgb(247, 245, 242);

        private PanelControl _pnlIcerik = null!;
        private LabelControl _lblBaslik = null!;
        private readonly List<SimpleButton> _menuButonlari = new();

        public FrmAnaSayfa(Kullanici kullanici)
        {
            _aktifKullanici = kullanici;
            ArayuzuOlustur();
            AnaSayfaOzetiniGoster();
        }

        private void ArayuzuOlustur()
        {
            Text = "SeMeDi Otel - Yönetim Sistemi";
            Size = new Size(1160, 700);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;

            
            var pnlSol = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 240,
                BorderStyle = BorderStyles.NoBorder
            };
            pnlSol.Appearance.BackColor = _lacivert;
            pnlSol.Appearance.Options.UseBackColor = true;

            
            var pnlLogo = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 115,
                BorderStyle = BorderStyles.NoBorder
            };
            pnlLogo.Appearance.BackColor = _bordo;
            pnlLogo.Appearance.Options.UseBackColor = true;

            var lblLogo = new LabelControl
            {
                Text = "★ SeMeDi OTEL",
                Location = new Point(20, 22),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(200, 28)
            };
            lblLogo.Appearance.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblLogo.Appearance.ForeColor = Color.White;

            var lblKullanici = new LabelControl
            {
                Text = $"{_aktifKullanici.AdSoyad}\nRol: {_aktifKullanici.Rol}",
                Location = new Point(20, 56),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(200, 40)
            };
            lblKullanici.Appearance.Font = new Font("Segoe UI", 9);
            lblKullanici.Appearance.ForeColor = Color.FromArgb(245, 225, 225);

            var pnlAltinCizgi = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 3,
                BackColor = _altin
            };

            pnlLogo.Controls.AddRange(new Control[] { lblLogo, lblKullanici, pnlAltinCizgi });
            pnlSol.Controls.Add(pnlLogo);

            
            var btnAnaSayfa = MenuButonuOlustur("🏠  Ana Sayfa (Özet)", 135);
            var btnOdalar = MenuButonuOlustur("🛏️  Oda Yönetimi", 185);
            var btnMusteriler = MenuButonuOlustur("👥  Müşteriler", 235);
            var btnRezervasyon = MenuButonuOlustur("📅  Rezervasyonlar", 285);
            var btnYapayZeka = MenuButonuOlustur("🤖  Yapay Zeka Asistanı", 335);

            var btnCikis = MenuButonuOlustur("🚪  Oturumu Kapat", 595, cikisMi: true);
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnAnaSayfa.Click += (s, e) => { AktifButonuIsaretle(btnAnaSayfa); AnaSayfaOzetiniGoster(); };
            btnOdalar.Click += (s, e) =>
            {
                AktifButonuIsaretle(btnOdalar);
                _lblBaslik.Text = "Oda Yönetimi";
                _pnlIcerik.Controls.Clear();
                _pnlIcerik.Controls.Add(new UcOdalar { Dock = DockStyle.Fill });
            };
            btnMusteriler.Click += (s, e) =>
            {
                AktifButonuIsaretle(btnMusteriler);
                _lblBaslik.Text = "Müşteri Yönetimi";
                _pnlIcerik.Controls.Clear();
                _pnlIcerik.Controls.Add(new UcMusteriler { Dock = DockStyle.Fill });
            };
            btnRezervasyon.Click += (s, e) =>
            {
                AktifButonuIsaretle(btnRezervasyon);
                _lblBaslik.Text = "Rezervasyon İşlemleri";
                _pnlIcerik.Controls.Clear();
                _pnlIcerik.Controls.Add(new UcRezervasyonlar { Dock = DockStyle.Fill });
            };
            btnYapayZeka.Click += (s, e) =>
            {
                AktifButonuIsaretle(btnYapayZeka);
                _lblBaslik.Text = "Yapay Zeka Resepsiyon Asistanı";
                _pnlIcerik.Controls.Clear();
                _pnlIcerik.Controls.Add(new UcYapayZeka { Dock = DockStyle.Fill });
            };
            btnCikis.Click += (s, e) => Close();

            pnlSol.Controls.AddRange(new Control[]
            {
                btnAnaSayfa, btnOdalar, btnMusteriler, btnRezervasyon, btnYapayZeka, btnCikis
            });

            AktifButonuIsaretle(btnAnaSayfa);

            
            var pnlUst = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 64,
                BorderStyle = BorderStyles.NoBorder
            };
            pnlUst.Appearance.BackColor = Color.White;
            pnlUst.Appearance.Options.UseBackColor = true;

            _lblBaslik = new LabelControl
            {
                Text = "Ana Sayfa - Genel Durum",
                Location = new Point(26, 18),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(480, 30)
            };
            _lblBaslik.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            _lblBaslik.Appearance.ForeColor = _lacivert;

            var lblTarih = new LabelControl
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd"),
                Dock = DockStyle.Right,
                Padding = new Padding(0, 0, 26, 0),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(260, 64)
            };
            lblTarih.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblTarih.Appearance.ForeColor = _bordo;
            lblTarih.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lblTarih.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            var pnlUstAltCizgi = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 2,
                BackColor = Color.FromArgb(228, 223, 220)
            };

            pnlUst.Controls.AddRange(new Control[] { _lblBaslik, lblTarih, pnlUstAltCizgi });

            
            _pnlIcerik = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(26)
            };
            _pnlIcerik.Appearance.BackColor = _kremZemin;
            _pnlIcerik.Appearance.Options.UseBackColor = true;

            Controls.Add(_pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(pnlSol);
        }

        private SimpleButton MenuButonuOlustur(string yazi, int top, bool cikisMi = false)
        {
            var btn = new SimpleButton
            {
                Text = yazi,
                Location = new Point(14, top),
                Size = new Size(212, 42)
            };
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btn.Appearance.BackColor = cikisMi ? Color.FromArgb(85, 25, 40) : _lacivertButon;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;

            if (!cikisMi)
                _menuButonlari.Add(btn);

            return btn;
        }

        private void AktifButonuIsaretle(SimpleButton seciliBtn)
        {
            foreach (var btn in _menuButonlari)
            {
                bool aktif = btn == seciliBtn;
                btn.Appearance.BackColor = aktif ? _bordo : _lacivertButon;
                btn.Appearance.Font = new Font("Segoe UI", 10, aktif ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void AnaSayfaOzetiniGoster()
        {
            _lblBaslik.Text = "Ana Sayfa - Genel Durum";
            _pnlIcerik.Controls.Clear();

            try
            {
                var ozet = _otelServisi.OdaDurumOzetiGetir();
                double dolulukOrani = ozet["Toplam"] == 0 ? 0 : (ozet["Dolu"] * 100.0 / ozet["Toplam"]);

                var pnlKartlar = new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 122,
                    WrapContents = false
                };

                pnlKartlar.Controls.Add(KartOlustur("Toplam Oda", ozet["Toplam"].ToString(), "Oteldeki tüm odalar", _lacivert));
                pnlKartlar.Controls.Add(KartOlustur("Boş Odalar", ozet["Boş"].ToString(), "Girişe hazır", Color.FromArgb(32, 118, 82)));
                pnlKartlar.Controls.Add(KartOlustur("Dolu Odalar", ozet["Dolu"].ToString(), $"Doluluk oranı: %{dolulukOrani:0}", _bordo));
                pnlKartlar.Controls.Add(KartOlustur("Temizlikte", ozet["Temizlikte"].ToString(), "Hazırlanıyor", _altin));

                var lblTablo = new LabelControl
                {
                    Text = "Son Rezervasyonlar",
                    Dock = DockStyle.Top,
                    Height = 36
                };
                lblTablo.Appearance.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
                lblTablo.Appearance.ForeColor = _lacivert;

                var grid = new GridControl { Dock = DockStyle.Fill };
                var view = new GridView(grid);
                grid.MainView = view;
                view.OptionsBehavior.Editable = false;
                view.OptionsView.ShowGroupPanel = false;
                view.OptionsView.ShowIndicator = false;
                view.OptionsView.EnableAppearanceEvenRow = true;
                view.RowHeight = 34;
                view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 245, 247);
                view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                view.Appearance.HeaderPanel.ForeColor = _lacivert;

                var tumRezervasyonlar = _otelServisi.RezervasyonlariGetir();
                decimal toplamCiro = tumRezervasyonlar.Where(r => r.Durum != "İptal").Sum(r => r.ToplamUcret);
                lblTablo.Text = $"Son Rezervasyonlar   |   Toplam Gelir: {toplamCiro:N0} TL";
                
                var liste = _otelServisi.RezervasyonlariGetir()
                    .Select(r => new
                    {
                        No = r.Id,
                        Oda = r.Oda != null ? r.Oda.OdaNo : "-",
                        Musteri = r.Musteri != null ? r.Musteri.AdSoyad : "-",
                        Giris = r.GirisTarihi.ToString("dd.MM.yyyy"),
                        Cikis = r.CikisTarihi.ToString("dd.MM.yyyy"),
                        Ucret = r.ToplamUcret.ToString("N0") + " TL",
                        Durum = r.Durum
                    })
                    .ToList();

                grid.DataSource = liste;

                _pnlIcerik.Controls.Add(grid);
                _pnlIcerik.Controls.Add(lblTablo);
                _pnlIcerik.Controls.Add(pnlKartlar);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Özet yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private PanelControl KartOlustur(string baslik, string deger, string altNot, Color vurguRengi)
        {
            var kart = new PanelControl
            {
                Size = new Size(204, 102),
                Margin = new Padding(0, 0, 16, 0),
                BorderStyle = BorderStyles.NoBorder
            };
            kart.Appearance.BackColor = Color.White;
            kart.Appearance.Options.UseBackColor = true;

            var serit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = vurguRengi
            };

            var lblBaslik = new LabelControl
            {
                Text = baslik,
                Location = new Point(18, 12),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(175, 20)
            };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblBaslik.Appearance.ForeColor = Color.FromArgb(100, 105, 115);

            var lblDeger = new LabelControl
            {
                Text = deger,
                Location = new Point(18, 34),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(175, 40)
            };
            lblDeger.Appearance.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblDeger.Appearance.ForeColor = vurguRengi;

            var lblAlt = new LabelControl
            {
                Text = altNot,
                Location = new Point(18, 76),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(175, 18)
            };
            lblAlt.Appearance.Font = new Font("Segoe UI", 8.5f);
            lblAlt.Appearance.ForeColor = Color.FromArgb(140, 145, 155);

            kart.Controls.AddRange(new Control[] { serit, lblBaslik, lblDeger, lblAlt });
            return kart;
        }
    }
}