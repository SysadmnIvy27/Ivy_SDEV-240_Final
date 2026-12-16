using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class gachaCardsBinder : Form
    {
        private readonly string _userName;
        private readonly int _userChips;
        private readonly gachaCards.Card[] _cardCollection;
        private readonly Dictionary<string, int> _ownedCards;
        private readonly List<Image> _loadedImages = new List<Image>();

        public gachaCardsBinder(string userName, int userChips)
            : this(userName, userChips, null, null)
        {
        }

        public gachaCardsBinder(
            string userName,
            int userChips,
            gachaCards.Card[] cardCollection,
            Dictionary<string, int> ownedCards)
        {
            InitializeComponent();

            _userName = userName;
            _userChips = userChips;
            _cardCollection = cardCollection != null ? cardCollection : BuildFallbackCatalog();
            _ownedCards = ownedCards != null ? ownedCards : LoadOwnedCardsFromServer();

            lblUserName.Text = _userName;
            lblUserMoney.Text = "Chips: " + _userChips;

            PopulateBinder();
        }

        private static gachaCards.Card[] BuildFallbackCatalog()
        {
            return new gachaCards.Card[]
            {
                new gachaCards.Card(1, 50, 100, Properties.Resources.gachaCard1_filler),
                new gachaCards.Card(2, 50, 50,  Properties.Resources.gachaCard2_filler),
                new gachaCards.Card(3, 30, 125, Properties.Resources.gachaCard3_filler),
                new gachaCards.Card(4, 15, 200, Properties.Resources.gachaCard4_filler),
                new gachaCards.Card(5, 5,  300, Properties.Resources.gachaCard5_filler)
            };
        }

        private static Dictionary<string, int> LoadOwnedCardsFromServer()
        {
            Dictionary<string, int> owned = new Dictionary<string, int>();

            if (Program.online)
            {
                try
                {
                    DatabaseActions dba = new DatabaseActions();
                    if (dba.Get_User_Cards() == "OK" && dba.data.ContainsKey("Gacha_Cards") && dba.data["Gacha_Cards"] != null)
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
                    Debug.WriteLine("Failed to load binder cards JSON: " + ex);
                }
            }

            return owned;
        }

        private void PopulateBinder()
        {
            Dictionary<string, gachaCards.Card> catalogById = _cardCollection.ToDictionary(c => c.CardId.ToString());

            List<Tuple<gachaCards.Card, int>> items = new List<Tuple<gachaCards.Card, int>>();
            foreach (KeyValuePair<string, int> kvp in _ownedCards.OrderBy(k => k.Key))
            {
                if (kvp.Value > 0 && catalogById.ContainsKey(kvp.Key))
                {
                    items.Add(Tuple.Create(catalogById[kvp.Key], kvp.Value));
                }
            }

            cardDisplayPanel.SuspendLayout();
            cardDisplayPanel.Controls.Clear();
            cardDisplayPanel.RowStyles.Clear();

            int columns = Math.Max(1, cardDisplayPanel.ColumnCount);
            int rows = Math.Max(1, (int)Math.Ceiling(items.Count / (double)columns));
            const int rowHeight = 560;

            cardDisplayPanel.RowCount = rows;
            for (int r = 0; r < rows; r++)
            {
                cardDisplayPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
            }

            if (items.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "No gacha cards owned yet.";
                emptyLabel.AutoSize = true;
                emptyLabel.Font = new Font(Font.FontFamily, 11F, FontStyle.Italic);
                emptyLabel.Margin = new Padding(12);
                cardDisplayPanel.Controls.Add(emptyLabel, 0, 0);
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    gachaCards.Card card = items[i].Item1;
                    int count = items[i].Item2;
                    int col = i % columns;
                    int row = i / columns;

                    Panel cellPanel = new Panel();
                    cellPanel.Dock = DockStyle.Fill;
                    cellPanel.Margin = new Padding(8);
                    cellPanel.BackColor = Color.Transparent;

                    Label lblCardInfo = new Label();
                    lblCardInfo.Text = "Quantity: " + count;
                    lblCardInfo.Dock = DockStyle.Bottom;
                    lblCardInfo.Height = 36;
                    lblCardInfo.TextAlign = ContentAlignment.MiddleCenter;

                    PictureBox picCard = new PictureBox();
                    picCard.Dock = DockStyle.Fill;
                    picCard.SizeMode = PictureBoxSizeMode.Zoom;

                    if (card.CardImage != null)
                    {
                        Image cardCopy = new Bitmap(card.CardImage);
                        _loadedImages.Add(cardCopy);
                        picCard.Image = cardCopy;
                    }

                    cellPanel.Controls.Add(picCard);
                    cellPanel.Controls.Add(lblCardInfo);
                    cardDisplayPanel.Controls.Add(cellPanel, col, row);
                }
            }

            cardDisplayPanel.ResumeLayout(true);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (Image img in _loadedImages)
            {
                img.Dispose();
            }
            _loadedImages.Clear();
            base.OnFormClosed(e);
        }

        private void btnBackToGacha_Click(object sender, EventArgs e)
        {
            if (Owner != null)
            {
                Owner.Show();
            }
            this.Close();
        }
    }
}