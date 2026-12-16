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
    public class UcOdalar : XtraUserControl
    {
        private readonly GenericRepository<Oda> _odaRepo = new();
        private readonly Color _lacivert = Color.FromArgb(20, 33, 61);
        private readonly Color _bordo = Color.FromArgb(128, 24, 48);

        private GridControl _grid = null!;
        private GridView _view = null!;
        private TextEdit _txtOdaNo = null!;
        private TextEdit _txtKat = null!;
        private ComboBoxEdit _cmbTip = null!;
        private TextEdit _txtFiyat = null!;
        private ComboBoxEdit _cmbDurum = null!;
        private TextEdit _txtAciklama = null!;
        private int? _seciliOdaId = null;

        public UcOdalar()
        {
            ArayuzuOlustur();
            OdalariYukle();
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

            _txtOdaNo = KutuEkle(pnlForm, "Oda No", 18, 14, 100);
            _txtKat = KutuEkle(pnlForm, "Kat", 132, 14, 80);
            _cmbTip = ComboEkle(pnlForm, "Oda Tipi", 226, 14, 145,
                new[] { "Tek Kişilik", "Çift Kişilik", "Aile", "Suit" });
            _txtFiyat = KutuEkle(pnlForm, "Gecelik Fiyat (TL)", 385, 14, 130);
            _cmbDurum = ComboEkle(pnlForm, "Durum", 529, 14, 130,
                new[] { "Boş", "Dolu", "Temizlikte" });
            _txtAciklama = KutuEkle(pnlForm, "Oda Açıklaması", 18, 72, 641);

            var btnEkle = ButonOlustur("Yeni Oda Ekle", 18, 118, 125, _bordo);
            var btnGuncelle = ButonOlustur("Güncelle", 153, 118, 105, _lacivert);
            var btnTemizlendi = ButonOlustur("Temizlendi (Boş Yap)", 268, 118, 165, Color.FromArgb(32, 118, 82));
            var btnSil = ButonOlustur("Sil", 443, 118, 80, Color.FromArgb(165, 42, 42));
            var btnTemizle = ButonOlustur("Temizle", 533, 118, 90, Color.FromArgb(110, 115, 125));

            btnEkle.Click += (s, e) => OdaEkle();
            btnGuncelle.Click += (s, e) => OdaGuncelle();
            btnTemizlendi.Click += (s, e) => OdayiBosYap();
            btnSil.Click += (s, e) => OdaSil();
            btnTemizle.Click += (s, e) => FormuTemizle();

            pnlForm.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnTemizlendi, btnSil, btnTemizle });

            var pnlBosluk = new Panel { Dock = DockStyle.Top, Height = 14 };

            _grid = new GridControl { Dock = DockStyle.Fill };
            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowIndicator = false;
            _view.OptionsView.EnableAppearanceEvenRow = true;
            _view.OptionsFind.AlwaysVisible = true;
            _view.OptionsFind.FindNullPrompt = "Oda no, tip veya açıklama ara...";
            _view.RowHeight = 32;
            _view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 245, 247);
            _view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _view.Appearance.HeaderPanel.ForeColor = _lacivert;
            _view.RowClick += (s, e) => SeciliOdayiFormaDoldur();
            _view.RowCellStyle += View_RowCellStyle;

            Controls.Add(_grid);
            Controls.Add(pnlBosluk);
            Controls.Add(pnlForm);
        }

        private void View_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Durum" || e.CellValue == null) return;

            string durum = e.CellValue.ToString()!;
            if (durum == "Boş")
            {
                e.Appearance.BackColor = Color.FromArgb(225, 245, 234);
                e.Appearance.ForeColor = Color.FromArgb(22, 101, 52);
                e.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (durum == "Dolu")
            {
                e.Appearance.BackColor = Color.FromArgb(248, 224, 229);
                e.Appearance.ForeColor = _bordo;
                e.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (durum == "Temizlikte")
            {
                e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
                e.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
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

        private ComboBoxEdit ComboEkle(Control parent, string etiket, int x, int y, int genislik, string[] ogeler)
        {
            var lbl = new LabelControl { Text = etiket, Location = new Point(x, y) };
            lbl.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.Appearance.ForeColor = _lacivert;

            var cmb = new ComboBoxEdit { Location = new Point(x, y + 19), Size = new Size(genislik, 28) };
            cmb.Properties.Items.AddRange(ogeler);
            cmb.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmb.SelectedIndex = 0;

            parent.Controls.Add(lbl);
            parent.Controls.Add(cmb);
            return cmb;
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

        private void OdalariYukle()
        {
            try
            {
                _grid.DataSource = _odaRepo.TumunuGetir().OrderBy(o => o.OdaNo).ToList();
                if (_view.Columns["Rezervasyonlar"] != null) _view.Columns["Rezervasyonlar"].Visible = false;
                if (_view.Columns["OlusturmaTarihi"] != null) _view.Columns["OlusturmaTarihi"].Visible = false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Odalar yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeciliOdayiFormaDoldur()
        {
            if (_view.GetFocusedRow() is Oda secili)
            {
                _seciliOdaId = secili.Id;
                _txtOdaNo.Text = secili.OdaNo;
                _txtKat.Text = secili.Kat.ToString();
                _cmbTip.EditValue = secili.OdaTipi;
                _txtFiyat.Text = secili.GecelikFiyat.ToString("0");
                _cmbDurum.EditValue = secili.Durum;
                _txtAciklama.Text = secili.Aciklama;
            }
        }

        private void OdayiBosYap()
        {
            if (_seciliOdaId == null)
            {
                XtraMessageBox.Show("Lütfen listeden bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var oda = _odaRepo.IdIleGetir(_seciliOdaId.Value);
                if (oda == null) return;

                oda.Durum = "Boş";
                _odaRepo.Guncelle(oda);
                OdalariYukle();
                FormuTemizle();
                XtraMessageBox.Show($"Oda {oda.OdaNo} temizlendi ve 'Boş' durumuna alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OdaEkle()
        {
            try
            {
                if (!GirdileriDogrula(out int kat, out decimal fiyat)) return;

                var yeniOda = new Oda
                {
                    OdaNo = _txtOdaNo.Text.Trim(),
                    Kat = kat,
                    OdaTipi = _cmbTip.Text,
                    GecelikFiyat = fiyat,
                    Durum = _cmbDurum.Text,
                    Aciklama = _txtAciklama.Text.Trim()
                };

                _odaRepo.Ekle(yeniOda);
                OdalariYukle();
                FormuTemizle();
                XtraMessageBox.Show("Yeni oda eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OdaGuncelle()
        {
            if (_seciliOdaId == null)
            {
                XtraMessageBox.Show("Lütfen listeden güncellenecek bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!GirdileriDogrula(out int kat, out decimal fiyat)) return;

                var oda = _odaRepo.IdIleGetir(_seciliOdaId.Value);
                if (oda == null) return;

                oda.OdaNo = _txtOdaNo.Text.Trim();
                oda.Kat = kat;
                oda.OdaTipi = _cmbTip.Text;
                oda.GecelikFiyat = fiyat;
                oda.Durum = _cmbDurum.Text;
                oda.Aciklama = _txtAciklama.Text.Trim();

                _odaRepo.Guncelle(oda);
                OdalariYukle();
                FormuTemizle();
                XtraMessageBox.Show("Oda bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OdaSil()
        {
            if (_seciliOdaId == null)
            {
                XtraMessageBox.Show("Lütfen listeden silinecek bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili odayı silmek istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _odaRepo.Sil(_seciliOdaId.Value);
                OdalariYukle();
                FormuTemizle();
            }
            catch (Exception)
            {
                XtraMessageBox.Show("Bu odaya ait geçmiş veya aktif rezervasyon kaydı olduğu için silinemez.", "Silinemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool GirdileriDogrula(out int kat, out decimal fiyat)
        {
            kat = 0;
            fiyat = 0;

            if (string.IsNullOrWhiteSpace(_txtOdaNo.Text))
            {
                XtraMessageBox.Show("Oda numarası boş bırakılamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(_txtKat.Text, out kat) || kat < 1)
            {
                XtraMessageBox.Show("Geçerli bir kat numarası girin.", "Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(_txtFiyat.Text, out fiyat) || fiyat < 0)
            {
                XtraMessageBox.Show("Geçerli bir gecelik fiyat girin.", "Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void FormuTemizle()
        {
            _seciliOdaId = null;
            _txtOdaNo.Text = "";
            _txtKat.Text = "";
            _txtFiyat.Text = "";
            _txtAciklama.Text = "";
            _cmbTip.SelectedIndex = 0;
            _cmbDurum.SelectedIndex = 0;
        }
    }
}