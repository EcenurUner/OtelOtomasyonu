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
    public class UcRezervasyonlar : XtraUserControl
    {
        private readonly OtelServisi _otelServisi = new();
        private readonly GenericRepository<Oda> _odaRepo = new();
        private readonly GenericRepository<Musteri> _musteriRepo = new();

        private readonly Color _lacivert = Color.FromArgb(20, 33, 61);
        private readonly Color _bordo = Color.FromArgb(128, 24, 48);

        private GridControl _grid = null!;
        private GridView _view = null!;
        private ComboBoxEdit _cmbMusteri = null!;
        private ComboBoxEdit _cmbBosOda = null!;
        private DateEdit _dtGiris = null!;
        private DateEdit _dtCikis = null!;
        private LabelControl _lblTahminiUcret = null!;
        private TextEdit _txtYorum = null!;

        private List<Musteri> _musteriListesi = new();
        private List<Oda> _bosOdaListesi = new();

        public UcRezervasyonlar()
        {
            ArayuzuOlustur();
            VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            var pnlForm = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 185,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(16)
            };
            pnlForm.Appearance.BackColor = Color.White;
            pnlForm.Appearance.Options.UseBackColor = true;

            _cmbMusteri = ComboEkle(pnlForm, "Müşteri Seçin", 18, 12, 220);
            _cmbBosOda = ComboEkle(pnlForm, "Boş Oda Seçin", 252, 12, 250);
            _dtGiris = TarihEkle(pnlForm, "Giriş Tarihi", 516, 12, 125, DateTime.Today);
            _dtCikis = TarihEkle(pnlForm, "Çıkış Tarihi", 655, 12, 125, DateTime.Today.AddDays(1));

            _cmbBosOda.SelectedIndexChanged += (s, e) => TahminiUcretiHesapla();
            _dtGiris.EditValueChanged += (s, e) => TahminiUcretiHesapla();
            _dtCikis.EditValueChanged += (s, e) => TahminiUcretiHesapla();

            _lblTahminiUcret = new LabelControl
            {
                Text = "Toplam: 0 TL",
                Location = new Point(18, 72),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(220, 28)
            };
            _lblTahminiUcret.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            _lblTahminiUcret.Appearance.ForeColor = _bordo;
            pnlForm.Controls.Add(_lblTahminiUcret);

            var lblYorum = new LabelControl { Text = "Çıkışta Müşteri Yorumu (Opsiyonel - Check-out için)", Location = new Point(252, 68) };
            lblYorum.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblYorum.Appearance.ForeColor = _lacivert;
            _txtYorum = new TextEdit { Location = new Point(252, 87), Size = new Size(528, 28) };
            pnlForm.Controls.Add(lblYorum);
            pnlForm.Controls.Add(_txtYorum);

            var btnOlustur = ButonOlustur("Rezervasyon Oluştur", 18, 130, 160, _bordo);
            var btnCheckout = ButonOlustur("Çıkış Yap (Check-out)", 188, 130, 160, _lacivert);
            var btnIptal = ButonOlustur("İptal Et", 358, 130, 90, Color.FromArgb(165, 42, 42));
            var btnExcel = ButonOlustur("Excel'e Aktar", 520, 130, 125, Color.FromArgb(32, 118, 82));
            var btnPdf = ButonOlustur("PDF'e Aktar", 655, 130, 125, Color.FromArgb(90, 45, 70));

            btnOlustur.Click += (s, e) => RezervasyonKaydet();
            btnCheckout.Click += (s, e) => DurumDegistir("Tamamlandı");
            btnIptal.Click += (s, e) => DurumDegistir("İptal");
            btnExcel.Click += (s, e) => ExceleAktar();
            btnPdf.Click += (s, e) => PdfeAktar();

            pnlForm.Controls.AddRange(new Control[] { btnOlustur, btnCheckout, btnIptal, btnExcel, btnPdf });

            var pnlBosluk = new Panel { Dock = DockStyle.Top, Height = 14 };

            _grid = new GridControl { Dock = DockStyle.Fill };
            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowIndicator = false;
            _view.OptionsView.EnableAppearanceEvenRow = true;
            _view.OptionsFind.AlwaysVisible = true;
            _view.OptionsFind.FindNullPrompt = "Müşteri, oda veya durum ara...";
            _view.RowHeight = 32;
            _view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 245, 247);
            _view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _view.Appearance.HeaderPanel.ForeColor = _lacivert;

            Controls.Add(_grid);
            Controls.Add(pnlBosluk);
            Controls.Add(pnlForm);
        }

        private ComboBoxEdit ComboEkle(Control parent, string etiket, int x, int y, int genislik)
        {
            var lbl = new LabelControl { Text = etiket, Location = new Point(x, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.Appearance.ForeColor = _lacivert;

            var cmb = new ComboBoxEdit { Location = new Point(x, y + 19), Size = new Size(genislik, 28) };
            cmb.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            parent.Controls.Add(lbl);
            parent.Controls.Add(cmb);
            return cmb;
        }

        private DateEdit TarihEkle(Control parent, string etiket, int x, int y, int genislik, DateTime varsayilan)
        {
            var lbl = new LabelControl { Text = etiket, Location = new Point(x, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.Appearance.ForeColor = _lacivert;

            var dt = new DateEdit { Location = new Point(x, y + 19), Size = new Size(genislik, 28), EditValue = varsayilan };
            parent.Controls.Add(lbl);
            parent.Controls.Add(dt);
            return dt;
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

        private void VerileriYukle()
        {
            try
            {
                _musteriListesi = _musteriRepo.TumunuGetir().OrderBy(m => m.AdSoyad).ToList();
                _cmbMusteri.Properties.Items.Clear();
                foreach (var m in _musteriListesi)
                    _cmbMusteri.Properties.Items.Add($"{m.AdSoyad} ({m.TcKimlikNo})");
                if (_musteriListesi.Count > 0) _cmbMusteri.SelectedIndex = 0;

                _bosOdaListesi = _odaRepo.TumunuGetir().Where(o => o.Durum == "Boş").OrderBy(o => o.OdaNo).ToList();
                _cmbBosOda.Properties.Items.Clear();
                foreach (var o in _bosOdaListesi)
                    _cmbBosOda.Properties.Items.Add($"Oda {o.OdaNo} - {o.OdaTipi} ({o.GecelikFiyat:N0} TL)");
                if (_bosOdaListesi.Count > 0) _cmbBosOda.SelectedIndex = 0;

                _grid.DataSource = _otelServisi.RezervasyonlariGetir()
                    .Select(r => new
                    {
                        r.Id,
                        Oda = r.Oda != null ? r.Oda.OdaNo : "-",
                        Musteri = r.Musteri != null ? r.Musteri.AdSoyad : "-",
                        Giris = r.GirisTarihi.ToString("dd.MM.yyyy"),
                        Cikis = r.CikisTarihi.ToString("dd.MM.yyyy"),
                        Ucret = r.ToplamUcret.ToString("N0") + " TL",
                        r.Durum,
                        Yorum = r.MusteriYorumu
                    })
                    .ToList();

                TahminiUcretiHesapla();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Veriler yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TahminiUcretiHesapla()
        {
            if (_cmbBosOda.SelectedIndex < 0 || _cmbBosOda.SelectedIndex >= _bosOdaListesi.Count)
            {
                _lblTahminiUcret.Text = "Toplam: 0 TL";
                return;
            }

            var oda = _bosOdaListesi[_cmbBosOda.SelectedIndex];
            int gun = (_dtCikis.DateTime.Date - _dtGiris.DateTime.Date).Days;
            if (gun <= 0)
            {
                _lblTahminiUcret.Text = "Tarih aralığı geçersiz";
                return;
            }

            _lblTahminiUcret.Text = $"Toplam ({gun} gece): {(gun * oda.GecelikFiyat):N0} TL";
        }

        private void RezervasyonKaydet()
        {
            if (_cmbMusteri.SelectedIndex < 0 || _cmbBosOda.SelectedIndex < 0)
            {
                XtraMessageBox.Show("Lütfen müşteri ve boş bir oda seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var musteri = _musteriListesi[_cmbMusteri.SelectedIndex];
                var oda = _bosOdaListesi[_cmbBosOda.SelectedIndex];

                _otelServisi.RezervasyonOlustur(musteri.Id, oda.Id, _dtGiris.DateTime, _dtCikis.DateTime);
                VerileriYukle();
                XtraMessageBox.Show($"Oda {oda.OdaNo} için rezervasyon oluşturuldu ve oda 'Dolu' olarak güncellendi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DurumDegistir(string yeniDurum)
        {
            var idObj = _view.GetFocusedRowCellValue("Id");
            if (idObj == null)
            {
                XtraMessageBox.Show("Lütfen listeden bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? mevcutDurum = _view.GetFocusedRowCellValue("Durum")?.ToString();
            if (mevcutDurum != "Aktif")
            {
                XtraMessageBox.Show("Sadece 'Aktif' durumdaki rezervasyonlar güncellenebilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int rezId = Convert.ToInt32(idObj);
                _otelServisi.RezervasyonDurumGuncelle(rezId, yeniDurum, _txtYorum.Text);
                _txtYorum.Text = "";
                VerileriYukle();
                XtraMessageBox.Show($"Rezervasyon '{yeniDurum}' olarak güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExceleAktar()
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"SeMeDi_Rezervasyonlar_{DateTime.Today:yyyyMMdd}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _grid.ExportToXlsx(sfd.FileName);
                XtraMessageBox.Show("Excel dosyası kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Dışa aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PdfeAktar()
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"SeMeDi_Rezervasyonlar_{DateTime.Today:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _view.OptionsView.RowAutoHeight = true;
                _view.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

                _grid.ExportToPdf(sfd.FileName);
                XtraMessageBox.Show("PDF dosyası kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"PDF aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}