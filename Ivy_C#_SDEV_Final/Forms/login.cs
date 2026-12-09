using Ivy_C__SDEV_Final.Classes;
using Ivy_C__SDEV_Final.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final
{
    public partial class formLogin : Form
    {
        public frmMainMenu MenuForm = null;
        public formLogin(frmMainMenu form)
        {
            InitializeComponent();
            MenuForm = form;
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void formLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Program.username == "Default")
            {
                Program.username = "Guest";
                Program.chips = 100;
                Program.milestone_value = 0;
            }
            MenuForm.Show();
            MenuForm.Login();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            DatabaseActions DBA = new DatabaseActions();
            String user = txtUsername.Text;
            String status = DBA.Get_User_Data(user);
            if (status == "OK")
            {
                // set program vars
                this.Close();
            }
            else if (status == "NONEXISTENT_USER")
            {
                DialogResult dialogResult = MessageBox.Show("No User Exists, do you want to create one?", "Create User?", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
        }
    }
}
