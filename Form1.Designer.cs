namespace CoinFlip
{
    partial class Form_coinFlip
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            lbl_coinFace = new Label();
            btn_FlipCoins = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.quarterhead;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(29, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(238, 257);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.quarterhead;
            pictureBox2.Location = new Point(273, 26);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(238, 257);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.quarterhead;
            pictureBox3.Location = new Point(517, 26);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(238, 257);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.quarterhead;
            pictureBox4.Location = new Point(761, 26);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(238, 257);
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.quarterhead;
            pictureBox5.Location = new Point(1005, 26);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(238, 257);
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // lbl_coinFace
            // 
            lbl_coinFace.AutoSize = true;
            lbl_coinFace.Location = new Point(29, 335);
            lbl_coinFace.Name = "lbl_coinFace";
            lbl_coinFace.Size = new Size(0, 15);
            lbl_coinFace.TabIndex = 5;
            lbl_coinFace.Click += lbl_coinFace_Click;
            // 
            // btn_FlipCoins
            // 
            btn_FlipCoins.Location = new Point(29, 366);
            btn_FlipCoins.Name = "btn_FlipCoins";
            btn_FlipCoins.Size = new Size(100, 42);
            btn_FlipCoins.TabIndex = 6;
            btn_FlipCoins.Text = "Flip Coins";
            btn_FlipCoins.UseVisualStyleBackColor = true;
            btn_FlipCoins.Click += btn_FlipCoins_Click;
            // 
            // Form_coinFlip
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1289, 489);
            Controls.Add(btn_FlipCoins);
            Controls.Add(lbl_coinFace);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form_coinFlip";
            Text = "Coin Flipper";
            Load += Form_coinFlip_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private Label lbl_coinFace;
        private Button btn_FlipCoins;
    }
}
