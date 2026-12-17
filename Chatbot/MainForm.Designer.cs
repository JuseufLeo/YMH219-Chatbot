namespace Chatbot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnModelYenile = new Button();
            lblRol = new Label();
            cmbRol = new ComboBox();
            rtbSohbet = new RichTextBox();
            lblBaglam = new Label();
            progress = new ProgressBar();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnIptal = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            btnYukle = new Button();
            lblDurum = new Label();
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
            SuspendLayout();
            //
            // Üst satır: model ve rol
            //
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblModel.Location = new Point(12, 16);
            lblModel.Text = "Model:";
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Location = new Point(64, 12);
            cmbModel.Size = new Size(250, 23);
            btnModelYenile.Location = new Point(320, 10);
            btnModelYenile.Size = new Size(84, 27);
            btnModelYenile.Text = "↻ Yenile";
            btnModelYenile.Click += BtnModelYenile_Click;
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRol.Location = new Point(418, 16);
            lblRol.Text = "Bot rolü:";
            cmbRol.Location = new Point(484, 12);
            cmbRol.Size = new Size(404, 23);
            //
            // Sohbet alanı
            //
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.Location = new Point(12, 46);
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(876, 418);
            rtbSohbet.TabStop = false;
            lblBaglam.ForeColor = Color.DimGray;
            lblBaglam.Location = new Point(12, 469);
            lblBaglam.Size = new Size(600, 18);
            progress.Location = new Point(700, 472);
            progress.MarqueeAnimationSpeed = 30;
            progress.Size = new Size(188, 12);
            progress.Style = ProgressBarStyle.Marquee;
            progress.Visible = false;
            //
            // Mesaj yazma
            //
            txtMesaj.Font = new Font("Segoe UI", 10.5F);
            txtMesaj.Location = new Point(12, 492);
            txtMesaj.MaxLength = 4000;
            txtMesaj.Multiline = true;
            txtMesaj.PlaceholderText = "Mesajınızı yazın...  (Enter: gönder · Shift+Enter: yeni satır)";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(676, 70);
            txtMesaj.TabIndex = 0;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
            btnGonder.BackColor = Color.FromArgb(21, 101, 192);
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(696, 492);
            btnGonder.Size = new Size(94, 70);
            btnGonder.Text = "Gönder ➤";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += BtnGonder_Click;
            btnIptal.Enabled = false;
            btnIptal.Location = new Point(796, 492);
            btnIptal.Size = new Size(92, 70);
            btnIptal.Text = "İptal";
            btnIptal.Click += BtnIptal_Click;
            //
            // Alt düğmeler
            //
            btnTemizle.Location = new Point(12, 570);
            btnTemizle.Size = new Size(170, 30);
            btnTemizle.Text = "🧹 Geçmişi Temizle";
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Location = new Point(190, 570);
            btnKaydet.Size = new Size(170, 30);
            btnKaydet.Text = "💾 Sohbeti Kaydet";
            btnKaydet.Click += BtnKaydet_Click;
            btnYukle.Location = new Point(368, 570);
            btnYukle.Size = new Size(170, 30);
            btnYukle.Text = "📂 Sohbet Yükle";
            btnYukle.Click += BtnYukle_Click;
            //
            // Durum şeridi
            //
            lblDurum.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDurum.ForeColor = Color.White;
            lblDurum.Location = new Point(12, 608);
            lblDurum.Size = new Size(876, 28);
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            saveFileDialog.DefaultExt = "json";
            saveFileDialog.Filter = "Sohbet dosyası (*.json)|*.json";
            saveFileDialog.Title = "Sohbeti kaydet";
            openFileDialog.Filter = "Sohbet dosyası (*.json)|*.json";
            openFileDialog.Title = "Sohbet yükle";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 646);
            Controls.AddRange(new Control[] { lblModel, cmbModel, btnModelYenile, lblRol, cmbRol, rtbSohbet,
                lblBaglam, progress, txtMesaj, btnGonder, btnIptal, btnTemizle, btnKaydet, btnYukle, lblDurum });
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LLM Sohbet Botu - YMH219";
            FormClosing += MainForm_FormClosing;
            Shown += MainForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnModelYenile;
        private Label lblRol;
        private ComboBox cmbRol;
        private RichTextBox rtbSohbet;
        private Label lblBaglam;
        private ProgressBar progress;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnIptal;
        private Button btnTemizle;
        private Button btnKaydet;
        private Button btnYukle;
        private Label lblDurum;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
    }
}
