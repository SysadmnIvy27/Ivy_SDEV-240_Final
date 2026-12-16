using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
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
            get { return _userChips; }
            set
            {
                _userChips = value;
                lblUserMoney.Text = "Chips: " + _userChips;
            }
        }

        private readonly Card[] _cards;
        private readonly Dictionary<string, int> _ownedCards;

        public gachaCards(frmMainMenu form)
        {
            InitializeComponent();
            MenuForm = form;

            _cards = new Card[]
            {
                new Card(1, 50, 100, Properties.Resources.gachaCard1_filler), // Common
                new Card(2, 50, 50,  Properties.Resources.gachaCard2_filler), // Common
                new Card(3, 30, 125, Properties.Resources.gachaCard3_filler), // Uncommon
                new Card(4, 15, 200, Properties.Resources.gachaCard4_filler), // Rare
                new Card(5, 5,  300, Properties.Resources.gachaCard5_filler)  // Rare
            };

            _ownedCards = LoadOwnedCardsJson();

            lblUserName.Text = _userName;
            UserChips = _userChips; // Initializes lblUserMoney
        }

        private Dictionary<string, int> LoadOwnedCardsJson()
        {
            Dictionary<string, int> owned = new Dictionary<string, int>();

            if (Program.online)
            {
                try
                {
                    DatabaseActions dba = new DatabaseActions();
                    string status = dba.Get_User_Cards();
                    if (status == "OK" && dba.data.ContainsKey("Gacha_Cards") && dba.data["Gacha_Cards"] != null)
                    {
                        string json = dba.data["Gacha_Cards"].ToString();
                        if (!string.IsNullOrWhiteSpace(json))
                        {
                            Dictionary<string, int> parsed = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
                            if (parsed != null)
                            {
                                foreach (KeyValuePair<string, int> kvp in parsed)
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
                    Debug.WriteLine("Failed to load user cards JSON: " + ex);
                }
            }

            return owned;
        }

        private void SaveOwnedCardsJson()
        {
            if (Program.online)
            {
                try
                {
                    string json = JsonSerializer.Serialize(_ownedCards);
                    DatabaseActions dba = new DatabaseActions();
                    dba.Set_User_Cards(json);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Failed to save user cards JSON: " + ex);
                }
            }
        }

        private void btnBuyCopper_Click(object sender, EventArgs e) { TryBuyPack(cost: 250, packSize: 5); }
        private void btnBuyIron_Click(object sender, EventArgs e) { TryBuyPack(cost: 500, packSize: 5); }
        private void btnBuyBronze_Click(object sender, EventArgs e) { TryBuyPack(cost: 1000, packSize: 5); }
        private void btnBuySilver_Click(object sender, EventArgs e) { TryBuyPack(cost: 2000, packSize: 5); }
        private void btnBuyGold_Click(object sender, EventArgs e) { TryBuyPack(cost: 4000, packSize: 5); }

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
            gachaCardsBinder binderForm = new gachaCardsBinder(lblUserName.Text, UserChips, _cards, _ownedCards);
            binderForm.Owner = this;
            binderForm.Show();
            this.Hide();
        }

        public void OpenPack(int packSize)
        {
            int totalWeight = _cards.Sum(c => c.CardWeight);
            if (totalWeight <= 0)
            {
                return;
            }

            List<Card> pulledCards = new List<Card>(packSize);

            for (int i = 0; i < packSize; i++)
            {
                Card pulled = RollCard(totalWeight);
                pulledCards.Add(pulled);
                UserChips += pulled.CardValue;

                string key = pulled.CardId.ToString();
                if (_ownedCards.ContainsKey(key))
                {
                    _ownedCards[key] = _ownedCards[key] + 1;
                }
                else
                {
                    _ownedCards[key] = 1;
                }
            }

            StringBuilder summary = new StringBuilder("You pulled the following cards:\n");

            foreach (Card card in pulledCards)
            {
                summary.AppendLine("Card ID: " + card.CardId + ", Value: " + card.CardValue);
                ShowCardPopup(card);
            }

            MessageBox.Show(summary.ToString());
            SaveOwnedCardsJson();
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
            if (MenuForm != null)
            {
                MenuForm.RefreshValues();
                MenuForm.Show();
            }
        }
    }
}