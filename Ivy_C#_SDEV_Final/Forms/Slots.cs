using Ivy_C__SDEV_Final.Classes;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class Slots : Form
    {
        // PLAYER DATA
        public frmMainMenu MenuForm = null;
        public int chips = Program.chips;
        public string username = Program.username;

        private int bet = 10;
        private int spinsLeft = 0;

        private int final1, final2, final3;

        private readonly Random random = new Random();

        // SYMBOLS

        private Image[] reelSymbols;
        private Image[] leverFrames;


        // TEST MODE


        private bool testMode = false;

        // 0 = Random
        // 1 = Jackpot
        // 2 = Pair
        // 3 = Loss

        private int testOutcome = 0;

        //TIMERS

        private readonly Timer spinTimer = new Timer();
        private readonly Timer leverTimer = new Timer();

        private int leverFrame = 0;

        // UI

        private Panel sliderPanel;
        private Label betLabel;
        private Label statusLabel;

        // CONSTRUCTOR



        public Slots(frmMainMenu form)
        {
            InitializeComponent();

            MenuForm = form;

            chips = Program.chips;

            this.ClientSize = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "SLOTS";

            this.KeyPreview = true;
            this.DoubleBuffered = true;

            this.KeyDown += Slots_KeyDown;

            // BACKGROUND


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


            // LOAD SYMBOLS

            LoadSymbols();

            // MONEY DISPLAY

            StyleLabel(MoneyLabel, 15);
            MoneyLabel.SetBounds(1070, 40, 180, 44);
            MoneyLabel.BringToFront();

            // USERNAME DISPLAY (reuses the old "Chips - $" label)

            StyleLabel(label1, 13);
            label1.SetBounds(870, 40, 190, 44);
            label1.Text = "User: " + username;
            label1.BringToFront();

            // STATUS DISPLAY


            statusLabel = new Label();

            StyleLabel(statusLabel, 20);
            statusLabel.SetBounds(430, 40, 420, 44);
            statusLabel.Text = "SLOTS";

            this.Controls.Add(statusLabel);
            statusLabel.BringToFront();

            // REELS


            SetupReel(pictureBox1, 315, 235);
            SetupReel(pictureBox2, 525, 235);
            SetupReel(pictureBox3, 735, 235);

            ShowRandomSymbols();

            // BET PANEL


            sliderPanel = new Panel();

            sliderPanel.SetBounds(400, 590, 450, 85);
            sliderPanel.BackColor = Color.FromArgb(35, 35, 35);

            betLabel = new Label();

            StyleLabel(betLabel, 12);
            betLabel.SetBounds(100, 2, 250, 32);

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

            // LEVER


            // Square box so the square frames fill it; shifted left so the mount touches the machine.
            Lever.SetBounds(928, 290, 300, 300);

            Lever.SizeMode = PictureBoxSizeMode.Zoom;
            Lever.BackColor = Color.Transparent;
            Lever.BorderStyle = BorderStyle.None;
            Lever.Cursor = Cursors.Hand;

            Lever.Click -= Lever_Click;
            Lever.Click -= Lever_Click_1;
            Lever.Click += Lever_Click_1;

            if (leverFrames.Length > 0)
            {
                Lever.Image = leverFrames[0];
            }

            // Behind the reels: its empty top-left corner overlaps reel 3 and would hide part of it.
            Lever.SendToBack();


            // TIMERS


            spinTimer.Interval = 90;
            spinTimer.Tick += SpinTimer_Tick;

            leverTimer.Interval = 130;
            leverTimer.Tick += LeverTimer_Tick;

            // INITIAL DISPLAY


            UpdateMoney();
            UpdateBet();

            statusLabel.Text = "GOOD LUCK!";
        }

        // LOAD SYMBOLS

        private void LoadSymbols()
        {
            // Use your imported symbols if available.
            if (ListOfIcons.Images.Count > 0)
            {
                reelSymbols = new Image[ListOfIcons.Images.Count];

                for (int i = 0; i < ListOfIcons.Images.Count; i++)
                {
                    reelSymbols[i] = FullRes(ListOfIcons, i);
                }
            }
            else
            {
                // fallback symbols.
                reelSymbols = new Image[]
                {
                    CreateSymbol("7", Color.Red),
                    CreateSymbol("BELL", Color.Gold),
                    CreateSymbol("STAR", Color.DodgerBlue),
                    CreateSymbol("BAR", Color.Black),
                    CreateSymbol("DIAMOND", Color.MediumPurple)
                };
            }

            leverFrames = new Image[LeverAnimation.Images.Count];

            for (int i = 0; i < leverFrames.Length; i++)
            {
                leverFrames[i] = FullRes(LeverAnimation, i);
            }
        }

        // ImageList shrinks every picture to its ImageSize (default 16x16), so use the
        // original from Properties.Resources (same name, no ".png") when it exists.
        private static Image FullRes(ImageList list, int index)
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(list.Images.Keys[index]);

            Properties.Resources.ResourceManager.IgnoreCase = true;

            return Properties.Resources.ResourceManager.GetObject(name) as Image
                ?? list.Images[index];
        }


        // GENERATE HIGH QUALITY SYMBOLS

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

        // LABEL STYLE

        private void StyleLabel(Label lbl, float fontSize)
        {
            lbl.AutoSize = false;
            lbl.BorderStyle = BorderStyle.None;
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.MiddleCenter;

            lbl.Paint -= DrawPill;
            lbl.Paint += DrawPill;
        }

        // Draws a rounded red badge (matches the machine's lights) with white text.
        private void DrawPill(object sender, PaintEventArgs e)
        {
            Label lbl = (Label)sender;

            Rectangle r = new Rectangle(1, 1, lbl.Width - 3, lbl.Height - 3);
            int d = r.Height;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = new GraphicsPath())
            using (LinearGradientBrush fill = new LinearGradientBrush(
                r,
                Color.FromArgb(215, 40, 55),
                Color.FromArgb(115, 10, 25),
                90f))
            using (Pen border = new Pen(Color.FromArgb(220, 255, 255, 255), 2))
            {
                path.AddArc(r.X, r.Y, d, d, 90, 180);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
                path.CloseFigure();

                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                lbl.Text,
                lbl.Font,
                lbl.ClientRectangle,
                lbl.ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
        }

        // REEL SETUP


        private void SetupReel(PictureBox pb, int x, int y)
        {
            pb.SetBounds(x, y, 210, 220);

            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Transparent;
            pb.BorderStyle = BorderStyle.None;

            pb.BringToFront();
        }

        // KEYBOARD TEST MODE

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
        // MONEY


        private void UpdateMoney()
        {
            MoneyLabel.Text = "Chips - " + chips;

            Program.chips = chips;
        }


        // BET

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

        // RANDOM SYMBOLS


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


        // GENERATE RESULTS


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
            else if (testOutcome == 2 && count >= 2)
            {
                // TWO MATCHING
                final1 = 0;
                final2 = 0;
                final3 = 1;
            }
            else if (testOutcome == 3 && count >= 3)
            {
                // LOSING SPIN
                final1 = 0;
                final2 = 1;
                final3 = 2;
            }

            testOutcome = 0;
        }

        // PULL LEVER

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

            if (leverFrames.Length > 0)
            {
                Lever.Image = leverFrames[0];

                if (leverFrames.Length >= 3)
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

        // LEVER ANIMATION

        private void LeverTimer_Tick(object sender, EventArgs e)
        {
            leverFrame++;

            if (leverFrame < leverFrames.Length)
            {
                Lever.Image = leverFrames[leverFrame];
            }
            else
            {
                leverTimer.Stop();
            }
        }

        // SPIN ANIMATION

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

            if (leverFrames.Length > 0)
            {
                Lever.Image = leverFrames[0];
            }

            SlotUISliderDownDown.Enabled = true;
            MainMenuButton.Enabled = true;

            CheckWin();

            if (!testMode && chips <= 0)
            {
                statusLabel.Text = "OUT OF CHIPS!";
            }
        }

        // WINNING SYSTEM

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

        // MAIN MENU

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // DESIGNER EVENTS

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

        private void label1_Click_1(object sender, EventArgs e)
        {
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


        // MAIN MENU BACK BUTTON
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // USERNAME SHOW LABEL THING
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Slots_FormClosed(object sender, FormClosedEventArgs e)
        {
        
                DatabaseActions databaseActions = new DatabaseActions();
                if (Program.online)
                {
                    databaseActions.Set_User_Chips(chips);
                }
                Program.chips = (chips);
                MenuForm.RefreshValues();
                MenuForm.Show();
        
        }

        private void backgroundWorker1_DoWork(
            object sender,
            System.ComponentModel.DoWorkEventArgs e)
        {
        }

        // FORM CLOSING

        // Runs for both the Main Menu button and the X button.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Program.chips = chips;

            spinTimer.Dispose();
            leverTimer.Dispose();

            // ImageList.Images[i] returns a new copy, so every reel image is ours to dispose.
            foreach (Image img in reelSymbols)
            {
                img.Dispose();
            }

            foreach (Image img in leverFrames)
            {
                img.Dispose();
            }

            base.OnFormClosed(e);

            // Skip when the whole app is exiting.
            if (e.CloseReason != CloseReason.UserClosing)
                return;
        }
    }
}