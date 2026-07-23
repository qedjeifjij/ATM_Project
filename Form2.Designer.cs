namespace ATM_Windows_Form
{
    partial class frmMain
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.PBlogout = new System.Windows.Forms.PictureBox();
            this.PBCheckBalance = new System.Windows.Forms.PictureBox();
            this.PBDepoite = new System.Windows.Forms.PictureBox();
            this.PBNormalWithdraw = new System.Windows.Forms.PictureBox();
            this.PBQuickWithdraw = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PBlogout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCheckBalance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBDepoite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBNormalWithdraw)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBQuickWithdraw)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 21F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(191, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 56);
            this.label1.TabIndex = 7;
            this.label1.Text = "Main Menue Screen";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(223, 31);
            this.label2.TabIndex = 8;
            this.label2.Text = "Quick Withdraw :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(435, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(245, 31);
            this.label3.TabIndex = 9;
            this.label3.Text = "Normal Withdraw :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 334);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 31);
            this.label4.TabIndex = 10;
            this.label4.Text = "Depsite : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(435, 334);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(207, 31);
            this.label5.TabIndex = 11;
            this.label5.Text = "Check Balance : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 485);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 31);
            this.label6.TabIndex = 12;
            this.label6.Text = "Logout : ";
            // 
            // PBlogout
            // 
            this.PBlogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBlogout.Image = global::ATM_Windows_Form.Properties.Resources.icons8_logout_80;
            this.PBlogout.Location = new System.Drawing.Point(257, 436);
            this.PBlogout.Name = "PBlogout";
            this.PBlogout.Size = new System.Drawing.Size(80, 80);
            this.PBlogout.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.PBlogout.TabIndex = 18;
            this.PBlogout.TabStop = false;
            this.PBlogout.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // PBCheckBalance
            // 
            this.PBCheckBalance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBCheckBalance.Image = global::ATM_Windows_Form.Properties.Resources.icons8_check_dollar_80;
            this.PBCheckBalance.Location = new System.Drawing.Point(709, 297);
            this.PBCheckBalance.Name = "PBCheckBalance";
            this.PBCheckBalance.Size = new System.Drawing.Size(80, 80);
            this.PBCheckBalance.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.PBCheckBalance.TabIndex = 17;
            this.PBCheckBalance.TabStop = false;
            this.PBCheckBalance.Click += new System.EventHandler(this.PBCheckBalance_Click);
            // 
            // PBDepoite
            // 
            this.PBDepoite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBDepoite.Image = global::ATM_Windows_Form.Properties.Resources.icons8_insert_money_68;
            this.PBDepoite.Location = new System.Drawing.Point(257, 297);
            this.PBDepoite.Name = "PBDepoite";
            this.PBDepoite.Size = new System.Drawing.Size(68, 68);
            this.PBDepoite.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.PBDepoite.TabIndex = 16;
            this.PBDepoite.TabStop = false;
            this.PBDepoite.Click += new System.EventHandler(this.PBDepoite_Click);
            // 
            // PBNormalWithdraw
            // 
            this.PBNormalWithdraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBNormalWithdraw.Image = global::ATM_Windows_Form.Properties.Resources.icons8_insert_mastercard_100;
            this.PBNormalWithdraw.Location = new System.Drawing.Point(709, 133);
            this.PBNormalWithdraw.Name = "PBNormalWithdraw";
            this.PBNormalWithdraw.Size = new System.Drawing.Size(100, 100);
            this.PBNormalWithdraw.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.PBNormalWithdraw.TabIndex = 15;
            this.PBNormalWithdraw.TabStop = false;
            this.PBNormalWithdraw.Click += new System.EventHandler(this.PBNormalWithdraw_Click);
            // 
            // PBQuickWithdraw
            // 
            this.PBQuickWithdraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBQuickWithdraw.Image = global::ATM_Windows_Form.Properties.Resources.icons8_insert_mastercard_100;
            this.PBQuickWithdraw.Location = new System.Drawing.Point(257, 133);
            this.PBQuickWithdraw.Name = "PBQuickWithdraw";
            this.PBQuickWithdraw.Size = new System.Drawing.Size(100, 100);
            this.PBQuickWithdraw.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.PBQuickWithdraw.TabIndex = 14;
            this.PBQuickWithdraw.TabStop = false;
            this.PBQuickWithdraw.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(857, 625);
            this.Controls.Add(this.PBlogout);
            this.Controls.Add(this.PBCheckBalance);
            this.Controls.Add(this.PBDepoite);
            this.Controls.Add(this.PBNormalWithdraw);
            this.Controls.Add(this.PBQuickWithdraw);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "frmMain";
            this.Text = "Main Screen";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PBlogout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCheckBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBDepoite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBNormalWithdraw)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBQuickWithdraw)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox PBQuickWithdraw;
        private System.Windows.Forms.PictureBox PBNormalWithdraw;
        private System.Windows.Forms.PictureBox PBDepoite;
        private System.Windows.Forms.PictureBox PBCheckBalance;
        private System.Windows.Forms.PictureBox PBlogout;
    }
}