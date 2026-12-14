using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtelOtomasyonu.Services;

namespace OtelOtomasyonu.Forms
{
    public class UcYapayZeka : XtraUserControl
    {
        private readonly YapayZekaServisi _aiServisi = new();
        private readonly Color _lacivert = Color.FromArgb(20, 33, 61);
        private readonly Color _bordo = Color.FromArgb(128, 24, 48);

        private TextEdit _txtApiKey = null!;
        private MemoEdit _txtIstek = null!;
        private MemoEdit _txtSonuc = null!;
        private SimpleButton _btnOner = null!;
        private SimpleButton _btnOzetle = null!;

        public UcYapayZeka()
        {
            ArayuzuOlustur();
            _txtApiKey.Text = _aiServisi.ApiAnahtariGetir();
        }

        private void ArayuzuOlustur()
        {
            
            var pnlApi = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 76,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(16)
            };
            pnlApi.Appearance.BackColor = Color.White;
            pnlApi.Appearance.Options.UseBackColor = true;

            var lblApi = new LabelControl
            {
                Text = "Google Gemini API Anahtarı (Ücretsiz: aistudio.google.com — sadece bu bilgisayarda saklanır)",
                Location = new Point(18, 10)
            };
            lblApi.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblApi.Appearance.ForeColor = _lacivert;

            _txtApiKey = new TextEdit { Location = new Point(18, 32), Size = new Size(470, 28) };
            _txtApiKey.Properties.UseSystemPasswordChar = true;
            _txtApiKey.Properties.NullValuePrompt = "AIza... ile başlayan anahtarınızı buraya yapıştırın";

            var btnKaydet = ButonOlustur("Anahtarı Kaydet", 500, 30, 140, _lacivert);
            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtApiKey.Text))
                {
                    XtraMessageBox.Show("Lütfen geçerli bir API anahtarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _aiServisi.ApiAnahtariKaydet(_txtApiKey.Text);
                XtraMessageBox.Show("API anahtarı güvenli şekilde yerel olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            pnlApi.Controls.AddRange(new Control[] { lblApi, _txtApiKey, btnKaydet });

            var pnlBosluk1 = new Panel { Dock = DockStyle.Top, Height = 12 };

            
            var pnlTalep = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 155,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(16)
            };
            pnlTalep.Appearance.BackColor = Color.White;
            pnlTalep.Appearance.Options.UseBackColor = true;

            var lblTalep = new LabelControl
            {
                Text = "Müşteri İsteği / Resepsiyon Sorusu",
                Location = new Point(18, 12)
            };
            lblTalep.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblTalep.Appearance.ForeColor = _lacivert;

            _txtIstek = new MemoEdit
            {
                Location = new Point(18, 36),
                Size = new Size(760, 62),
                Text = "2 yetişkin 1 çocuk müşteri geldi. Sessiz ve manzaralı bir oda istiyorlar, bütçeleri gecelik 3500 TL civarı. Hangi odayı önerirsin?"
            };
            _txtIstek.Font = new Font("Segoe UI", 10);

            _btnOner = ButonOlustur("🤖  Boş Odalardan Öner", 18, 108, 210, _bordo);
            _btnOzetle = ButonOlustur("📊  Müşteri Yorumlarını Özetle", 240, 108, 240, _lacivert);

            _btnOner.Click += async (s, e) => await OdaOnerisiGetirAsync();
            _btnOzetle.Click += async (s, e) => await YorumOzetiGetirAsync();

            pnlTalep.Controls.AddRange(new Control[] { lblTalep, _txtIstek, _btnOner, _btnOzetle });

            var pnlBosluk2 = new Panel { Dock = DockStyle.Top, Height = 12 };

            
            var pnlSonuc = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(16)
            };
            pnlSonuc.Appearance.BackColor = Color.White;
            pnlSonuc.Appearance.Options.UseBackColor = true;

            var lblSonuc = new LabelControl
            {
                Text = "Yapay Zeka Yanıtı",
                Dock = DockStyle.Top,
                Height = 28
            };
            lblSonuc.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSonuc.Appearance.ForeColor = _bordo;

            _txtSonuc = new MemoEdit { Dock = DockStyle.Fill };
            _txtSonuc.Properties.ReadOnly = true;
            _txtSonuc.Font = new Font("Segoe UI", 10.5f);
            _txtSonuc.Text = "Yukarıdan müşteri talebini yazıp 'Boş Odalardan Öner' butonuna veya mevcut yorumları görmek için 'Müşteri Yorumlarını Özetle' butonuna basabilirsiniz.";

            pnlSonuc.Controls.Add(_txtSonuc);
            pnlSonuc.Controls.Add(lblSonuc);

            Controls.Add(pnlSonuc);
            Controls.Add(pnlBosluk2);
            Controls.Add(pnlTalep);
            Controls.Add(pnlBosluk1);
            Controls.Add(pnlApi);
        }

        private SimpleButton ButonOlustur(string yazi, int x, int y, int genislik, Color renk)
        {
            var btn = new SimpleButton { Text = yazi, Location = new Point(x, y), Size = new Size(genislik, 34) };
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btn.Appearance.BackColor = renk;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            return btn;
        }

        private async Task OdaOnerisiGetirAsync()
        {
            if (string.IsNullOrWhiteSpace(_txtIstek.Text))
            {
                XtraMessageBox.Show("Lütfen müşteri talebini yazın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await IstekCalistirAsync(() => _aiServisi.OdaOnerisiAlAsync(_txtIstek.Text));
        }

        private async Task YorumOzetiGetirAsync()
        {
            await IstekCalistirAsync(() => _aiServisi.YorumlariOzetleAsync());
        }

        private async Task IstekCalistirAsync(Func<Task<string>> islem)
        {
            _btnOner.Enabled = false;
            _btnOzetle.Enabled = false;
            _txtSonuc.Text = "Yapay zeka veritabanını inceliyor ve yanıt hazırlıyor, lütfen bekleyin...";

            try
            {
                _txtSonuc.Text = await islem();
            }
            catch (Exception ex)
            {
                _txtSonuc.Text = $"Hata: {ex.Message}";
                XtraMessageBox.Show(ex.Message, "Yapay Zeka Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _btnOner.Enabled = true;
                _btnOzetle.Enabled = true;
            }
        }
    }
}
