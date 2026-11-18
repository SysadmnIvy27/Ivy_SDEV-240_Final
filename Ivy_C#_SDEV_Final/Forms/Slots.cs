using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class Slots : Form
    {
        private int chips;
        private int bet = 10;
        private int spinsLeft = 0;
        private int final1, final2, final3;

        private readonly Random random = new Random();
        private readonly Timer spinTimer = new Timer();
        private readonly Timer leverTimer = new Timer();
        private int leverFrame = 0;

        // Created in code so no designer changes are needed
        private Panel sliderPanel;
        private Label betLabel;

        public Slots()
        {
            InitializeComponent();

            chips = Program.chips;

            // ---------- Window ----------
            this.ClientSize = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "SLOTS";

            // ---------- Background ----------
            if (Background.Image != null)
            {
                this.BackgroundImage = Background.Image;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            Background.Visible = false;

            // ---------- Remove the leftover old trackbar ----------
            foreach (Control c in this.Controls.Find("trackBar1", true))
                c.Visible = false;

            // ---------- Main Menu ----------
            MainMenuButton.SetBounds(40, 40, 160, 50);
            MainMenuButton.BringToFront();

            // ---------- Money ----------
            MoneyLabel.AutoSize = false;
            MoneyLabel.BorderStyle = BorderStyle.None;
            MoneyLabel.SetBounds(1000, 40, 230, 50);
            MoneyLabel.Font = new Font("Arial", 20, FontStyle.Bold);
            MoneyLabel.ForeColor = Color.Gold;
            MoneyLabel.BackColor = Color.Transparent;
            MoneyLabel.TextAlign = ContentAlignment.MiddleCenter;
            MoneyLabel.BringToFront();

            // ---------- Reels ----------
            SetupReel(pictureBox1, 315, 235);
            SetupReel(pictureBox2, 525, 235);
            SetupReel(pictureBox3, 735, 235);

            // ---------- Bet panel (slider + label) ----------
            sliderPanel = new Panel();
            sliderPanel.SetBounds(400, 590, 450, 85);
            sliderPanel.BackColor = Color.FromArgb(40, 40, 40);

            betLabel = new Label();
            betLabel.Dock = DockStyle.Top;
            betLabel.Height = 32;
            betLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            betLabel.ForeColor = Color.Gold;
            betLabel.BackColor = Color.Transparent;
            betLabel.TextAlign = ContentAlignment.MiddleCenter;

            SlotUISliderDownDown.AutoSize = false;
            SlotUISliderDownDown.BackColor = Color.FromArgb(40, 40, 40);
            SlotUISliderDownDown.Minimum = 5;
            SlotUISliderDownDown.Maximum = 200;
            SlotUISliderDownDown.Value = 10;
            SlotUISliderDownDown.TickFrequency = 5;
            SlotUISliderDownDown.SmallChange = 5;
            SlotUISliderDownDown.LargeChange = 5;
            SlotUISliderDownDown.Dock = DockStyle.Fill;

            this.Controls.Add(sliderPanel);
            sliderPanel.Controls.Add(SlotUISliderDownDown); // moves it into the panel
            sliderPanel.Controls.Add(betLabel);
            SlotUISliderDownDown.BringToFront();            // keep Fill below the Top label
            sliderPanel.BringToFront();

            SlotUISliderDownDown.Scroll -= SlotUISliderDownTypeType_Scroll;
            SlotUISliderDownDown.Scroll += SlotUISliderDownTypeType_Scroll;

            // ---------- Lever ----------
            Lever.SetBounds(950, 380, 210, 190);
            Lever.SizeMode = PictureBoxSizeMode.Zoom;
            Lever.BackColor = Color.Transparent;
            Lever.BorderStyle = BorderStyle.None;
            Lever.Cursor = Cursors.Hand;

            Lever.Click -= Lever_Click;
            Lever.Click -= Lever_Click_1;
            Lever.Click += Lever_Click_1;   // only one handler

            if (LeverAnimation.Images.Count >= 1)
                Lever.Image = LeverAnimation.Images[0];
            Lever.BringToFront();

            // ---------- Timers ----------
            spinTimer.Interval = 100;
            spinTimer.Tick += SpinTimer_Tick;

            leverTimer.Interval = 150;
            leverTimer.Tick += LeverTimer_Tick;

            // ---------- Initial state ----------
            UpdateMoney();
            UpdateBet();
            ShowRandomSymbols();
        }

        private void SetupReel(PictureBox pb, int x, int y)
        {
            pb.SetBounds(x, y, 210, 220);
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Transparent;
            pb.BorderStyle = BorderStyle.None;
            pb.BringToFront();
        }

        // Re-read chips in case Program.chips changed after the constructor
        private void Form1_Load(object sender, EventArgs e)
        {
            chips = Program.chips;
            UpdateMoney();
            UpdateBet();
        }

        private void UpdateMoney()
        {
            MoneyLabel.Text = "Chips - $" + chips;
            Program.chips = chips;
        }

        private void UpdateBet()
        {
            bet = SlotUISliderDownDown.Value;
            betLabel.Text = "Bet: $" + bet;
        }

        private void ShowRandomSymbols()
        {
            if (ListOfIcons.Images.Count == 0) return;

            pictureBox1.Image = ListOfIcons.Images[random.Next(ListOfIcons.Images.Count)];
            pictureBox2.Image = ListOfIcons.Images[random.Next(ListOfIcons.Images.Count)];
            pictureBox3.Image = ListOfIcons.Images[random.Next(ListOfIcons.Images.Count)];
        }

        // ---------- Pull lever ----------
        private void Lever_Click(object sender, EventArgs e)
        {
            if (spinTimer.Enabled) return;

            if (chips <= 0)
            {
                MessageBox.Show("You are out of chips!");
                return;
            }

            bet = SlotUISliderDownDown.Value;

            if (bet > chips)
            {
                MessageBox.Show("Not enough chips! Lower your bet.");
                return;
            }

            if (ListOfIcons.Images.Count == 0)
            {
                MessageBox.Show("ListOfIcons has no images!");
                return;
            }

            if (LeverAnimation.Images.Count < 3)
            {
                MessageBox.Show("LeverAnimation needs 3 images!");
                return;
            }

            chips -= bet;
            UpdateMoney();

            final1 = random.Next(ListOfIcons.Images.Count);
            final2 = random.Next(ListOfIcons.Images.Count);
            final3 = random.Next(ListOfIcons.Images.Count);

            spinsLeft = 25;
            SlotUISliderDownDown.Enabled = false;
            MainMenuButton.Enabled = false;   // prevent leaving mid-spin

            leverTimer.Stop();
            leverFrame = 0;
            Lever.Image = LeverAnimation.Images[0];
            leverTimer.Start();

            spinTimer.Start();
        }

        // Designer-wired handler
        private void Lever_Click_1(object sender, EventArgs e)
        {
            Lever_Click(sender, e);
        }

        private void LeverTimer_Tick(object sender, EventArgs e)
        {
            leverFrame++;

            if (leverFrame < 3)
                Lever.Image = LeverAnimation.Images[leverFrame];
            else
                leverTimer.Stop();
        }

        private void SpinTimer_Tick(object sender, EventArgs e)
        {
            ShowRandomSymbols();
            spinsLeft--;

            if (spinsLeft > 0) return;

            spinTimer.Stop();
            leverTimer.Stop();

            pictureBox1.Image = ListOfIcons.Images[final1];
            pictureBox2.Image = ListOfIcons.Images[final2];
            pictureBox3.Image = ListOfIcons.Images[final3];

            // Reset lever
            leverFrame = 0;
            if (LeverAnimation.Images.Count >= 1)
                Lever.Image = LeverAnimation.Images[0];

            SlotUISliderDownDown.Enabled = true;
            MainMenuButton.Enabled = true;

            CheckWin();

            if (chips <= 0)
                MessageBox.Show("You ran out of chips!");
        }

        private void CheckWin()
        {
            if (final1 == final2 && final2 == final3)
            {
                int winnings = bet * 5;
                chips += winnings;
                UpdateMoney();
                MessageBox.Show("JACKPOT! You won $" + winnings);
            }
            else if (final1 == final2 || final1 == final3 || final2 == final3)
            {
                int winnings = bet * 2;
                chips += winnings;
                UpdateMoney();
                MessageBox.Show("Two matching symbols! You won $" + winnings);
            }
            else
            {
                UpdateMoney();
                MessageBox.Show("No match! You lost $" + bet);
            }
        }

        // ---------- Main Menu ----------
        private void button1_Click(object sender, EventArgs e)
        {
            spinTimer.Stop();
            leverTimer.Stop();
            Program.chips = chips;

            foreach (Form form in Application.OpenForms)
            {
                if (form != this &&
                    form.GetType().Name.Equals("mainmenu", StringComparison.OrdinalIgnoreCase))
                {
                    form.Show();
                    this.Close();
                    return;
                }
            }

            MessageBox.Show("Main Menu form was not found.");
        }

        private void SlotUISliderDownTypeType_Scroll(object sender, EventArgs e)
        {
            UpdateBet();
        }

        // ---------- Designer stubs (kept so the designer file still compiles) ----------
        private void label1_Click(object sender, EventArgs e) { UpdateMoney(); }
        private void trackBar1_Scroll(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
        private void Background_Click(object sender, EventArgs e) { }
        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e) { }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Program.chips = chips;
            spinTimer.Stop();
            leverTimer.Stop();
            spinTimer.Dispose();
            leverTimer.Dispose();
            base.OnFormClosing(e);
        }
    }
}