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
        private readonly string _userName;
        private readonly int _userChips;

        public gachaCardsBinder(string userName, int userChips)
        {
            InitializeComponent();

            _userName = userName;
            _userChips = userChips;

            lblUserName.Text = _userName;
            lblUserMoney.Text = $"Chips: {_userChips}";
        }

        private void btnBackToGacha_Click(object sender, EventArgs e)
        {
            Owner?.Show();
            Close();
        }
    }
}