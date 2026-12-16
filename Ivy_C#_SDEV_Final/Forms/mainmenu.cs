using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Diagnostics;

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
            BlackJackForm Blackjack = new BlackJackForm(/*this*/);
            //this.Hide();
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
            texas_Holdem Texas = new texas_Holdem(/*this*/);
            //this.Hide();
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
            UpdateMilestone();
        }

        public void RefreshValues()
        {
            lblChips.Text = Convert.ToString(Program.chips);
            lblUsername.Text = Convert.ToString(Program.username);

        }
        private void UpdateMilestone()
        {
            if (Program.online)
            {
                DatabaseActions DBA = new DatabaseActions();
                DBA.Get_User_Data(Program.username);
                int m_num = Convert.ToInt32(DBA.data["m_num"]);
                int m_val = Convert.ToInt32(DBA.data["m_val"]);
                while (m_val < Program.chips)
                {
                    DBA.Set_User_Milestone_Value(m_val);
                    m_val = Convert.ToInt32(DBA.data["m_val"]);
                }
                m_num = Convert.ToInt32(DBA.data["m_num"]);
                m_val = Convert.ToInt32(DBA.data["m_val"]);
                prgMilestone.Value = (Program.chips / m_val) * 100;
                lblMilestoneProgress.Text = ($"{Convert.ToString(Program.chips)}/{Convert.ToString(m_val)}");
                lblMilestoneNum.Text = ($"Milestone Number {Convert.ToString(m_num)}");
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
