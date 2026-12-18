using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit application?",MessageBoxButtons.YesNo);
            if(dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            formLogin LoginForm = new formLogin(this);
            btnLogin.Enabled = false;
            LoginForm.Show();
        }

        private void btnBlackjack_Click(object sender, EventArgs e)
        {
            BlackJackForm Blackjack = new BlackJackForm(this);
            this.Hide();
            Blackjack.Show();
        }

        private void btnGachaCards_Click(object sender, EventArgs e)
        {
            gachaCards Gacha = new gachaCards(/*this*/);
            //this.Hide();
            Gacha.Show();
        }

        private void btnRoulette_Click(object sender, EventArgs e)
        {
            roulette Roulette = new roulette(this);
            this.Hide();
            Roulette.Show();
        }

        private void btnSlots_Click(object sender, EventArgs e)
        {
            Slots Slots = new Slots(this);
            this.Hide();
            Slots.Show();
        }

        private void btnTexasHoldEm_Click(object sender, EventArgs e)
        {
            texas_Holdem Texas = new texas_Holdem(this);
            this.Hide();
            Texas.Show();
        }

        private void frmMainMenu_Shown(object sender, EventArgs e)
        {
            this.Hide();
        }

        public void Login()
        {
            btnLogin.Enabled = true;
            RefreshValues();
        }

        public void RefreshValues()
        {
            lblChips.Text = Convert.ToString(Program.chips);
            lblUsername.Text = Convert.ToString(Program.username);
            UpdateMilestone();

        }
        private void UpdateMilestone()
        {
            if (Program.online)
            {
                tctrlMenu.Controls[1].Enabled = true;
                DatabaseActions DBA = new DatabaseActions();
                DBA.Get_User_Data(Program.username);
                int m_num = Convert.ToInt32(DBA.data["m_num"]);
                int m_val = Convert.ToInt32(DBA.data["m_val"]);
                int chips = Program.chips;
                int chips_rounded = m_val;
                if (m_val <= chips)
                {
                    while (chips_rounded <= chips)
                    {
                        m_num = m_num + 1;
                        chips_rounded = Convert.ToInt32(((Math.Round((chips_rounded * 1.7) / 10)) - (Math.Round((chips_rounded * 1.7) / 10)) % 5) * 10);
                    }
                    DBA.Set_User_Milestone_Value(chips_rounded, m_num);
                }
                double yo = ((double)Program.chips / Convert.ToInt32(chips_rounded)) * 100;
                prgMilestone.Value = Convert.ToInt32(yo);
                lblMilestoneProgress.Text = ($"{Convert.ToString(Program.chips)}/{chips_rounded}");
                lblMilestoneNum.Text = ($"Milestone Number {m_num}");
            }
            else
            {
                tctrlMenu.Controls[1].Enabled = false;
                prgMilestone.Value = 0;
                lblMilestoneProgress.Text = "0/170";
                lblMilestoneNum.Text = "Milestone Number 1";
            }

            
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            formLogin LoginForm = new formLogin(this);
            btnLogin.Enabled = false;
            LoginForm.Show();
        }
    }
}
