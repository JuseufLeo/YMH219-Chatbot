using System.Diagnostics;

namespace Chatbot
{
    /// <summary>
    /// Sohbet penceresi. Kullanıcının mesajını ChatServisi'ne iletir, cevabı ve durum bilgisini gösterir.
    /// Sohbet mantığı (geçmiş, istek, hata çevirme) tamamen ChatServisi sınıfındadır.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string RolYok = "(Rol yok)";
        private static readonly string[] HazirRoller =
        {
            "Sen Türkçe konuşan, kısa ve anlaşılır cevaplar veren yardımsever bir asistansın.",
            "Sen Nesne Tabanlı Programlama (C#) dersi asistanısın. Kavramları basit Türkçe ve kısa kod örnekleriyle anlat.",
            "Sen sabırlı bir İngilizce öğretmenisin. Öğrencinin İngilizce cümlelerini düzelt ve hatalarını kısaca Türkçe açıkla.",
            RolYok
        };

        private static readonly Color Gri = Color.FromArgb(117, 117, 117);
        private static readonly Color Turuncu = Color.FromArgb(239, 108, 0);
        private static readonly Color Yesil = Color.FromArgb(46, 125, 50);
        private static readonly Color Kirmizi = Color.FromArgb(198, 40, 40);
        private static readonly Color Mavi = Color.FromArgb(21, 101, 192);

        private readonly ChatServisi servis = new ChatServisi();
        private CancellationTokenSource iptalKaynagi;   // null değilse bir istek sürüyor

        public MainForm()
        {
            InitializeComponent();
            cmbRol.Items.AddRange(HazirRoller);
            cmbRol.SelectedIndex = 0;
            BaglamBilgisiniGuncelle();
            Durum("Modeller yükleniyor...", Gri);
        }

        private async void MainForm_Shown(object sender, EventArgs e) => await ModelleriYukleAsync();

        // ---------- Modeller ----------

        private async void BtnModelYenile_Click(object sender, EventArgs e) => await ModelleriYukleAsync();

        /// <summary>Ollama'daki modelleri listeye doldurur; Türkçe için uygun bir modeli varsayılan seçer.</summary>
        private async Task ModelleriYukleAsync()
        {
            btnModelYenile.Enabled = false;
            string onceki = cmbModel.SelectedItem as string;
            try
            {
                List<string> modeller = await servis.ModelleriGetirAsync();
                cmbModel.Items.Clear();
                cmbModel.Items.AddRange(modeller.ToArray());
                if (modeller.Count == 0)
                {
                    Durum("⚠ Ollama'da yüklü model yok. Komut satırında örn. 'ollama pull llama3.2' ile bir model indirin.", Turuncu);
                    return;
                }
                // Önceki seçim > aya (Türkçede iyi) > kod modeli olmayan ilk model > ilk model
                string secilecek = modeller.Contains(onceki) ? onceki
                    : modeller.FirstOrDefault(m => m.StartsWith("aya"))
                      ?? modeller.FirstOrDefault(m => !m.Contains("coder"))
                      ?? modeller[0];
                cmbModel.SelectedItem = secilecek;
                Durum($"Hazır. {modeller.Count} model bulundu, seçili: {secilecek}", Gri);
            }
            catch (ChatServisiHatasi ex)
            {
                SistemSatiri("✖ " + ex.Message, Kirmizi);
                Durum("✖ " + ex.Message, Kirmizi);
            }
            finally
            {
                btnModelYenile.Enabled = true;
            }
        }

        // ---------- Mesaj gönderme ----------

        private async void BtnGonder_Click(object sender, EventArgs e) => await GonderAsync();

