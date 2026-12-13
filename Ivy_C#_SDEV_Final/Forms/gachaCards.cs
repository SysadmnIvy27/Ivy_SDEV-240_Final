using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class gachaCards : Form
    {
        public frmMainMenu MenuForm = null;
        private readonly Random _random = new Random();

        private int _userChips = Program.chips;
        private string _userName = Program.username;

        public int UserChips
        {
            get => _userChips;
            set
            {
                _userChips = value;
                lblUserMoney.Text = $"Chips: {_userChips}";
            }
        }

        private readonly Card[] _cards;

        public gachaCards(frmMainMenu form)
        {
            InitializeComponent();
            MenuForm = form;

            string resourcesDir = Path.Combine(AppContext.BaseDirectory, "Resources");
            _cards = new[]
            {
                new Card(1, 50, 100, Path.Combine(resourcesDir, "gachaCard1_filler.png")), // Common
                new Card(2, 50, 50,  Path.Combine(resourcesDir, "gachaCard2_filler.png")), // Common
                new Card(3, 30, 125, Path.Combine(resourcesDir, "gachaCard3_filler.png")), // Uncommon
                new Card(4, 15, 200, Path.Combine(resourcesDir, "gachaCard4_filler.png")), // Rare
                new Card(5, 5,  300, Path.Combine(resourcesDir, "gachaCard5_filler.png"))  // Rare
            };

            lblUserName.Text = _userName;
            UserChips = _userChips; // Initializes lblUserMoney
        }

        private void btnBuyCopper_Click(object sender, EventArgs e) => TryBuyPack(cost: 250, packSize: 5);
        private void btnBuyIron_Click(object sender, EventArgs e) => TryBuyPack(cost: 500, packSize: 5);
        private void btnBuyBronze_Click(object sender, EventArgs e) => TryBuyPack(cost: 1000, packSize: 5);
        private void btnBuySilver_Click(object sender, EventArgs e) => TryBuyPack(cost: 2000, packSize: 5);
        private void btnBuyGold_Click(object sender, EventArgs e) => TryBuyPack(cost: 4000, packSize: 5);

        private void TryBuyPack(int cost, int packSize)
        {
            if (UserChips < cost)
            {
                MessageBox.Show("Insufficient chips.");
                return;
            }

            UserChips -= cost;
            OpenPack(packSize);
        }

        private void btnViewBinder_Click(object sender, EventArgs e)
        {
            var binderForm = new gachaCardsBinder(lblUserName.Text, UserChips)
            {
                Owner = this
            };

            binderForm.Show();
            Hide();
        }

        public void OpenPack(int packSize)
        {
            int totalWeight = _cards.Sum(c => c.CardWeight);
            if (totalWeight <= 0)
            {
                return;
            }

            var pulledCards = new List<Card>(packSize);

            for (int i = 0; i < packSize; i++)
            {
                Card pulled = RollCard(totalWeight);
                pulledCards.Add(pulled);
                UserChips += pulled.CardValue;
            }

            var summary = new StringBuilder("You pulled the following cards:\n");

            foreach (Card card in pulledCards)
            {
                summary.AppendLine($"Card ID: {card.CardId}, Value: {card.CardValue}");
                ShowCardPopup(card);
            }

            MessageBox.Show(summary.ToString());
        }

        private Card RollCard(int totalWeight)
        {
            int roll = _random.Next(0, totalWeight);
            int cumulativeWeight = 0;

            foreach (Card card in _cards)
            {
                cumulativeWeight += card.CardWeight;
                if (roll < cumulativeWeight)
                {
                    return card;
                }
            }

            return _cards[_cards.Length - 1];
        }

        private void ShowCardPopup(Card card)
        {
            if (!File.Exists(card.CardTexturePath))
            {
                MessageBox.Show($"Missing card image: {card.CardTexturePath}");
                return;
            }

            using (Image img = Image.FromFile(card.CardTexturePath))
            using (Form popupForm = new Form())
            {
                popupForm.StartPosition = FormStartPosition.CenterParent;
                popupForm.ClientSize = new Size(298, 494);
                popupForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                popupForm.MaximizeBox = false;
                popupForm.MinimizeBox = false;
                popupForm.ControlBox = false;

                var btnNext = new Button
                {
                    Text = "Next",
                    Dock = DockStyle.Bottom,
                    Height = 30
                };
                btnNext.Click += (s, e) => popupForm.Close();

                var pb = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    Image = img,
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                popupForm.Controls.Add(pb);
                popupForm.Controls.Add(btnNext);
                popupForm.AcceptButton = btnNext;
                popupForm.ShowDialog(this);
            }
        }

        public class Card
        {
            public int CardId { get; }
            public int CardWeight { get; }
            public int CardValue { get; }
            public string CardTexturePath { get; }

            public Card(int id, int weight, int value, string texturePath)
            {
                CardId = id;
                CardWeight = weight;
                CardValue = value;
                CardTexturePath = texturePath;
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gachaCards_FormClosed(object sender, FormClosedEventArgs e)
        {
            DatabaseActions databaseActions = new DatabaseActions();
            if (Program.online)
            {
                databaseActions.Set_User_Chips(UserChips);
            }
            Program.chips = UserChips;
            MenuForm.RefreshValues();
            MenuForm.Show();
        }
    }
}
