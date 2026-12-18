using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public enum PackTier
    {
        Copper,
        Iron,
        Bronze,
        Silver,
        Gold
    }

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
        private readonly Dictionary<string, int> _ownedCards;

        // Weights are out of 200 (so 1 = 0.5%, 2 = 1.0%, etc.)
        // Index matches _cards order:  [Card 1, Card 2, Card 3, Card 4, Card 5]
        private readonly Dictionary<PackTier, int[]> _packWeights = new Dictionary<PackTier, int[]>
        {
            { PackTier.Copper, new[] { 90, 80, 24, 5,  1  } }, // 0.5% chance per card for Card 5
            { PackTier.Iron,   new[] { 80, 70, 36, 10, 4  } }, // 2.0% chance per card for Card 5
            { PackTier.Bronze, new[] { 68, 56, 50, 18, 8  } }, // 4.0% chance per card for Card 5
            { PackTier.Silver, new[] { 56, 44, 60, 26, 14 } }, // 7.0% chance per card for Card 5
            { PackTier.Gold,   new[] { 44, 30, 70, 36, 20 } }  // 10.0% chance per card for Card 5
        };

        public gachaCards(frmMainMenu form)
        {
            InitializeComponent();
            MenuForm = form;

            string resourcesDir = Path.Combine(AppContext.BaseDirectory, "Resources");

            // Balanced card values for a 300-chip starting balance and 250-chip Copper pack
            _cards = new[]
            {
                new Card(1, 50, 35,   Properties.Resources.gachaCard1), // Common
                new Card(2, 50, 25,   Properties.Resources.gachaCard2), // Common
                new Card(3, 30, 80,   Properties.Resources.gachaCard3), // Uncommon
                new Card(4, 15, 250,  Properties.Resources.gachaCard4), // Rare
                new Card(5, 5,  1000, Properties.Resources.gachaCard5)  // Ultra Rare
            };

            _ownedCards = LoadOwnedCardsJson();

            lblUserName.Text = _userName;
            UserChips = _userChips; // Initializes lblUserMoney
        }

        private Dictionary<string, int> LoadOwnedCardsJson()
        {
            var owned = new Dictionary<string, int>();

            if (!Program.online)
            {
                return owned;
            }

            try
            {
                var dba = new DatabaseActions();
                string status = dba.Get_User_Cards();
                if (status == "OK" && dba.data.TryGetValue("Gacha_Cards", out object rawJson))
                {
                    string json = rawJson?.ToString();
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var parsed = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
                        if (parsed != null)
                        {
                            foreach (var kvp in parsed)
                            {
                                if (kvp.Value > 0)
                                {
                                    owned[kvp.Key] = kvp.Value;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load user cards JSON: {ex}");
            }

            return owned;
        }

        private void SaveOwnedCardsJson()
        {
            if (!Program.online)
            {
                return;
            }

            try
            {
                string json = JsonSerializer.Serialize(_ownedCards);
                var dba = new DatabaseActions();
                dba.Set_User_Cards(json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to save user cards JSON: {ex}");
            }
        }

        private void btnBuyCopper_Click(object sender, EventArgs e) => TryBuyPack(PackTier.Copper, cost: 250, packSize: 5);
        private void btnBuyIron_Click(object sender, EventArgs e) => TryBuyPack(PackTier.Iron, cost: 500, packSize: 5);
        private void btnBuyBronze_Click(object sender, EventArgs e) => TryBuyPack(PackTier.Bronze, cost: 1000, packSize: 5);
        private void btnBuySilver_Click(object sender, EventArgs e) => TryBuyPack(PackTier.Silver, cost: 2000, packSize: 5);
        private void btnBuyGold_Click(object sender, EventArgs e) => TryBuyPack(PackTier.Gold, cost: 4000, packSize: 5);

        private void TryBuyPack(PackTier tier, int cost, int packSize)
        {
            if (UserChips < cost)
            {
                MessageBox.Show("Insufficient chips.");
                return;
            }

            UserChips -= cost;
            OpenPack(tier, packSize);
        }

        private void btnViewBinder_Click(object sender, EventArgs e)
        {
            var binderForm = new gachaCardsBinder(lblUserName.Text, UserChips, _cards, _ownedCards)
            {
                Owner = this
            };

            binderForm.Show();
            Hide();
        }

        public void OpenPack(PackTier tier, int packSize)
        {
            if (!_packWeights.TryGetValue(tier, out int[] weights) || weights.Length != _cards.Length)
            {
                return;
            }

            int totalWeight = weights.Sum();
            if (totalWeight <= 0)
            {
                return;
            }

            var pulledCards = new List<Card>(packSize);

            for (int i = 0; i < packSize; i++)
            {
                Card pulled = RollCard(weights, totalWeight);
                pulledCards.Add(pulled);
                UserChips += pulled.CardValue;

                string key = pulled.CardId.ToString();
                _ownedCards[key] = _ownedCards.TryGetValue(key, out int count) ? count + 1 : 1;
            }

            var summary = new StringBuilder($"You opened a {tier} Pack and pulled:\n");

            foreach (Card card in pulledCards)
            {
                summary.AppendLine($"Card ID: {card.CardId}, Value: {card.CardValue}");
                ShowCardPopup(card);
            }

            SaveOwnedCardsJson();
            MessageBox.Show(summary.ToString());
        }

        private Card RollCard(int[] weights, int totalWeight)
        {
            int roll = _random.Next(0, totalWeight);
            int cumulativeWeight = 0;

            for (int i = 0; i < _cards.Length; i++)
            {
                cumulativeWeight += weights[i];
                if (roll < cumulativeWeight)
                {
                    return _cards[i];
                }
            }

            return _cards[_cards.Length - 1];
        }

        private void ShowCardPopup(Card card)
        {
            if (card.CardImage == null)
            {
                MessageBox.Show("Missing card image for Card ID: " + card.CardId);
                return;
            }

            using (Image cardCopy = new Bitmap(card.CardImage))
            using (Form popupForm = new Form())
            {
                popupForm.StartPosition = FormStartPosition.CenterParent;
                popupForm.ClientSize = new Size(298, 494);
                popupForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                popupForm.MaximizeBox = false;
                popupForm.MinimizeBox = false;
                popupForm.ControlBox = false;

                Button btnNext = new Button();
                btnNext.Text = "Next";
                btnNext.Dock = DockStyle.Bottom;
                btnNext.Height = 30;
                btnNext.Click += (s, e) => popupForm.Close();

                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.Image = cardCopy;
                pb.SizeMode = PictureBoxSizeMode.Zoom;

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
            public Image CardImage { get; }

            public Card(int id, int weight, int value, Image cardImage)
            {
                CardId = id;
                CardWeight = weight;
                CardValue = value;
                CardImage = cardImage;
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
                SaveOwnedCardsJson();
            }
            Program.chips = UserChips;
            MenuForm?.RefreshValues();
            MenuForm?.Show();
        }
    }
}