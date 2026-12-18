
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ivy_C__SDEV_Final.Classes;
using Ivy_C__SDEV_Final.Forms;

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
        private Label lblUniversalChips;
        private Label lblBetAmount;

        private TextBox txtBetAmount;

        private Button btnStartGame;
        private Button btnDealFlop;
        private Button btnDealTurn;
        private Button btnDealRiver;
        private Button btnNextHand;
        private Button btnExitGame;

        private Timer chipRefreshTimer;

        private int gameStage = 0;
        private int currentBet = 0;
        public frmMainMenu MenuForm = null;

        public texas_Holdem(frmMainMenu form)
        {
            MenuForm = form;

            deck = new GenerateCards();

            playerCards = new List<Tuple<int, string>>();
            communityCards = new List<Tuple<int, string>>();

            InitializeGame();
        }

        private void InitializeGame()
        {
            Text = "Texas Hold'em";
            Size = new Size(850, 620);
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

            CreateTopBarControls();

            // Bet amount controls
            lblBetAmount = new Label()
            {
                Text = "Enter Your Bet:",
                Location = new Point(70, 115),
                Size = new Size(150, 35),
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.White
            };

            txtBetAmount = new TextBox()
            {
                Name = "txtBetAmount",
                Location = new Point(220, 115),
                Size = new Size(120, 30),
                Font = new Font("Arial", 13),
                Text = "10"
            };

            lblPlayerCards = CreateLabel(70, 165);
            lblCommunityCards = CreateLabel(70, 255);
            lblHandResult = CreateLabel(70, 345);
            lblGameStatus = CreateLabel(70, 405);

            lblPlayerCards.Text = "Your Cards:";
            lblCommunityCards.Text = "Community Cards:";
            lblHandResult.Text = "Your Hand:";
            lblGameStatus.Text = "Enter a bet and click Start Game.";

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
                lblBetAmount,
                txtBetAmount,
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

            FormClosed += texas_Holdem_FormClosed;
        }

        private void CreateTopBarControls()
        {
            btnExitGame = new Button()
            {
                Name = "btnExitGame",
                Text = "Main Menu",
                Location = new Point(20, 15),
                Size = new Size(120, 35),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            btnExitGame.Click += btnExitGame_Click;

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
                "Are you sure you want to return to the main menu?",
                "Exit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                chipRefreshTimer.Stop();
                this.Close();
            }
        }

        private void texas_Holdem_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (chipRefreshTimer != null)
            {
                chipRefreshTimer.Stop();
                chipRefreshTimer.Dispose();
            }
            DatabaseActions databaseActions = new DatabaseActions();
            if (Program.online)
            {
                databaseActions.Set_User_Chips(Program.chips);
            }
            MenuForm.RefreshValues();
            MenuForm.Show();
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
            btnStartGame.Enabled =
                gameStage == 0 && Program.chips > 0;

            btnDealFlop.Enabled = gameStage == 1;
            btnDealTurn.Enabled = gameStage == 2;
            btnDealRiver.Enabled = gameStage == 3;
            btnNextHand.Enabled = gameStage == 4;

            txtBetAmount.Enabled = gameStage == 0;
        }

        // START GAME AND DEDUCT BET
        private void btnStartGame_Click(object sender, EventArgs e)
        {
            int bet;

            if (!int.TryParse(txtBetAmount.Text, out bet))
            {
                MessageBox.Show("Please enter a valid chip amount.");
                return;
            }

            if (bet <= 0)
            {
                MessageBox.Show("Your bet must be greater than zero.");
                return;
            }

            if (bet > Program.chips)
            {
                MessageBox.Show("You do not have enough chips for that bet.");
                return;
            }

            if (Program.chips <= 0)
            {
                MessageBox.Show("You are out of chips!");
                return;
            }

            // Save the bet
            currentBet = bet;

            // Deduct the bet from the universal chip balance
            Program.chips -= currentBet;

            RefreshChipDisplay();

            deck.ResetDeck();

            playerCards.Clear();
            communityCards.Clear();

            playerCards.Add(deck.GenerateCard());
            playerCards.Add(deck.GenerateCard());

            gameStage = 1;

            UpdateDisplay();

            lblHandResult.Text = "Your Hand:";
            lblGameStatus.Text =
                "You bet " + currentBet + " chips. Deal the flop.";

            UpdateButtons();
        }

        // DEAL FLOP
        private void btnDealFlop_Click(object sender, EventArgs e)
        {
            if (gameStage != 1)
                return;

            for (int i = 0; i < 3; i++)
            {
                communityCards.Add(deck.GenerateCard());
            }

            gameStage = 2;

            UpdateDisplay();

            lblGameStatus.Text = "Deal the turn.";

            UpdateButtons();
        }

        // DEAL TURN
        private void btnDealTurn_Click(object sender, EventArgs e)
        {
            if (gameStage != 2)
                return;

            communityCards.Add(deck.GenerateCard());

            gameStage = 3;

            UpdateDisplay();

            lblGameStatus.Text = "Deal the river.";

            UpdateButtons();
        }

        // DEAL RIVER AND EVALUATE HAND
        private void btnDealRiver_Click(object sender, EventArgs e)
        {
            if (gameStage != 3)
                return;

            communityCards.Add(deck.GenerateCard());

            gameStage = 4;

            UpdateDisplay();

            EvaluateHand();

            UpdateButtons();
        }

        // NEXT HAND
        private void btnNextHand_Click(object sender, EventArgs e)
        {
            playerCards.Clear();
            communityCards.Clear();

            currentBet = 0;

            gameStage = 0;

            lblPlayerCards.Text = "Your Cards:";
            lblCommunityCards.Text = "Community Cards:";
            lblHandResult.Text = "Your Hand:";

            if (Program.chips <= 0)
            {
                lblGameStatus.Text =
                    "You are out of chips! You cannot start another hand.";

                MessageBox.Show(
                    "You have run out of chips!",
                    "Game Over",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                lblGameStatus.Text =
                    "Enter your next bet and click Start Game.";
            }

            RefreshChipDisplay();

            UpdateButtons();
        }

        // UPDATE CARD DISPLAY
        private void UpdateDisplay()
        {
            lblPlayerCards.Text = "Your Cards: " +
                string.Join("     ",
                playerCards.Select(card => card.Item2));

            lblCommunityCards.Text = "Community Cards: " +
                string.Join("     ",
                communityCards.Select(card => card.Item2));
        }

        // EVALUATE FINAL HAND
        private void EvaluateHand()
        {
            List<Tuple<int, string>> allCards =
                playerCards.Concat(communityCards).ToList();

            string handName;

            int handScore = GetBestHand(allCards, out handName);

            lblHandResult.Text = "Your Hand: " + handName;

            int multiplier = GetPayoutMultiplier(handScore);

            long winnings = (long)currentBet * multiplier;

            long newBalance = (long)Program.chips + winnings;

            Program.chips = (int)Math.Min(
                int.MaxValue, newBalance);

            RefreshChipDisplay();

            // Display round results
            if (multiplier == 0)
            {
                lblGameStatus.Text =
                    "You lost your bet of " + currentBet + " chips!";
            }
            else
            {
                lblGameStatus.Text =
                    "You won " + winnings +
                    " chips! Your payout was " +
                    multiplier + "x your bet.";
            }

            // Show net change
            long netChange = winnings - currentBet;

            if (netChange > 0)
            {
                lblGameStatus.Text +=
                    " Net profit: +" + netChange + " chips.";
            }
            else if (netChange < 0)
            {
                lblGameStatus.Text +=
                    " Net loss: " + Math.Abs(netChange) + " chips.";
            }
            else
            {
                lblGameStatus.Text += " You broke even.";
            }

            if (Program.chips <= 0)
            {
                lblGameStatus.Text += " You are out of chips!";
            }
        }

        // PAYOUT MULTIPLIERS
        private int GetPayoutMultiplier(int handScore)
        {
            switch (handScore)
            {
                case 10: return 50; // Royal Flush
                case 9: return 20; // Straight Flush
                case 8: return 12; // Four of a Kind
                case 7: return 8;  // Full House
                case 6: return 6;  // Flush
                case 5: return 3;  // Straight
                case 4: return 2;  // Three of a Kind
                case 3: return 1;  // Two Pair
                case 2: return 1/2;  // One Pair
                default: return 0;  // High Card
            }
        }

        // FIND BEST FIVE-CARD HAND
        private int GetBestHand(
            List<Tuple<int, string>> cards,
            out string bestHand)
        {
            int bestScore = -1;
            bestHand = "High Card!";

            for (int a = 0; a < cards.Count - 4; a++)
            {
                for (int b = a + 1; b < cards.Count - 3; b++)
                {
                    for (int c = b + 1; c < cards.Count - 2; c++)
                    {
                        for (int d = c + 1; d < cards.Count - 1; d++)
                        {
                            for (int e = d + 1; e < cards.Count; e++)
                            {
                                List<Tuple<int, string>> hand =
                                    new List<Tuple<int, string>>()
                                    {
                                        cards[a],
                                        cards[b],
                                        cards[c],
                                        cards[d],
                                        cards[e]
                                    };

                                int score = GetHandScore(
                                    hand, out string name);

                                if (score > bestScore)
                                {
                                    bestScore = score;
                                    bestHand = name;
                                }
                            }
                        }
                    }
                }
            }

            return bestScore;
        }

        // CALCULATE FIVE-CARD HAND RANK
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
                {
                    straightHigh = unique[0];
                }
                else if (unique.SequenceEqual(
                    new List<int> { 14, 5, 4, 3, 2 }))
                {
                    straightHigh = 5;
                }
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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // texas_Holdem
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "texas_Holdem";
            this.ResumeLayout(false);

        }
    }
}