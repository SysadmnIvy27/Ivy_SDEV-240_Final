using Ivy_C__SDEV_Final.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ivy_C__SDEV_Final.Forms
{
    public partial class roulette : Form
    {

        public frmMainMenu MenuForm = null; 
        public int chips = Program.chips;
        public int randomNumberU = 0;
        
        public List<(string, int)> betNumbers = new List<(string, int)>
        {

        };
        public int winnings;

        //Console.WriteLine(betNumbers[0].chipAmount);

        public int Chips {
            get { return chips; }
            set 
            { 
                if (value < 0)
                {
                    Program.chips = 0;
                    this.Close();
                }
                lblChipsNumber.Text = Convert.ToString(value); 
                chips = value; 
            }
            
        }
        public Bitmap RotateImageCustom(Image image, float angleDegrees)
        {
            if (image == null) return null;

            Bitmap rotatedBmp = new Bitmap(image.Width, image.Height);

            rotatedBmp.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (Graphics g = Graphics.FromImage(rotatedBmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                g.TranslateTransform((float)image.Width / 2, (float)image.Height / 2);

                g.RotateTransform(-angleDegrees);

                g.TranslateTransform(-(float)image.Width / 2, -(float)image.Height / 2);
                g.DrawImage(image, new Point(0, 0));
            }

            return rotatedBmp;
        }
        public roulette(frmMainMenu form)
        {
            InitializeComponent();
            MenuForm = form;
            btn1.Click += new System.EventHandler(this.Button_click);
            btn2.Click += new System.EventHandler(this.Button_click);
            btn3.Click += new System.EventHandler(this.Button_click);
            btn4.Click += new System.EventHandler(this.Button_click);
            btn5.Click += new System.EventHandler(this.Button_click);
            btn6.Click += new System.EventHandler(this.Button_click);
            btn7.Click += new System.EventHandler(this.Button_click);
            btn8.Click += new System.EventHandler(this.Button_click);
            btn9.Click += new System.EventHandler(this.Button_click);
            btn10.Click += new System.EventHandler(this.Button_click);
            btn11.Click += new System.EventHandler(this.Button_click);
            btn12.Click += new System.EventHandler(this.Button_click);
            btn13.Click += new System.EventHandler(this.Button_click);
            btn14.Click += new System.EventHandler(this.Button_click);
            btn15.Click += new System.EventHandler(this.Button_click);
            btn16.Click += new System.EventHandler(this.Button_click);
            btn17.Click += new System.EventHandler(this.Button_click);
            btn18.Click += new System.EventHandler(this.Button_click);
            btn19.Click += new System.EventHandler(this.Button_click);
            btn20.Click += new System.EventHandler(this.Button_click);
            btn21.Click += new System.EventHandler(this.Button_click);
            btn22.Click += new System.EventHandler(this.Button_click);
            btn23.Click += new System.EventHandler(this.Button_click);
            btn24.Click += new System.EventHandler(this.Button_click);
            btn25.Click += new System.EventHandler(this.Button_click);
            btn26.Click += new System.EventHandler(this.Button_click);
            btn27.Click += new System.EventHandler(this.Button_click);
            btn28.Click += new System.EventHandler(this.Button_click);
            btn29.Click += new System.EventHandler(this.Button_click);
            btn30.Click += new System.EventHandler(this.Button_click);
            btn31.Click += new System.EventHandler(this.Button_click);
            btn32.Click += new System.EventHandler(this.Button_click);
            btn33.Click += new System.EventHandler(this.Button_click);
            btn34.Click += new System.EventHandler(this.Button_click);
            btn35.Click += new System.EventHandler(this.Button_click);
            btn36.Click += new System.EventHandler(this.Button_click);
            btn0.Click += new System.EventHandler(this.Button_click);
            btn00.Click += new System.EventHandler(this.Button_click);
            btnBlack.Click += new System.EventHandler(this.Button_click);
            btnRed.Click += new System.EventHandler(this.Button_click);
            btnOdd.Click += new System.EventHandler(this.Button_click);
            btnEven.Click += new System.EventHandler(this.Button_click);
            btn1_12.Click += new System.EventHandler(this.Button_click);
            btn13_24.Click += new System.EventHandler(this.Button_click);
            btn25_36.Click += new System.EventHandler(this.Button_click);
            btn1_18.Click += new System.EventHandler(this.Button_click);
            btn19_36.Click += new System.EventHandler(this.Button_click);
            lblChipsNumber.Text = Convert.ToString(Chips);
        }

        public void btnStart_Click(object sender, EventArgs e)
        {
            pictWheel.Image = RotateImageCustom(pictWheel.Image, randomNumberU);
            Random rnd = new Random();
            int randomNumber = rnd.Next(0, 361);
            pictWheel.Image = RotateImageCustom(pictWheel.Image, randomNumber);
            randomNumberU = -randomNumber;

            if (randomNumber > 356)
            {
                randomNumber = 1;
            }

            var rNumbers = new Dictionary<string, double>
            {
                ["00"] = 4.5,
                ["27"] = 14,
                ["10"] = 23.5,
                ["25"] = 33,
                ["29"] = 42.5,
                ["12"] = 52,
                ["8"] = 61.5,
                ["19"] = 71,
                ["31"] = 80.5,
                ["18"] = 90,
                ["6"] = 99.5,
                ["21"] = 109,
                ["33"] = 118.5,
                ["16"] = 128,
                ["4"] = 137.5,
                ["23"] = 147,
                ["35"] = 156.5,
                ["14"] = 166,
                ["2"] = 175.5,
                ["0"] = 185,
                ["28"] = 194.5,
                ["9"] = 204,
                ["26"] = 213.5,
                ["30"] = 223,
                ["11"] = 232.5,
                ["7"] = 242,
                ["20"] = 251.5,
                ["32"] = 261,
                ["17"] = 270.5,
                ["5"] = 280,
                ["22"] = 289.5,
                ["34"] = 299,
                ["15"] = 308.5,
                ["3"] = 318,
                ["21"] = 327.5,
                ["36"] = 337,
                ["13"] = 346.5,
                ["1"] = 356
            };
            
            foreach (var pocket in rNumbers.OrderBy(x=> x.Value))
            {
                if (randomNumber < pocket.Value)
                {
                    for (var i = 0; i < betNumbers.Count; i++)
                    {
                        if (pocket.Key == betNumbers[i].Item1)
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 36);
                        }
                        if ((pocket.Key == "1" || pocket.Key == "3" || pocket.Key == "5" || pocket.Key == "7" || pocket.Key == "9" || pocket.Key == "11" ||
                            pocket.Key == "13" || pocket.Key == "15" || pocket.Key == "17" || pocket.Key == "19" || pocket.Key == "21" || pocket.Key == "23"
                            || pocket.Key == "25" || pocket.Key == "27" || pocket.Key == "29" || pocket.Key == "31" || pocket.Key == "33" || pocket.Key == "35") 
                            && betNumbers[i].Item1 == "Odd")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 2);
                        }
                        if ((pocket.Key == "2" || pocket.Key == "4" || pocket.Key == "6" || pocket.Key == "8" || pocket.Key == "10" || pocket.Key == "12" ||
                            pocket.Key == "14" || pocket.Key == "16" || pocket.Key == "18" || pocket.Key == "20" || pocket.Key == "22" || pocket.Key == "24"
                            || pocket.Key == "26" || pocket.Key == "28" || pocket.Key == "30" || pocket.Key == "32" || pocket.Key == "34" || pocket.Key == "36")
                            && betNumbers[i].Item1 == "Even")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 2);
                        }
                        if ((pocket.Key == "1" || pocket.Key == "3" || pocket.Key == "5" || pocket.Key == "7" || pocket.Key == "9" || pocket.Key == "12" ||
            pocket.Key == "14" || pocket.Key == "16" || pocket.Key == "18" || pocket.Key == "19" || pocket.Key == "21" || pocket.Key == "23"
    || pocket.Key == "25" || pocket.Key == "27" || pocket.Key == "30" || pocket.Key == "32" || pocket.Key == "34" || pocket.Key == "36")
    && betNumbers[i].Item1 == "Red")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 2);
                        }
                        if ((pocket.Key == "2" || pocket.Key == "4" || pocket.Key == "6" || pocket.Key == "8" || pocket.Key == "10" || pocket.Key == "11" ||
    pocket.Key == "13" || pocket.Key == "15" || pocket.Key == "17" || pocket.Key == "20" || pocket.Key == "22" || pocket.Key == "24"
    || pocket.Key == "26" || pocket.Key == "28" || pocket.Key == "29" || pocket.Key == "31" || pocket.Key == "33" || pocket.Key == "35")
    && betNumbers[i].Item1 == "Black")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 2);
                        }
                        if ((pocket.Key == "1" || pocket.Key == "2" || pocket.Key == "3" || pocket.Key == "4" || pocket.Key == "5" || pocket.Key == "6" ||
    pocket.Key == "7" || pocket.Key == "8" || pocket.Key == "9" || pocket.Key == "10" || pocket.Key == "11" || pocket.Key == "12"
    || pocket.Key == "13" || pocket.Key == "14" || pocket.Key == "15" || pocket.Key == "16" || pocket.Key == "17" || pocket.Key == "18")
    && betNumbers[i].Item1 == "1-18")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 2);
                        }
                        if ((pocket.Key == "19" || pocket.Key == "20" || pocket.Key == "21" || pocket.Key == "22" || pocket.Key == "23" || pocket.Key == "24" ||
    pocket.Key == "25" || pocket.Key == "26" || pocket.Key == "27" || pocket.Key == "28" || pocket.Key == "29" || pocket.Key == "30"
    || pocket.Key == "31" || pocket.Key == "32" || pocket.Key == "33" || pocket.Key == "34" || pocket.Key == "35" || pocket.Key == "36")
    && betNumbers[i].Item1 == "19-36")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 2);
                        }
                        if ((pocket.Key == "1" || pocket.Key == "2" || pocket.Key == "3" || pocket.Key == "4" || pocket.Key == "5" || pocket.Key == "6" ||
pocket.Key == "7" || pocket.Key == "8" || pocket.Key == "9" || pocket.Key == "10" || pocket.Key == "11" || pocket.Key == "12")
&& betNumbers[i].Item1 == "1st 12")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 3);
                        }
                        if ((pocket.Key == "13" || pocket.Key == "14" || pocket.Key == "15" || pocket.Key == "16" || pocket.Key == "17" || pocket.Key == "18" || 
                            pocket.Key == "19" || pocket.Key == "20" || pocket.Key == "21" || pocket.Key == "22" || pocket.Key == "23" || pocket.Key == "24")
&& betNumbers[i].Item1 == "2nd 12")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 3);
                        }
                        if (( pocket.Key == "25" || pocket.Key == "26" || pocket.Key == "27" || pocket.Key == "28" || pocket.Key == "29" || pocket.Key == "30"
|| pocket.Key == "31" || pocket.Key == "32" || pocket.Key == "33" || pocket.Key == "34" || pocket.Key == "35" || pocket.Key == "36")
&& betNumbers[i].Item1 == "3rd 12")
                        {
                            Chips = Chips + (betNumbers[i].Item2 * 3);
                        }
                    }
                    Debug.WriteLine(pocket.Key);
                    Debug.WriteLine(randomNumber);
                    Debug.WriteLine(winnings);
                    break;
                }
            }
            betNumbers.Clear();

        }
        public void Button_click(object sender, EventArgs e)
        { 
            Button clickedButt = (Button)sender;
            string ButtText = clickedButt.Text;
            if ((clickedButt != null) && (txtBetAmount.Text != "") && (Int32.TryParse(txtBetAmount.Text, out int jimm)) && (Convert.ToInt32(txtBetAmount.Text) > 0))
            {
                if(Int32.TryParse(clickedButt.Text, out int value))
                {
                    betNumbers.Add((ButtText, Convert.ToInt32(txtBetAmount.Text)));
                    Chips = Chips - Convert.ToInt32(txtBetAmount.Text);
                }
                else if (ButtText.Contains('-'))
                {
                    betNumbers.Add((ButtText, Convert.ToInt32(txtBetAmount.Text)));
                    Chips = Chips - Convert.ToInt32(txtBetAmount.Text);
                }
                else if (ButtText.Contains(' '))
                {
                    betNumbers.Add((ButtText, Convert.ToInt32(txtBetAmount.Text)));
                    Chips = Chips - Convert.ToInt32(txtBetAmount.Text);
                }
                else if (ButtText.Contains('e'))
                {
                    betNumbers.Add((ButtText, Convert.ToInt32(txtBetAmount.Text)));
                    Chips = Chips - Convert.ToInt32(txtBetAmount.Text);
                }
                else if (ButtText.Contains('a'))
                {
                    betNumbers.Add((ButtText, Convert.ToInt32(txtBetAmount.Text)));
                    Chips = Chips - Convert.ToInt32(txtBetAmount.Text);
                }
                else if (ButtText.Contains('O'))
                {
                    betNumbers.Add((ButtText, Convert.ToInt32(txtBetAmount.Text)));
                    Chips = Chips - Convert.ToInt32(txtBetAmount.Text);
                }
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void roulette_FormClosed(object sender, FormClosedEventArgs e)
        {
            DatabaseActions databaseActions = new DatabaseActions();
            if (Program.online)
            {
                databaseActions.Set_User_Chips(Chips);
            }
            Program.chips = (Chips);
            MenuForm.RefreshValues();
            MenuForm.Show();
        }
        /*
public void btn1_Click(object sender, EventArgs e)
{
  btn1amt = Convert.ToInt32(txtBetAmount.Text);
}
public void btn2_Click(object sender, EventArgs e)
{
  btn2amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn3_Click(object sender, EventArgs e)
{
  btn3amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn4_Click(object sender, EventArgs e)
{
  btn4amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn5_Click(object sender, EventArgs e)
{
  btn5amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn6_Click(object sender, EventArgs e)
{
  btn6amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn7_Click(object sender, EventArgs e)
{
  btn7amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn8_Click(object sender, EventArgs e)
{
  btn8amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn9_Click(object sender, EventArgs e)
{
  btn9amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn10_Click(object sender, EventArgs e)
{
  btn10amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn11_Click(object sender, EventArgs e)
{
  btn11amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn12_Click(object sender, EventArgs e)
{
  btn12amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn13_Click(object sender, EventArgs e)
{
  btn13amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn14_Click(object sender, EventArgs e)
{
  btn14amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn15_Click(object sender, EventArgs e)
{
  btn15amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn16_Click(object sender, EventArgs e)
{
  btn16amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn17_Click(object sender, EventArgs e)
{
  btn17amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn18_Click(object sender, EventArgs e)
{
  btn18amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn19_Click(object sender, EventArgs e)
{
  btn19amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn20_Click(object sender, EventArgs e)
{
  btn20amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn21_Click(object sender, EventArgs e)
{
  btn21amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn22_Click(object sender, EventArgs e)
{
  btn22amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn23_Click(object sender, EventArgs e)
{
  btn23amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn24_Click(object sender, EventArgs e)
{
  btn24amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn25_Click(object sender, EventArgs e)
{
  btn25amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn26_Click(object sender, EventArgs e)
{
  btn26amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn27_Click(object sender, EventArgs e)
{
  btn27amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn28_Click(object sender, EventArgs e)
{
  btn28amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn29_Click(object sender, EventArgs e)
{
  btn29amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn30_Click(object sender, EventArgs e)
{
  btn30amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn31_Click(object sender, EventArgs e)
{
  btn31amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn32_Click(object sender, EventArgs e)
{
  btn32amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn33_Click(object sender, EventArgs e)
{
  btn33amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn34_Click(object sender, EventArgs e)
{
  btn34amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn35_Click(object sender, EventArgs e)
{
  btn35amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn36_Click(object sender, EventArgs e)
{
  btn36amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn0_Click(object sender, EventArgs e)
{
  btn0amt = Convert.ToInt32(txtBetAmount.Text);
}

public void btn00_Click(object sender, EventArgs e)
{
  btn00amt = Convert.ToInt32(txtBetAmount.Text);
}
*/
    }

}
