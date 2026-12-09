using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class gachaCardsBinder : Form
    {
        private string _userName_standin;
        private int _userChips;
        public gachaCardsBinder(string userName_standin, int userChips)
        {
            InitializeComponent();
            _userName_standin = userName_standin;
            _userChips = userChips;
            lblUserName.Text = _userName_standin;
            lblUserMoney.Text = $"Chips: {userChips}";
        }

        private void btnBackToGacha_Click(object sender, EventArgs e)
        { 
            this.Owner.Show();
            this.Close();
        }
    }
}
