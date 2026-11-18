namespace Ivy_C__SDEV_Final.Forms
{
    partial class Slots
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Slots));
            this.MainMenuButton = new System.Windows.Forms.Button();
            this.MoneyLabel = new System.Windows.Forms.Label();
            this.MoneySlider = new System.Windows.Forms.TrackBar();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.ListOfIcons = new System.Windows.Forms.ImageList(this.components);
            this.Background = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.SlotUISliderDownDown = new System.Windows.Forms.TrackBar();
            this.Lever = new System.Windows.Forms.PictureBox();
            this.LeverAnimation = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.MoneySlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Background)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SlotUISliderDownDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Lever)).BeginInit();
            this.SuspendLayout();
            // 
            // MainMenuButton
            // 
            this.MainMenuButton.BackColor = System.Drawing.SystemColors.Control;
            this.MainMenuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MainMenuButton.Location = new System.Drawing.Point(13, 13);
            this.MainMenuButton.Name = "MainMenuButton";
            this.MainMenuButton.Size = new System.Drawing.Size(75, 23);
            this.MainMenuButton.TabIndex = 0;
            this.MainMenuButton.Text = "Main Menu";
            this.MainMenuButton.UseVisualStyleBackColor = false;
            this.MainMenuButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // MoneyLabel
            // 
            this.MoneyLabel.AutoSize = true;
            this.MoneyLabel.BackColor = System.Drawing.SystemColors.Control;
            this.MoneyLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MoneyLabel.Location = new System.Drawing.Point(329, 18);
            this.MoneyLabel.Name = "MoneyLabel";
            this.MoneyLabel.Size = new System.Drawing.Size(50, 15);
            this.MoneyLabel.TabIndex = 1;
            this.MoneyLabel.Text = "Chips - $";
            this.MoneyLabel.Click += new System.EventHandler(this.label1_Click);
            // 
            // MoneySlider
            // 
            this.MoneySlider.BackColor = System.Drawing.SystemColors.Control;
            this.MoneySlider.Location = new System.Drawing.Point(140, 323);
            this.MoneySlider.Maximum = 200;
            this.MoneySlider.Minimum = 5;
            this.MoneySlider.Name = "MoneySlider";
            this.MoneySlider.Size = new System.Drawing.Size(104, 45);
            this.MoneySlider.TabIndex = 3;
            this.MoneySlider.Value = 5;
            this.MoneySlider.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pictureBox1.Location = new System.Drawing.Point(60, 149);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pictureBox2.Location = new System.Drawing.Point(154, 149);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(75, 75);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pictureBox3.Location = new System.Drawing.Point(249, 149);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(75, 75);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 6;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // ListOfIcons
            // 
            this.ListOfIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ListOfIcons.ImageStream")));
            this.ListOfIcons.TransparentColor = System.Drawing.Color.Transparent;
            this.ListOfIcons.Images.SetKeyName(0, "Bell.png");
            this.ListOfIcons.Images.SetKeyName(1, "Plum.png");
            this.ListOfIcons.Images.SetKeyName(2, "Cherry.png");
            this.ListOfIcons.Images.SetKeyName(3, "seven.png");
            this.ListOfIcons.Images.SetKeyName(4, "bar.png");
            this.ListOfIcons.Images.SetKeyName(5, "luck.png");
            this.ListOfIcons.Images.SetKeyName(6, "diamond.png");
            this.ListOfIcons.Images.SetKeyName(7, "lemon.png");
            this.ListOfIcons.Images.SetKeyName(8, "horshoe.png");
            // 
            // Background
            // 
            this.Background.Image = ((System.Drawing.Image)(resources.GetObject("Background.Image")));
            this.Background.Location = new System.Drawing.Point(-106, 34);
            this.Background.Name = "Background";
            this.Background.Size = new System.Drawing.Size(595, 334);
            this.Background.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.Background.TabIndex = 7;
            this.Background.TabStop = false;
            this.Background.Click += new System.EventHandler(this.Background_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // SlotUISliderDownDown
            // 
            this.SlotUISliderDownDown.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.SlotUISliderDownDown.Location = new System.Drawing.Point(383, 109);
            this.SlotUISliderDownDown.Maximum = 2;
            this.SlotUISliderDownDown.Name = "SlotUISliderDownDown";
            this.SlotUISliderDownDown.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.SlotUISliderDownDown.Size = new System.Drawing.Size(45, 180);
            this.SlotUISliderDownDown.TabIndex = 8;
            this.SlotUISliderDownDown.TickStyle = System.Windows.Forms.TickStyle.Both;
            this.SlotUISliderDownDown.Scroll += new System.EventHandler(this.SlotUISliderDownTypeType_Scroll);
            // 
            // Lever
            // 
            this.Lever.Image = global::Ivy_C__SDEV_Final.Properties.Resources.lever3;
            this.Lever.Location = new System.Drawing.Point(361, 109);
            this.Lever.Name = "Lever";
            this.Lever.Size = new System.Drawing.Size(100, 180);
            this.Lever.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Lever.TabIndex = 9;
            this.Lever.TabStop = false;
            this.Lever.Click += new System.EventHandler(this.Lever_Click_1);
            // 
            // LeverAnimation
            // 
            this.LeverAnimation.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("LeverAnimation.ImageStream")));
            this.LeverAnimation.TransparentColor = System.Drawing.Color.Transparent;
            this.LeverAnimation.Images.SetKeyName(0, "lever3.png");
            this.LeverAnimation.Images.SetKeyName(1, "lever2.png");
            this.LeverAnimation.Images.SetKeyName(2, "lever1.png");
            // 
            // Slots
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.Lever);
            this.Controls.Add(this.SlotUISliderDownDown);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.MoneySlider);
            this.Controls.Add(this.MoneyLabel);
            this.Controls.Add(this.MainMenuButton);
            this.Controls.Add(this.Background);
            this.Name = "Slots";
            this.Text = "SLOTS";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MoneySlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Background)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SlotUISliderDownDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Lever)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        private System.Windows.Forms.Button MainMenuButton;
        private System.Windows.Forms.Label MoneyLabel;
        private System.Windows.Forms.TrackBar MoneySlider;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.ImageList ListOfIcons;
        private System.Windows.Forms.PictureBox Background;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TrackBar SlotUISliderDownDown;
        private System.Windows.Forms.PictureBox Lever;
        private System.Windows.Forms.ImageList LeverAnimation;
    }
}