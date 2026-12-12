using Ivy_C__SDEV_Final.Classes;
using Ivy_C__SDEV_Final.Forms;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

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
            Program.username = "Guest";
            Program.chips = 100;
            Program.milestone_value = 0;
            Program.online = false;
            this.Close();
        }

        private void formLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Program.username == "Default")
            {
                Program.username = "Guest";
                Program.chips = 100;
                Program.milestone_value = 0;
                Program.online = false;
            }

            if (Program.online == true)
            {
                DatabaseActions DBA = new DatabaseActions();
                DBA.Get_User_Chips();
                Debug.WriteLine("User chips: " + Convert.ToString(DBA.data["chips"]));
            }

            MenuForm.Show();
            MenuForm.Login();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a username.");
                return;
            }
            
            DatabaseActions DBA = new DatabaseActions();
            String user = txtUsername.Text;
            String status = DBA.Get_User_Data(user);
            if (status == "OK")
            {
                Program.username = Convert.ToString(DBA.data["user"]);
                Program.chips = Convert.ToInt32(DBA.data["chips"]);
                Program.milestone_num = Convert.ToInt32(DBA.data["m_num"]);
                Program.milestone_value = Convert.ToInt32(DBA.data["m_val"]);
                Debug.WriteLine(Program.milestone_num);
                Debug.WriteLine(Program.milestone_value);
                Program.online = true;

                this.Close();
            }
            else if (status == "NONEXISTENT_USER")
            {
                DialogResult dialogResult = MessageBox.Show("No User Exists, do you want to create one?", "Create User?", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    var user_status = DBA.Create_User(user);
                    if (user_status == "OK")
                    {
                        MessageBox.Show("User: " + user + " Created Succesfully");
                        DBA.Get_User_Data(user);
                        Program.username = Convert.ToString(DBA.data["user"]);
                        Program.chips = Convert.ToInt32(DBA.data["chips"]);
                        Program.milestone_num = Convert.ToInt32(DBA.data["m_num"]);
                        Program.milestone_value = Convert.ToInt32(DBA.data["m_val"]);
                        Debug.WriteLine(Program.milestone_num);
                        Debug.WriteLine(Program.milestone_value);
                        Program.online = true;

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error Creating user.");
                    }
                }
            }
        }
    }
}
