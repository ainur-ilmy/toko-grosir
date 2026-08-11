/* =========================================================================
 * MODULE   : FrmSpinner
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace TokoGrosirDesktop.Common.Forms
{
    public class FrmSpinner : Form
    {
        private Panel _panelCard;
        private Label _lblIcon;
        private Label _lblMessage;
        private ProgressBar _progressBar;
        private System.Windows.Forms.Timer _animTimer;
        private int _dotCount = 0;
        private string _baseMessage;

        public FrmSpinner(string message = "Memuat Data, Harap Tunggu...")
        {
            _baseMessage = message;
            InitializeComponent();
            UpdateMessage(message);
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modulComponent
        private void InitializeComponent()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(320, 140);
            this.BackColor = Color.FromArgb(13, 110, 253); // Accent border color
            this.Padding = new Padding(3);
            this.ShowInTaskbar = false;
            this.TopMost = true;

            _panelCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(33, 37, 41), // Sleek dark card background
                Padding = new Padding(15)
            };

            _lblIcon = new Label
            {
                Text = "⏳",
                Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 110, 253),
                Size = new Size(50, 50),
                Location = new Point(15, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblMessage = new Label
            {
                Text = _baseMessage,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(75, 22),
                Size = new Size(220, 45),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _progressBar = new ProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30,
                Location = new Point(20, 85),
                Size = new Size(275, 12)
            };

            _panelCard.Controls.Add(_lblIcon);
            _panelCard.Controls.Add(_lblMessage);
            _panelCard.Controls.Add(_progressBar);
            this.Controls.Add(_panelCard);

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = 400;
            _animTimer.Tick += AnimTimer_Tick;
            _animTimer.Start();
        }

        // Fungsi pengendali logika AnimTimer_Tick
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            _dotCount = (_dotCount + 1) % 4;
            string dots = new string('.', _dotCount);
            _lblMessage.Text = $"{_baseMessage}{dots}";
        }

        // Memperbarui perubahan data Message yang telah disunting pengguna
        public void UpdateMessage(string message)
        {
            _baseMessage = message;
            _lblMessage.Text = message;
        }

        // Fungsi pengendali logika OnFormClosing
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _animTimer?.Stop();
            _animTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
