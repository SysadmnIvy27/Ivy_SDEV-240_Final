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
            this.SlotUISliderDownDown = new System.Windows.Forms.TrackBar();
            this.ListOfIcons = new System.Windows.Forms.ImageList(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.LeverAnimation = new System.Windows.Forms.ImageList(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.Lever = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Background = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.SlotUISliderDownDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Lever)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Background)).BeginInit();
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
            this.MoneyLabel.Location = new System.Drawing.Point(1202, 9);
            this.MoneyLabel.Name = "MoneyLabel";
            this.MoneyLabel.Size = new System.Drawing.Size(50, 15);
            this.MoneyLabel.TabIndex = 1;
            this.MoneyLabel.Text = "Chips - $";
            this.MoneyLabel.Click += new System.EventHandler(this.label1_Click);
            // 
            // SlotUISliderDownDown
            // 
            this.SlotUISliderDownDown.BackColor = System.Drawing.SystemColors.Control;
            this.SlotUISliderDownDown.Location = new System.Drawing.Point(402, 396);
            this.SlotUISliderDownDown.Maximum = 200;
            this.SlotUISliderDownDown.Minimum = 5;
            this.SlotUISliderDownDown.Name = "SlotUISliderDownDown";
            this.SlotUISliderDownDown.Size = new System.Drawing.Size(333, 45);
            this.SlotUISliderDownDown.TabIndex = 3;
            this.SlotUISliderDownDown.Value = 5;
            this.SlotUISliderDownDown.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // ListOfIcons
            // 
            this.ListOfIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ListOfIcons.ImageStream")));
            this.ListOfIcons.TransparentColor = System.Drawing.Color.Transparent;
            this.ListOfIcons.Images.SetKeyName(0, "diamond.png");
            this.ListOfIcons.Images.SetKeyName(1, "lemon.png");
            this.ListOfIcons.Images.SetKeyName(2, "horshoe.png");
            this.ListOfIcons.Images.SetKeyName(3, "seven.png");
            this.ListOfIcons.Images.SetKeyName(4, "bar.png");
            this.ListOfIcons.Images.SetKeyName(5, "luck.png");
            this.ListOfIcons.Images.SetKeyName(6, "Bell.png");
            this.ListOfIcons.Images.SetKeyName(7, "Plum.png");
            this.ListOfIcons.Images.SetKeyName(8, "Cherry.png");
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // LeverAnimation
            // 
            this.LeverAnimation.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.LeverAnimation.ImageSize = new System.Drawing.Size(16, 16);
            this.LeverAnimation.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(1131, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "Chips - $";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::Ivy_C__SDEV_Final.Properties.Resources.BackArrow;
            this.pictureBox4.Location = new System.Drawing.Point(13, 9);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(100, 84);
            this.pictureBox4.TabIndex = 11;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // Lever
            // 
            this.Lever.Image = global::Ivy_C__SDEV_Final.Properties.Resources.lever3;
            this.Lever.Location = new System.Drawing.Point(734, 106);
            this.Lever.Name = "Lever";
            this.Lever.Size = new System.Drawing.Size(143, 287);
            this.Lever.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Lever.TabIndex = 9;
            this.Lever.TabStop = false;
            this.Lever.Click += new System.EventHandler(this.Lever_Click_1);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pictureBox3.Location = new System.Drawing.Point(624, 204);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(75, 75);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 6;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pictureBox2.Location = new System.Drawing.Point(530, 204);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(75, 75);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pictureBox1.Location = new System.Drawing.Point(436, 204);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Background
            // 
            this.Background.Image = global::Ivy_C__SDEV_Final.Properties.Resources.SlotsBackground;
            this.Background.Location = new System.Drawing.Point(269, 87);
            this.Background.Name = "Background";
            this.Background.Size = new System.Drawing.Size(595, 334);
            this.Background.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.Background.TabIndex = 7;
            this.Background.TabStop = false;
            this.Background.Click += new System.EventHandler(this.Background_Click);
            // 
            // Slots
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Lever);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.SlotUISliderDownDown);
            this.Controls.Add(this.MoneyLabel);
            this.Controls.Add(this.MainMenuButton);
            this.Controls.Add(this.Background);
            this.Name = "Slots";
            this.Text = "SLOTS";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Slots_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SlotUISliderDownDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Lever)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Background)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        private System.Windows.Forms.Button MainMenuButton;
        private System.Windows.Forms.Label MoneyLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.ImageList ListOfIcons;
        private System.Windows.Forms.PictureBox Background;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TrackBar SlotUISliderDownDown;
        private System.Windows.Forms.PictureBox Lever;
        private System.Windows.Forms.ImageList LeverAnimation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox4;
    }
}