
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class Slots : Form
    {
        // ==========================================
        // PLAYER DATA
        // ==========================================

        public int chips = Program.chips;
        public string username = Program.username;

        private int bet = 10;
        private int spinsLeft = 0;

        private int final1, final2, final3;

        private readonly Random random = new Random();

        // ==========================================
        // SYMBOLS
        // ==========================================

        private Image[] reelSymbols;

        // ==========================================
        // TEST MODE
        // ==========================================

        private bool testMode = false;

        // 0 = Random
        // 1 = Jackpot
        // 2 = Pair
        // 3 = Loss

        private int testOutcome = 0;

        // ==========================================
        // TIMERS
        // ==========================================

        private readonly Timer spinTimer = new Timer();
        private readonly Timer leverTimer = new Timer();

        private int leverFrame = 0;

        // ==========================================
        // UI
        // ==========================================

        private Panel sliderPanel;
        private Label betLabel;
        private Label statusLabel;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public Slots()
        {
            InitializeComponent();

            chips = Program.chips;

            this.ClientSize = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "SLOTS";

            this.KeyPreview = true;
            this.DoubleBuffered = true;

            this.KeyDown += Slots_KeyDown;

            // ======================================
            // BACKGROUND
            // ======================================

            if (Background.Image != null)
            {
                this.BackgroundImage = Background.Image;
                this.BackgroundImageLayout = ImageLayout.Zoom;
            }

            Background.Visible = false;

            // Hide old trackbar.
            foreach (Control c in this.Controls.Find("trackBar1", true))
            {
                c.Visible = false;
            }

            // ======================================
            // LOAD SYMBOLS
            // ======================================

            LoadSymbols();

            // ======================================
            // MAIN MENU BUTTON
            // ======================================

            MainMenuButton.SetBounds(40, 40, 160, 50);

            MainMenuButton.Click -= button1_Click;
            MainMenuButton.Click += button1_Click;

            MainMenuButton.BringToFront();

            // ======================================
            // MONEY DISPLAY
            // ======================================

            MoneyLabel.AutoSize = false;
            MoneyLabel.SetBounds(1000, 40, 230, 50);

            MoneyLabel.Font = new Font(
                "Arial",
                20,
                FontStyle.Bold
            );

            MoneyLabel.ForeColor = Color.Gold;
            MoneyLabel.BackColor = Color.Transparent;
            MoneyLabel.TextAlign = ContentAlignment.MiddleCenter;

            MoneyLabel.BringToFront();

            // ======================================
            // STATUS DISPLAY
            // ======================================

            statusLabel = new Label();

            statusLabel.SetBounds(430, 35, 420, 40);
            statusLabel.Font = new Font(
                "Arial",
                15,
                FontStyle.Bold
            );

            statusLabel.ForeColor = Color.Gold;
            statusLabel.BackColor = Color.Transparent;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.Text = "GOOD LUCK!";

            this.Controls.Add(statusLabel);
            statusLabel.BringToFront();

            // ======================================
            // REELS
            // ======================================

            SetupReel(pictureBox1, 315, 235);
            SetupReel(pictureBox2, 525, 235);
            SetupReel(pictureBox3, 735, 235);

            ShowRandomSymbols();

            // ======================================
            // BET PANEL
            // ======================================

            sliderPanel = new Panel();

            sliderPanel.SetBounds(400, 590, 450, 85);
            sliderPanel.BackColor = Color.FromArgb(35, 35, 35);

            betLabel = new Label();

            betLabel.SetBounds(0, 3, 450, 30);
            betLabel.Font = new Font(
                "Arial",
                14,
                FontStyle.Bold
            );

            betLabel.ForeColor = Color.Gold;
            betLabel.BackColor = Color.FromArgb(35, 35, 35);
            betLabel.TextAlign = ContentAlignment.MiddleCenter;

            SlotUISliderDownDown.Minimum = 5;
            SlotUISliderDownDown.Maximum = 200;
            SlotUISliderDownDown.Value = 10;

            SlotUISliderDownDown.TickFrequency = 5;
            SlotUISliderDownDown.SmallChange = 5;
            SlotUISliderDownDown.LargeChange = 5;

            SlotUISliderDownDown.SetBounds(15, 35, 420, 45);
            SlotUISliderDownDown.BackColor = Color.FromArgb(35, 35, 35);

            this.Controls.Add(sliderPanel);

            sliderPanel.Controls.Add(betLabel);
            sliderPanel.Controls.Add(SlotUISliderDownDown);

            SlotUISliderDownDown.Scroll -=
                SlotUISliderDownTypeType_Scroll;

            SlotUISliderDownDown.Scroll +=
                SlotUISliderDownTypeType_Scroll;

            // ======================================
            // LEVER
            // ======================================

            Lever.SetBounds(950, 380, 210, 190);

            Lever.SizeMode = PictureBoxSizeMode.Zoom;
            Lever.BackColor = Color.Transparent;
            Lever.BorderStyle = BorderStyle.None;
            Lever.Cursor = Cursors.Hand;

            Lever.Click -= Lever_Click;
            Lever.Click -= Lever_Click_1;
            Lever.Click += Lever_Click_1;

            if (LeverAnimation.Images.Count > 0)
            {
                Lever.Image = LeverAnimation.Images[0];
            }

            Lever.BringToFront();

            // ======================================
            // TIMERS
            // ======================================

            spinTimer.Interval = 90;
            spinTimer.Tick += SpinTimer_Tick;

            leverTimer.Interval = 130;
            leverTimer.Tick += LeverTimer_Tick;

            // ======================================
            // INITIAL DISPLAY
            // ======================================

            UpdateMoney();
            UpdateBet();

            statusLabel.Text = "GOOD LUCK!";
        }

        // ==========================================
        // LOAD SYMBOLS
        // ==========================================

        private void LoadSymbols()
        {
            // Use your imported symbols if available.
            if (ListOfIcons.Images.Count > 0)
            {
                reelSymbols = new Image[ListOfIcons.Images.Count];

                for (int i = 0; i < ListOfIcons.Images.Count; i++)
                {
                    reelSymbols[i] = ListOfIcons.Images[i];
                }
            }
            else
            {
                // Generate high-resolution fallback symbols.
                reelSymbols = new Image[]
                {
                    CreateSymbol("7", Color.Red),
                    CreateSymbol("BELL", Color.Gold),
                    CreateSymbol("STAR", Color.DodgerBlue),
                    CreateSymbol("BAR", Color.Black),
                    CreateSymbol("DIAMOND", Color.MediumPurple)
                };
            }
        }

        // ==========================================
        // GENERATE HIGH QUALITY SYMBOLS
        // ==========================================

        private Bitmap CreateSymbol(string symbol, Color color)
        {
            Bitmap bitmap = new Bitmap(512, 512);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                Rectangle circle = new Rectangle(35, 35, 442, 442);

                using (LinearGradientBrush brush =
                    new LinearGradientBrush(
                        circle,
                        Color.White,
                        color,
                        45f))
                {
                    g.FillEllipse(brush, circle);
                }

                using (Pen outline = new Pen(Color.FromArgb(160, 0, 0, 0), 12))
                {
                    g.DrawEllipse(outline, circle);
                }

                float fontSize = symbol.Length > 5 ? 65 :
                                 symbol.Length > 3 ? 85 : 230;

                using (Font font = new Font(
                    "Arial",
                    fontSize,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel))
                {
                    SizeF size = g.MeasureString(symbol, font);

                    float x = (512 - size.Width) / 2;
                    float y = (512 - size.Height) / 2;

                    using (Brush shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    {
                        g.DrawString(
                            symbol,
                            font,
                            shadow,
                            x + 7,
                            y + 7
                        );
                    }

                    using (Brush textBrush = new SolidBrush(Color.White))
                    {
                        g.DrawString(
                            symbol,
                            font,
                            textBrush,
                            x,
                            y
                        );
                    }
                }
            }

            return bitmap;
        }

        // ==========================================
        // REEL SETUP
        // ==========================================

        private void SetupReel(PictureBox pb, int x, int y)
        {
            pb.SetBounds(x, y, 210, 220);

            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Transparent;
            pb.BorderStyle = BorderStyle.None;

            pb.BringToFront();
        }

        // ==========================================
        // KEYBOARD TEST MODE
        // ==========================================

        private void Slots_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                if (spinTimer.Enabled)
                    return;

                testMode = !testMode;

                testOutcome = 0;

                this.Text = testMode
                    ? "SLOTS - TEST MODE"
                    : "SLOTS";

                statusLabel.Text = testMode
                    ? "TEST MODE ENABLED"
                    : "GOOD LUCK!";

                e.SuppressKeyPress = true;

                return;
            }

            if (!testMode)
                return;

            if (e.KeyCode == Keys.F2)
            {
                testOutcome = 1;
                statusLabel.Text = "NEXT SPIN: JACKPOT!";
            }
            else if (e.KeyCode == Keys.F3)
            {
                testOutcome = 2;
                statusLabel.Text = "NEXT SPIN: PAIR!";
            }
            else if (e.KeyCode == Keys.F4)
            {
                testOutcome = 3;
                statusLabel.Text = "NEXT SPIN: LOSS!";
            }

            e.SuppressKeyPress = true;
        }

        // ==========================================
        // MONEY
        // ==========================================

        private void UpdateMoney()
        {
            MoneyLabel.Text = "Chips - " + chips;

            Program.chips = chips;
        }

        // ==========================================
        // BET
        // ==========================================

        private void UpdateBet()
        {
            bet = SlotUISliderDownDown.Value;

            betLabel.Text = "BET: " + bet + " CHIPS";
        }

        private void SlotUISliderDownTypeType_Scroll(
            object sender,
            EventArgs e)
        {
            UpdateBet();
        }

        // ==========================================
        // RANDOM SYMBOLS
        // ==========================================

        private void ShowRandomSymbols()
        {
            if (reelSymbols == null || reelSymbols.Length == 0)
                return;

            pictureBox1.Image =
                reelSymbols[random.Next(reelSymbols.Length)];

            pictureBox2.Image =
                reelSymbols[random.Next(reelSymbols.Length)];

            pictureBox3.Image =
                reelSymbols[random.Next(reelSymbols.Length)];
        }

        // ==========================================
        // GENERATE RESULTS
        // ==========================================

        private void GenerateFinalResults()
        {
            int count = reelSymbols.Length;

            final1 = random.Next(count);
            final2 = random.Next(count);
            final3 = random.Next(count);

            if (!testMode)
                return;

            if (testOutcome == 1)
            {
                // JACKPOT
                final1 = 0;
                final2 = 0;
                final3 = 0;
            }
            else if (testOutcome == 2)
            {
                // TWO MATCHING
                final1 = 0;
                final2 = 0;
                final3 = 1;
            }
            else if (testOutcome == 3)
            {
                // LOSING SPIN
                if (count < 3)
                {
                    testOutcome = 0;
                    return;
                }

                final1 = 0;
                final2 = 1;
                final3 = 2;
            }

            testOutcome = 0;
        }

        // ==========================================
        // PULL LEVER
        // ==========================================

        private void Lever_Click(object sender, EventArgs e)
        {
            if (spinTimer.Enabled)
                return;

            if (!testMode && chips <= 0)
            {
                MessageBox.Show("You are out of chips!");
                return;
            }

            bet = SlotUISliderDownDown.Value;

            if (!testMode && bet > chips)
            {
                MessageBox.Show("Not enough chips!");
                return;
            }

            if (reelSymbols == null || reelSymbols.Length == 0)
            {
                MessageBox.Show("No slot symbols are available!");
                return;
            }

            // Take chips only during normal gameplay.
            if (!testMode)
            {
                chips -= bet;
                UpdateMoney();
            }

            GenerateFinalResults();

            spinsLeft = 30;

            SlotUISliderDownDown.Enabled = false;
            MainMenuButton.Enabled = false;

            // Start lever animation if available.
            leverTimer.Stop();

            leverFrame = 0;

            if (LeverAnimation.Images.Count > 0)
            {
                Lever.Image = LeverAnimation.Images[0];

                if (LeverAnimation.Images.Count >= 3)
                    leverTimer.Start();
            }

            statusLabel.Text = testMode
                ? "TEST SPINNING..."
                : "SPINNING...";

            spinTimer.Start();
        }

        private void Lever_Click_1(object sender, EventArgs e)
        {
            Lever_Click(sender, e);
        }

        // ==========================================
        // LEVER ANIMATION
        // ==========================================

        private void LeverTimer_Tick(object sender, EventArgs e)
        {
            leverFrame++;

            if (leverFrame < LeverAnimation.Images.Count)
            {
                Lever.Image = LeverAnimation.Images[leverFrame];
            }
            else
            {
                leverTimer.Stop();
            }
        }

        // ==========================================
        // SPIN ANIMATION
        // ==========================================

        private void SpinTimer_Tick(object sender, EventArgs e)
        {
            ShowRandomSymbols();

            spinsLeft--;

            if (spinsLeft > 0)
                return;

            spinTimer.Stop();
            leverTimer.Stop();

            // Display final results.
            pictureBox1.Image = reelSymbols[final1];
            pictureBox2.Image = reelSymbols[final2];
            pictureBox3.Image = reelSymbols[final3];

            // Reset lever.
            leverFrame = 0;

            if (LeverAnimation.Images.Count > 0)
            {
                Lever.Image = LeverAnimation.Images[0];
            }

            SlotUISliderDownDown.Enabled = true;
            MainMenuButton.Enabled = true;

            CheckWin();

            if (!testMode && chips <= 0)
            {
                statusLabel.Text = "OUT OF CHIPS!";
            }
        }

        // ==========================================
        // WINNING SYSTEM
        // ==========================================

        private void CheckWin()
        {
            bool jackpot =
                final1 == final2 &&
                final2 == final3;

            bool pair =
                final1 == final2 ||
                final1 == final3 ||
                final2 == final3;

            if (testMode)
            {
                if (jackpot)
                {
                    statusLabel.Text = "TEST: JACKPOT!";
                    MessageBox.Show("TEST PASSED: JACKPOT!");
                }
                else if (pair)
                {
                    statusLabel.Text = "TEST: PAIR!";
                    MessageBox.Show("TEST PASSED: TWO MATCHING!");
                }
                else
                {
                    statusLabel.Text = "TEST: LOSS!";
                    MessageBox.Show("TEST PASSED: LOSING SPIN!");
                }

                return;
            }

            if (jackpot)
            {
                int winnings = bet * 5;

                chips += winnings;

                UpdateMoney();

                statusLabel.Text = "JACKPOT!";

                MessageBox.Show(
                    "JACKPOT!\nYou won " + winnings + " chips!"
                );
            }
            else if (pair)
            {
                int winnings = bet * 2;

                chips += winnings;

                UpdateMoney();

                statusLabel.Text = "YOU WON!";

                MessageBox.Show(
                    "TWO MATCHING SYMBOLS!\nYou won " +
                    winnings + " chips!"
                );
            }
            else
            {
                UpdateMoney();

                statusLabel.Text = "NO MATCH!";

                MessageBox.Show(
                    "No match! You lost " + bet + " chips."
                );
            }
        }

        // ==========================================
        // MAIN MENU
        // ==========================================

        private void button1_Click(object sender, EventArgs e)
        {
            spinTimer.Stop();
            leverTimer.Stop();

            Program.chips = chips;

            foreach (Form form in Application.OpenForms)
            {
                if (
                    form != this &&
                    form.GetType().Name.Equals(
                        "mainmenu",
                        StringComparison.OrdinalIgnoreCase))
                {
                    form.Show();

                    this.Close();

                    return;
                }
            }

            MessageBox.Show("Main Menu form was not found.");
        }

        // ==========================================
        // DESIGNER EVENTS
        // ==========================================

        private void Form1_Load(object sender, EventArgs e)
        {
            chips = Program.chips;
            UpdateMoney();
            UpdateBet();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            UpdateMoney();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
        }

        private void Background_Click(object sender, EventArgs e)
        {
        }

        private void backgroundWorker1_DoWork(
            object sender,
            System.ComponentModel.DoWorkEventArgs e)
        {
        }

        // ==========================================
        // FORM CLOSING
        // ==========================================

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Program.chips = chips;

            spinTimer.Stop();
            leverTimer.Stop();

            spinTimer.Dispose();
            leverTimer.Dispose();

            // Dispose only generated images.
            if (ListOfIcons.Images.Count == 0 && reelSymbols != null)
            {
                foreach (Image img in reelSymbols)
                {
                    img.Dispose();
                }
            }

            base.OnFormClosing(e);
        }
    }
}
