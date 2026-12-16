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
    public class UcMusteriler : XtraUserControl
    {
        private readonly GenericRepository<Musteri> _musteriRepo = new();
        private readonly Color _lacivert = Color.FromArgb(20, 33, 61);
        private readonly Color _bordo = Color.FromArgb(128, 24, 48);

        private GridControl _grid = null!;
        private GridView _view = null!;
        private TextEdit _txtAdSoyad = null!;
        private TextEdit _txtTc = null!;
        private TextEdit _txtTelefon = null!;
        private TextEdit _txtEmail = null!;
        private TextEdit _txtNotlar = null!;
        private int? _seciliMusteriId = null;

        public UcMusteriler()
        {
            ArayuzuOlustur();
            MusterileriYukle();
        }

        private void ArayuzuOlustur()
        {
            var pnlForm = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 168,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(16)
            };
            pnlForm.Appearance.BackColor = Color.White;
            pnlForm.Appearance.Options.UseBackColor = true;

            _txtAdSoyad = KutuEkle(pnlForm, "Ad Soyad", 18, 14, 190);
            _txtTc = KutuEkle(pnlForm, "TC Kimlik No (11 Hane)", 222, 14, 150);
            _txtTelefon = KutuEkle(pnlForm, "Telefon", 386, 14, 140);
            _txtEmail = KutuEkle(pnlForm, "E-posta", 540, 14, 180);
            _txtNotlar = KutuEkle(pnlForm, "Müşteri Notları", 18, 72, 702);

            var btnEkle = ButonOlustur("Yeni Müşteri Ekle", 18, 118, 145, _bordo);
            var btnGuncelle = ButonOlustur("Güncelle", 173, 118, 110, _lacivert);
            var btnSil = ButonOlustur("Sil", 293, 118, 90, Color.FromArgb(165, 42, 42));
            var btnTemizle = ButonOlustur("Temizle", 393, 118, 95, Color.FromArgb(110, 115, 125));

            btnEkle.Click += (s, e) => MusteriEkle();
            btnGuncelle.Click += (s, e) => MusteriGuncelle();
            btnSil.Click += (s, e) => MusteriSil();
            btnTemizle.Click += (s, e) => FormuTemizle();

            pnlForm.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

            var pnlBosluk = new Panel { Dock = DockStyle.Top, Height = 14 };

            _grid = new GridControl { Dock = DockStyle.Fill };
            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowIndicator = false;
            _view.OptionsView.EnableAppearanceEvenRow = true;
            _view.RowHeight = 32;
            _view.OptionsFind.AlwaysVisible = true;
            _view.OptionsFind.FindNullPrompt = "Müşteri adı, TC veya telefon ara...";
            _view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 245, 247);
            _view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _view.Appearance.HeaderPanel.ForeColor = _lacivert;
            _view.RowClick += (s, e) => SeciliMusteriyiFormaDoldur();

            Controls.Add(_grid);
            Controls.Add(pnlBosluk);
            Controls.Add(pnlForm);
        }

        private TextEdit KutuEkle(Control parent, string etiket, int x, int y, int genislik)
        {
            var lbl = new LabelControl { Text = etiket, Location = new Point(x, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.Appearance.ForeColor = _lacivert;

            var txt = new TextEdit { Location = new Point(x, y + 19), Size = new Size(genislik, 28) };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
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

        private void MusterileriYukle()
        {
            try
            {
                _grid.DataSource = _musteriRepo.TumunuGetir().OrderByDescending(m => m.Id).ToList();
                if (_view.Columns["Rezervasyonlar"] != null) _view.Columns["Rezervasyonlar"].Visible = false;
                if (_view.Columns["OlusturmaTarihi"] != null) _view.Columns["OlusturmaTarihi"].Visible = false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Müşteriler yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeciliMusteriyiFormaDoldur()
        {
            if (_view.GetFocusedRow() is Musteri secili)
            {
                _seciliMusteriId = secili.Id;
                _txtAdSoyad.Text = secili.AdSoyad;
                _txtTc.Text = secili.TcKimlikNo;
                _txtTelefon.Text = secili.Telefon;
                _txtEmail.Text = secili.Email;
                _txtNotlar.Text = secili.Notlar;
            }
        }

        private void MusteriEkle()
        {
            if (string.IsNullOrWhiteSpace(_txtAdSoyad.Text) || string.IsNullOrWhiteSpace(_txtTelefon.Text))
            {
                XtraMessageBox.Show("Ad Soyad ve Telefon alanları zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var yeni = new Musteri
                {
                    AdSoyad = _txtAdSoyad.Text.Trim(),
                    TcKimlikNo = _txtTc.Text,
                    Telefon = _txtTelefon.Text.Trim(),
                    Email = _txtEmail.Text.Trim(),
                    Notlar = _txtNotlar.Text.Trim()
                };

                _musteriRepo.Ekle(yeni);
                MusterileriYukle();
                FormuTemizle();
                XtraMessageBox.Show("Müşteri kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MusteriGuncelle()
        {
            if (_seciliMusteriId == null)
            {
                XtraMessageBox.Show("Lütfen listeden güncellenecek müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var musteri = _musteriRepo.IdIleGetir(_seciliMusteriId.Value);
                if (musteri == null) return;

                musteri.AdSoyad = _txtAdSoyad.Text.Trim();
                musteri.TcKimlikNo = _txtTc.Text;
                musteri.Telefon = _txtTelefon.Text.Trim();
                musteri.Email = _txtEmail.Text.Trim();
                musteri.Notlar = _txtNotlar.Text.Trim();

                _musteriRepo.Guncelle(musteri);
                MusterileriYukle();
                FormuTemizle();
                XtraMessageBox.Show("Müşteri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MusteriSil()
        {
            if (_seciliMusteriId == null)
            {
                XtraMessageBox.Show("Lütfen silinecek müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili müşteriyi silmek istiyor musunuz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _musteriRepo.Sil(_seciliMusteriId.Value);
                MusterileriYukle();
                FormuTemizle();
            }
            catch (Exception)
            {
                XtraMessageBox.Show("Bu müşteriye ait rezervasyon kaydı bulunduğu için silinemez.", "Silinemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormuTemizle()
        {
            _seciliMusteriId = null;
            _txtAdSoyad.Text = "";
            _txtTc.Text = "";
            _txtTelefon.Text = "";
            _txtEmail.Text = "";
            _txtNotlar.Text = "";
        }
    }
}
