using Ivy_C__SDEV_Final.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final
{
    public partial class GameForm : Form
    {
        private Button btnLogin;
        private Button btnTexasHoldem;
        private Button btnExit;

        public GameForm()
        {
            CreateMainMenu();
        }

        private void CreateMainMenu()
        {
            this.Text = "Texas Hold'em Main Menu";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.DarkGreen;

            Label lblTitle = new Label()
            {
                Text = "TEXAS HOLD'EM",
                Font = new Font("Arial", 26, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(110, 50),
                Size = new Size(380, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnLogin = new Button()
            {
                Name = "btnLogin",
                Text = "Login",
                Location = new Point(200, 150),
                Size = new Size(200, 50)
            };

            btnTexasHoldem = new Button()
            {
                Name = "btnTexasHoldem",
                Text = "Play Texas Hold'em",
                Location = new Point(200, 220),
                Size = new Size(200, 50)
            };

            btnExit = new Button()
            {
                Name = "btnExit",
                Text = "Exit",
                Location = new Point(200, 290),
                Size = new Size(200, 50)
            };

            btnLogin.Click += btnLogin_Click;
            btnTexasHoldem.Click += btnTexasHoldem_Click;
            btnExit.Click += btnExit_Click;

            Controls.Add(lblTitle);
            Controls.Add(btnLogin);
            Controls.Add(btnTexasHoldem);
            Controls.Add(btnExit);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            frmMainMenu menu = new frmMainMenu();

            formLogin login = new formLogin(menu);

            login.ShowDialog();
        }

        private void btnTexasHoldem_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm();

            game.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}