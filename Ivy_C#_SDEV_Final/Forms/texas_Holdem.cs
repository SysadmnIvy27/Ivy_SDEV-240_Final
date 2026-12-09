
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ivy_C__SDEV_Final.Classes;

namespace Ivy_C__SDEV_Final
{
    public class texas_Holdem : Form
    {
        private GenerateCards deck;

        private List<Tuple<int, string>> playerCards;
        private List<Tuple<int, string>> communityCards;

        private Label lblPlayerCards;
        private Label lblCommunityCards;
        private Label lblHandResult;
        private Label lblGameStatus;

        // Universal chip display
        private Label lblUniversalChips;

        // Buttons
        private Button btnStartGame;
        private Button btnDealFlop;
        private Button btnDealTurn;
        private Button btnDealRiver;
        private Button btnNextHand;
        private Button btnExitGame;

        // Timer for refreshing the chip display
        private Timer chipRefreshTimer;

        private int gameStage = 0;

        public texas_Holdem()
        {
            deck = new GenerateCards();

            playerCards = new List<Tuple<int, string>>();
            communityCards = new List<Tuple<int, string>>();

            InitializeGame();
        }

        private void InitializeGame()
        {
            Text = "Texas Hold'em";
            Size = new Size(850, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.DarkGreen;

            Label lblTitle = new Label()
            {
                Text = "TEXAS HOLD'EM",
                Font = new Font("Arial", 26, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(250, 55),
                Size = new Size(350, 50)
            };

            // Create the top controls
            CreateTopBarControls();

            lblPlayerCards = CreateLabel(70, 150);
            lblCommunityCards = CreateLabel(70, 250);
            lblHandResult = CreateLabel(70, 350);
            lblGameStatus = CreateLabel(70, 410);

            lblPlayerCards.Text = "Your Cards:";
            lblCommunityCards.Text = "Community Cards:";
            lblHandResult.Text = "Your Hand:";
            lblGameStatus.Text = "Click Start Game to begin.";

            btnStartGame = CreateButton("Start Game", 40);
            btnDealFlop = CreateButton("Deal Flop", 195);
            btnDealTurn = CreateButton("Deal Turn", 350);
            btnDealRiver = CreateButton("Deal River", 505);
            btnNextHand = CreateButton("Next Hand", 660);

            btnStartGame.Click += btnStartGame_Click;
            btnDealFlop.Click += btnDealFlop_Click;
            btnDealTurn.Click += btnDealTurn_Click;
            btnDealRiver.Click += btnDealRiver_Click;
            btnNextHand.Click += btnNextHand_Click;

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblPlayerCards,
                lblCommunityCards,
                lblHandResult,
                lblGameStatus,
                btnStartGame,
                btnDealFlop,
                btnDealTurn,
                btnDealRiver,
                btnNextHand
            });

            UpdateButtons();

            // Stop the timer when the form closes
            FormClosed += texas_Holdem_FormClosed;
        }

        private void CreateTopBarControls()
        {
            // Exit Game button
            btnExitGame = new Button()
            {
                Name = "btnExitGame",
                Text = "Exit Game",
                Location = new Point(20, 15),
                Size = new Size(120, 35),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            btnExitGame.Click += btnExitGame_Click;

            // Universal chip display
            lblUniversalChips = new Label()
            {
                Name = "lblUniversalChips",
                Text = "Chips: " + Program.chips,
                Location = new Point(650, 15),
                Size = new Size(170, 35),
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Controls.Add(btnExitGame);
            Controls.Add(lblUniversalChips);

            // Refresh the chip display automatically
            chipRefreshTimer = new Timer();
            chipRefreshTimer.Interval = 500;
            chipRefreshTimer.Tick += chipRefreshTimer_Tick;
            chipRefreshTimer.Start();
        }

        private void chipRefreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshChipDisplay();
        }

        private void RefreshChipDisplay()
        {
            lblUniversalChips.Text = "Chips: " + Program.chips;
        }

        private void btnExitGame_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit Texas Hold'em?",
                "Exit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                chipRefreshTimer.Stop();
                Close();
            }
        }

