using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ivy_C__SDEV_Final.Classes;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class BlackJackForm : Form
    {
        public GenerateCards CardGen = new GenerateCards();
        public int playerScore = 0;
        public int dealerScore = 0;
        public bool gameOver = true;
        public bool turn1 = true;
        public int currBet = 0;
        public int chipsAmt = Program.chips;
        public frmMainMenu MenuForm = null;
        
        public string user = Program.username;

        public BlackJackForm(frmMainMenu form)
        {
            InitializeComponent();
            MenuForm = form;
            lblChips.Text = Convert.ToString(chipsAmt);
        }
        private void Button1_Click(object sender, EventArgs e) => this.Close(); //Back Button



        private void BlackJackForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            DatabaseActions databaseActions = new DatabaseActions();
            if (Program.online)
            {
                databaseActions.Set_User_Chips(chipsAmt);
            }
            Program.chips = (chipsAmt);
            MenuForm.RefreshValues();
            MenuForm.Show();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (txtBet.Value > chipsAmt)
            {
                MessageBox.Show("Invalid bet amount.\nPlease choose an amount less than or equal to your chips.");
            }
            else
            {
                gameOver = false;
                currBet = (int)txtBet.Value;
                chipsAmt -= currBet;
                lblChips.Text = Convert.ToString(chipsAmt);
                playerScore = 0;
                dealerScore = 0;
                turn1 = true;
                CardGen.ResetDeck();
                Tuple<int, string> currCard = CardGen.GenerateCard();
                playerScore += fixCard(currCard);
                lblPlayer.Text = currCard.Item2;
                currCard = CardGen.GenerateCard();
                playerScore += fixCard(currCard);
                lblPlayer.Text += $", {currCard.Item2}";
                currCard = CardGen.GenerateCard();
                dealerScore += fixCard(currCard);
                lblDealer.Text = $"?, {currCard.Item2}";
                gameOver = false;
            }
        }
        private void end_game()
        {
            if (playerScore <= 21)
            {
                int win = (int)currBet * 2;
                if (playerScore > dealerScore)
                {
                    if (playerScore == 21)
                    {
                        win = (int)currBet * 3;
                    }
                    lblWinnings.Text = $"You won {win} chip(s)!";
                    chipsAmt += win;
                    lblChips.Text = Convert.ToString(chipsAmt);
                    this.lblChips.Left = (1280 - (lblChips.Width + 25));
                }
                else if (playerScore == dealerScore)
                {
                    lblWinnings.Text = "Tie! Bet amount returned.";
                    chipsAmt += currBet;
                    lblChips.Text = Convert.ToString(chipsAmt);
                    this.lblChips.Left = (1280 - (lblChips.Width + 25));
                }
                else 
                {
                    if (dealerScore <= 21)
                    {
                        lblWinnings.Text = $"You lost {currBet} chip(s)!";
                    }
                    else
                    {
                        lblWinnings.Text = $"You won {win} chip(s)!";
                        chipsAmt += win;
                        lblChips.Text = Convert.ToString(chipsAmt);
                        this.lblChips.Left = (1280 - (lblChips.Width + 25));
                    }
                }
            }
            else
            {
                lblWinnings.Text = $"You lost {currBet} chip(s)!";
            }
            gameOver = true;
        }
        private void stand()
        {
            if (!gameOver)
            {
                if (playerScore <= 21)
                {
                    Tuple<int, string> currCard = CardGen.GenerateCard();
                    dealerScore += fixCard(currCard);
                    lblDealer.Text = lblDealer.Text.Replace("?", currCard.Item2);
                    while (dealerScore < 17)
                    {
                        currCard = CardGen.GenerateCard();
                        dealerScore += fixCard(currCard);
                        lblDealer.Text += $", {currCard.Item2}";
                    }
                }
                else
                {
                    dealerScore = 21;
                }
                end_game();
            }
        }
        private void btnStand_Click(object sender, EventArgs e) => stand();

        private void btnHit_Click(object sender, EventArgs e)
        {
            if (!gameOver)
            {
                turn1 = false;
                Tuple<int, string> currCard = CardGen.GenerateCard();
                playerScore += fixCard(currCard);
                lblPlayer.Text += $", {currCard.Item2}";
                if (playerScore >= 21)
                {
                    string check = lblPlayer.Text;
                    if (check.Contains("A"))
                    {
                        playerScore -= 10;
                        lblPlayer.Text = lblPlayer.Text.Replace("A", "a");
                    }
                    else
                    {
                        stand();
                    }
                }
            }
        }
        private int fixCard(Tuple<int, string> card)
        {
            if (card.Item1 > 10)
            {
                if (card.Item1 == 14)
                {
                    return 11;
                }
                else
                {
                    return 10;
                }
            }
            else
            {
                return card.Item1;
            }
        }

        private void btnDouble_Click(object sender, EventArgs e)
        {
            if (!gameOver && turn1)
            {
                currBet += currBet;
                btnHit_Click(sender, e);
                stand();
            }
        }
    }
}