        private async void TxtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)   // Enter: gönder, Shift+Enter: yeni satır
            {
                e.SuppressKeyPress = true;
                await GonderAsync();
            }
        }

        /// <summary>
        /// Mesajı gönderir. await sayesinde model cevap üretirken arayüz donmaz:
        /// pencere kullanılabilir, İptal'e basılabilir, ilerleme çubuğu döner.
        /// </summary>
        private async Task GonderAsync()
        {
            if (iptalKaynagi != null) return;
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0)
            {
                Durum("⚠ Boş mesaj gönderilemez.", Turuncu);
                return;
            }
            if (cmbModel.SelectedItem is not string model)
            {
                Durum("⚠ Önce bir model seçin (Ollama açık değilse açıp ↻ Yenile'ye basın).", Turuncu);
                return;
            }

            servis.Model = model;
            servis.SistemTalimati = SeciliRol;
            MesajYaz(new Mesaj(Mesaj.Kullanici, metin), model);
            txtMesaj.Clear();

            iptalKaynagi = new CancellationTokenSource();
            CalisiyorModu(true);
            Durum($"⏳ {model} cevap yazıyor... (bu sırada pencereyi kullanabilirsiniz)", Turuncu);
            var sure = Stopwatch.StartNew();
            try
            {
                string cevap = await servis.GonderAsync(metin, iptalKaynagi.Token);
                MesajYaz(servis.Gecmis[^1], model);
                Durum($"✔ Cevap geldi ({sure.Elapsed.TotalSeconds:0.0} sn).", Yesil);
            }
            catch (ChatServisiHatasi ex)
            {
                SistemSatiri("✖ " + ex.Message, Kirmizi);
                Durum("✖ Mesaj gönderilemedi.", Kirmizi);
                txtMesaj.Text = metin;   // kullanıcı tekrar yazmak zorunda kalmasın
                MessageBox.Show(ex.Message, "Sohbet hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                Durum("⚠ " + ex.Message, Turuncu);
            }
            catch (OperationCanceledException)
            {
                SistemSatiri("İstek iptal edildi; bu mesaj geçmişe eklenmedi.", Gri);
                Durum("İptal edildi.", Gri);
                txtMesaj.Text = metin;
            }
            finally
            {
                iptalKaynagi.Dispose();
                iptalKaynagi = null;
                CalisiyorModu(false);
                BaglamBilgisiniGuncelle();
                txtMesaj.Focus();
            }
        }

        private void BtnIptal_Click(object sender, EventArgs e) => iptalKaynagi?.Cancel();

        private string SeciliRol => cmbRol.Text.Trim() == RolYok ? "" : cmbRol.Text.Trim();

        private void CalisiyorModu(bool calisiyor)
        {
            btnGonder.Enabled = !calisiyor;
            btnGonder.BackColor = calisiyor ? Color.Silver : Mavi;
            btnIptal.Enabled = calisiyor;
            progress.Visible = calisiyor;
            cmbModel.Enabled = cmbRol.Enabled = btnModelYenile.Enabled = !calisiyor;
            btnTemizle.Enabled = btnKaydet.Enabled = btnYukle.Enabled = !calisiyor;
        }

        // ---------- Geçmiş ----------

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (servis.Gecmis.Count > 0 && MessageBox.Show("Konuşma geçmişi silinsin mi? Bot önceki mesajları unutacak.",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            servis.GecmisiTemizle();
            rtbSohbet.Clear();
            SistemSatiri("Geçmiş temizlendi. Yeni bir sohbet başladı; bot önceki mesajları hatırlamaz.", Gri);
            BaglamBilgisiniGuncelle();
            Durum("Geçmiş temizlendi.", Gri);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (servis.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            saveFileDialog.FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                servis.Model = cmbModel.SelectedItem as string ?? "";
                servis.SistemTalimati = SeciliRol;
                servis.Kaydet(saveFileDialog.FileName);
                Durum($"💾 {servis.Gecmis.Count} mesaj kaydedildi: {saveFileDialog.FileName}", Yesil);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnYukle_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                SohbetKaydi kayit = servis.Yukle(openFileDialog.FileName);
                cmbRol.Text = string.IsNullOrWhiteSpace(kayit.SistemTalimati) ? RolYok : kayit.SistemTalimati;
                if (cmbModel.Items.Contains(kayit.Model))
                    cmbModel.SelectedItem = kayit.Model;

                rtbSohbet.Clear();
                SistemSatiri($"Sohbet yüklendi: {Path.GetFileName(openFileDialog.FileName)} — bot bu mesajların bağlamıyla devam eder.", Gri);
                foreach (Mesaj m in servis.Gecmis)
                    MesajYaz(m, kayit.Model);
                BaglamBilgisiniGuncelle();
                Durum($"📂 {servis.Gecmis.Count} mesaj yüklendi.", Yesil);
            }
            catch (ChatServisiHatasi ex)
            {
                MessageBox.Show(ex.Message, "Yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya okunamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Sohbet alanına yazma ----------

        /// <summary>Bir mesajı başlık (kim · saat) ve içerik olarak sohbet alanına ekler.</summary>
        private void MesajYaz(Mesaj m, string model)
        {
            bool kullanici = m.Rol == Mesaj.Kullanici;
            Yaz(kullanici ? "👤 Sen" : $"🤖 Bot ({model})", kullanici ? Mavi : Yesil, FontStyle.Bold);
            Yaz($"   {m.Zaman:HH:mm}\n", Gri, FontStyle.Regular, 8.5F);
            Yaz(m.Icerik.Replace("\r\n", "\n") + "\n\n", Color.Black, FontStyle.Regular);
        }

        private void SistemSatiri(string metin, Color renk)
        {
            Yaz(metin + "\n\n", renk, FontStyle.Italic, 9.5F);
        }

        private void Yaz(string metin, Color renk, FontStyle stil, float boyut = 10.5F)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font("Segoe UI", boyut, stil);
            rtbSohbet.AppendText(metin);
            rtbSohbet.ScrollToCaret();
        }

        // ---------- Yardımcılar ----------

        private void BaglamBilgisiniGuncelle()
        {
            lblBaglam.Text = $"Bağlamdaki mesaj sayısı: {servis.Gecmis.Count}  (her istekte bu mesajların tamamı modele gönderilir)";
        }

        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = "  " + mesaj;
            lblDurum.BackColor = renk;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            iptalKaynagi?.Cancel();
            servis.Dispose();
        }
    }
}