        private void texas_Holdem_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (chipRefreshTimer != null)
            {
                chipRefreshTimer.Stop();
                chipRefreshTimer.Dispose();
            }
        }

        private Label CreateLabel(int x, int y)
        {
            return new Label()
            {
                Location = new Point(x, y),
                Size = new Size(700, 50),
                Font = new Font("Arial", 17, FontStyle.Bold),
                ForeColor = Color.White
            };
        }

        private Button CreateButton(string text, int x)
        {
            return new Button()
            {
                Text = text,
                Location = new Point(x, 490),
                Size = new Size(135, 45),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
        }

        private void UpdateButtons()
        {
            btnStartGame.Enabled = gameStage == 0;
            btnDealFlop.Enabled = gameStage == 1;
            btnDealTurn.Enabled = gameStage == 2;
            btnDealRiver.Enabled = gameStage == 3;
            btnNextHand.Enabled = gameStage == 4;
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            deck.ResetDeck();

            playerCards.Clear();
            communityCards.Clear();

            playerCards.Add(deck.GenerateCard());
            playerCards.Add(deck.GenerateCard());

            gameStage = 1;

            UpdateDisplay();

            lblHandResult.Text = "Your Hand:";
            lblGameStatus.Text = "Deal the flop.";

            RefreshChipDisplay();
            UpdateButtons();
        }

        private void btnDealFlop_Click(object sender, EventArgs e)
        {
            if (gameStage != 1) return;

            for (int i = 0; i < 3; i++)
                communityCards.Add(deck.GenerateCard());

            gameStage = 2;

            UpdateDisplay();

            lblGameStatus.Text = "Deal the turn.";

            UpdateButtons();
        }

        private void btnDealTurn_Click(object sender, EventArgs e)
        {
            if (gameStage != 2) return;

            communityCards.Add(deck.GenerateCard());

            gameStage = 3;

            UpdateDisplay();

            lblGameStatus.Text = "Deal the river.";

            UpdateButtons();
        }

        private void btnDealRiver_Click(object sender, EventArgs e)
        {
            if (gameStage != 3) return;

            communityCards.Add(deck.GenerateCard());

            gameStage = 4;

            UpdateDisplay();

            EvaluateHand();

            lblGameStatus.Text = "Round complete!";

            UpdateButtons();
        }

        private void btnNextHand_Click(object sender, EventArgs e)
        {
            playerCards.Clear();
            communityCards.Clear();

            gameStage = 0;

            lblPlayerCards.Text = "Your Cards:";
            lblCommunityCards.Text = "Community Cards:";
            lblHandResult.Text = "Your Hand:";
            lblGameStatus.Text = "Click Start Game to begin.";

            UpdateButtons();
        }

        private void UpdateDisplay()
        {
            lblPlayerCards.Text = "Your Cards: " +
                string.Join("     ",
                playerCards.Select(card => card.Item2));

            lblCommunityCards.Text = "Community Cards: " +
                string.Join("     ",
                communityCards.Select(card => card.Item2));
        }

        private void EvaluateHand()
        {
            List<Tuple<int, string>> allCards =
                playerCards.Concat(communityCards).ToList();

            lblHandResult.Text =
                "Your Hand: " + GetBestHand(allCards);
        }

        private string GetBestHand(
            List<Tuple<int, string>> cards)
        {
            int bestScore = -1;
            string bestHand = "High Card!";

            for (int a = 0; a < cards.Count - 4; a++)
                for (int b = a + 1; b < cards.Count - 3; b++)
                    for (int c = b + 1; c < cards.Count - 2; c++)
                        for (int d = c + 1; d < cards.Count - 1; d++)
                            for (int e = d + 1; e < cards.Count; e++)
                            {
                                List<Tuple<int, string>> hand =
                                    new List<Tuple<int, string>>()
                                    {
                                        cards[a], cards[b], cards[c],
                                        cards[d], cards[e]
                                    };

                                int score = GetHandScore(
                                    hand, out string name);

                                if (score > bestScore)
                                {
                                    bestScore = score;
                                    bestHand = name;
                                }
                            }

            return bestHand;
        }

        private int GetHandScore(
            List<Tuple<int, string>> hand,
            out string name)
        {
            var values = hand
                .Select(card => card.Item1)
                .OrderByDescending(value => value)
                .ToList();

            var groups = values
                .GroupBy(value => value)
                .Select(group => new
                {
                    Value = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(group => group.Count)
                .ThenByDescending(group => group.Value)
                .ToList();

            bool flush = hand.All(card =>
                card.Item2.Last() == hand[0].Item2.Last());

            var unique = values
                .Distinct()
                .OrderByDescending(value => value)
                .ToList();

            int straightHigh = 0;

            if (unique.Count == 5)
            {
                if (unique[0] - unique[4] == 4)
                    straightHigh = unique[0];

                else if (unique.SequenceEqual(
                    new List<int> { 14, 5, 4, 3, 2 }))
                    straightHigh = 5;
            }

            if (flush && straightHigh == 14)
            {
                name = "Royal Flush!";
                return 10;
            }

            if (flush && straightHigh > 0)
            {
                name = "Straight Flush!";
                return 9;
            }

            if (groups[0].Count == 4)
            {
                name = "Four of a Kind!";
                return 8;
            }

            if (groups[0].Count == 3 &&
                groups[1].Count == 2)
            {
                name = "Full House!";
                return 7;
            }

            if (flush)
            {
                name = "Flush!";
                return 6;
            }

            if (straightHigh > 0)
            {
                name = "Straight!";
                return 5;
            }

            if (groups[0].Count == 3)
            {
                name = "Three of a Kind!";
                return 4;
            }

            if (groups[0].Count == 2 &&
                groups[1].Count == 2)
            {
                name = "Two Pair!";
                return 3;
            }

            if (groups[0].Count == 2)
            {
                name = "One Pair!";
                return 2;
            }

            name = "High Card!";
            return 1;
        }
    }
}
