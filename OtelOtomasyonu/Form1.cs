using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtelOtomasyonu.Forms;
using OtelOtomasyonu.Services;

namespace OtelOtomasyonu
{
    public partial class Form1 : XtraForm
    {
        private readonly OtelServisi _otelServisi = new();
        private TextEdit _txtKullaniciAdi = null!;
        private TextEdit _txtSifre = null!;

        private readonly Color _lacivert = Color.FromArgb(20, 33, 61);
        private readonly Color _bordo = Color.FromArgb(128, 24, 48);
        private readonly Color _altin = Color.FromArgb(198, 156, 109);

        public Form1()
        {
            InitializeComponent();
            GirisArayuzunuOlustur();
        }

        private void GirisArayuzunuOlustur()
        {
            Text = "Otel Otomasyonu - Personel Girişi";
            Size = new Size(800, 470);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            
            var pnlSol = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 310,
                BorderStyle = BorderStyles.NoBorder
            };
            pnlSol.Appearance.BackColor = _lacivert;
            pnlSol.Appearance.Options.UseBackColor = true;

            
            var pnlBordoSerit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = _bordo
            };

            var lblRozet = new LabelControl
            {
                Text = "★  RESEPSİYON PANELİ",
                Location = new Point(36, 95),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(240, 22)
            };
            lblRozet.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblRozet.Appearance.ForeColor = _altin;

            var lblMarka = new LabelControl
            {
                Text = "OTEL\nOTOMASYONU",
                Location = new Point(36, 125),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(240, 82)
            };
            lblMarka.Appearance.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            lblMarka.Appearance.ForeColor = Color.White;

            var pnlCizgi = new Panel
            {
                Location = new Point(36, 218),
                Size = new Size(65, 3),
                BackColor = _bordo
            };

            var lblAlt = new LabelControl
            {
                Text = "Oda, Müşteri, Rezervasyon\nve Akıllı Asistan Yönetimi",
                Location = new Point(36, 236),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(240, 48)
            };
            lblAlt.Appearance.Font = new Font("Segoe UI", 9.5f);
            lblAlt.Appearance.ForeColor = Color.FromArgb(195, 206, 224);

            var lblDemoBilgi = new LabelControl
            {
                Text = "Demo Giriş: admin  /  1234",
                Location = new Point(36, 378),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(240, 22)
            };
            lblDemoBilgi.Appearance.Font = new Font("Segoe UI", 8.5f);
            lblDemoBilgi.Appearance.ForeColor = Color.FromArgb(150, 165, 190);

            pnlSol.Controls.AddRange(new Control[]
            {
                pnlBordoSerit, lblRozet, lblMarka, pnlCizgi, lblAlt, lblDemoBilgi
            });

            
            var pnlSag = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder
            };
            pnlSag.Appearance.BackColor = Color.FromArgb(250, 248, 245);
            pnlSag.Appearance.Options.UseBackColor = true;

            
            var pnlUstCizgi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = _bordo
            };

            var lblGirisBaslik = new LabelControl
            {
                Text = "Hoş Geldiniz",
                Location = new Point(60, 62),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(350, 36)
            };
            lblGirisBaslik.Appearance.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblGirisBaslik.Appearance.ForeColor = _lacivert;

            var lblAltBaslik = new LabelControl
            {
                Text = "Devam etmek için personel bilgilerinizi girin",
                Location = new Point(60, 98),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(350, 22)
            };
            lblAltBaslik.Appearance.Font = new Font("Segoe UI", 9.5f);
            lblAltBaslik.Appearance.ForeColor = Color.FromArgb(115, 120, 130);

            var lblKul = new LabelControl { Text = "Kullanıcı Adı", Location = new Point(60, 145) };
            lblKul.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblKul.Appearance.ForeColor = _lacivert;

            _txtKullaniciAdi = new TextEdit
            {
                Location = new Point(60, 168),
                Size = new Size(350, 34)
            };
            _txtKullaniciAdi.Properties.NullValuePrompt = "Kullanıcı adınızı yazın (örn: admin)";
            _txtKullaniciAdi.Font = new Font("Segoe UI", 10.5f);

            var lblSif = new LabelControl { Text = "Şifre", Location = new Point(60, 218) };
            lblSif.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblSif.Appearance.ForeColor = _lacivert;

            _txtSifre = new TextEdit
            {
                Location = new Point(60, 241),
                Size = new Size(350, 34)
            };
            _txtSifre.Properties.NullValuePrompt = "Şifrenizi yazın";
            _txtSifre.Properties.UseSystemPasswordChar = true;
            _txtSifre.Font = new Font("Segoe UI", 10.5f);

            var chkGoster = new CheckEdit
            {
                Text = "Şifreyi göster",
                Location = new Point(60, 284),
                Size = new Size(150, 24)
            };
            chkGoster.CheckedChanged += (s, e) =>
            {
                _txtSifre.Properties.UseSystemPasswordChar = !chkGoster.Checked;
            };

            var btnGiris = new SimpleButton
            {
                Text = "Sisteme Giriş Yap",
                Location = new Point(60, 326),
                Size = new Size(350, 44)
            };
            btnGiris.LookAndFeel.UseDefaultLookAndFeel = false;
            btnGiris.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnGiris.Appearance.BackColor = _bordo;
            btnGiris.Appearance.ForeColor = Color.White;
            btnGiris.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGiris.Appearance.Options.UseBackColor = true;
            btnGiris.Appearance.Options.UseForeColor = true;
            btnGiris.Click += BtnGiris_Click;

            AcceptButton = btnGiris;

            pnlSag.Controls.AddRange(new Control[]
            {
                pnlUstCizgi, lblGirisBaslik, lblAltBaslik, lblKul, _txtKullaniciAdi,
                lblSif, _txtSifre, chkGoster, btnGiris
            });

            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(_txtSifre.Text))
            {
                XtraMessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var kullanici = _otelServisi.GirisYap(_txtKullaniciAdi.Text, _txtSifre.Text);
                if (kullanici == null)
                {
                    XtraMessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Hide();
                var anaSayfa = new FrmAnaSayfa(kullanici);
                anaSayfa.FormClosed += (s, args) => Close();
                anaSayfa.Show();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Giriş sırasında bir hata oluştu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}