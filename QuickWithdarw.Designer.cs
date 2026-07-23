namespace ATM_Windows_Form
{
    partial class frmQuickWithdarw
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rb800 = new System.Windows.Forms.RadioButton();
            this.rb600 = new System.Windows.Forms.RadioButton();
            this.rb400 = new System.Windows.Forms.RadioButton();
            this.rb200 = new System.Windows.Forms.RadioButton();
            this.rb100 = new System.Windows.Forms.RadioButton();
            this.rbExist = new System.Windows.Forms.RadioButton();
            this.rb50 = new System.Windows.Forms.RadioButton();
            this.rb20 = new System.Windows.Forms.RadioButton();
            this.lblAmountBalance = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 21F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(210, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(364, 56);
            this.label1.TabIndex = 8;
            this.label1.Text = "Quick Withdraw";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(259, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 31);
            this.label2.TabIndex = 9;
            this.label2.Text = "Your balance is : ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rb800);
            this.groupBox1.Controls.Add(this.rb600);
            this.groupBox1.Controls.Add(this.rb400);
            this.groupBox1.Controls.Add(this.rb200);
            this.groupBox1.Controls.Add(this.rb100);
            this.groupBox1.Controls.Add(this.rbExist);
            this.groupBox1.Controls.Add(this.rb50);
            this.groupBox1.Controls.Add(this.rb20);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.groupBox1.Location = new System.Drawing.Point(56, 182);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(692, 397);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Choose Amount : ";
            // 
            // rb800
            // 
            this.rb800.AutoSize = true;
            this.rb800.Location = new System.Drawing.Point(49, 303);
            this.rb800.Name = "rb800";
            this.rb800.Size = new System.Drawing.Size(77, 33);
            this.rb800.TabIndex = 16;
            this.rb800.Tag = "800";
            this.rb800.Text = "800";
            this.rb800.UseVisualStyleBackColor = true;
            this.rb800.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // rb600
            // 
            this.rb600.AutoSize = true;
            this.rb600.Location = new System.Drawing.Point(247, 223);
            this.rb600.Name = "rb600";
            this.rb600.Size = new System.Drawing.Size(77, 33);
            this.rb600.TabIndex = 15;
            this.rb600.Tag = "600";
            this.rb600.Text = "600";
            this.rb600.UseVisualStyleBackColor = true;
            this.rb600.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // rb400
            // 
            this.rb400.AutoSize = true;
            this.rb400.Location = new System.Drawing.Point(49, 223);
            this.rb400.Name = "rb400";
            this.rb400.Size = new System.Drawing.Size(77, 33);
            this.rb400.TabIndex = 14;
            this.rb400.Tag = "400";
            this.rb400.Text = "400";
            this.rb400.UseVisualStyleBackColor = true;
            this.rb400.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // rb200
            // 
            this.rb200.AutoSize = true;
            this.rb200.Location = new System.Drawing.Point(247, 143);
            this.rb200.Name = "rb200";
            this.rb200.Size = new System.Drawing.Size(77, 33);
            this.rb200.TabIndex = 13;
            this.rb200.Tag = "200";
            this.rb200.Text = "200";
            this.rb200.UseVisualStyleBackColor = true;
            this.rb200.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // rb100
            // 
            this.rb100.AutoSize = true;
            this.rb100.Location = new System.Drawing.Point(49, 143);
            this.rb100.Name = "rb100";
            this.rb100.Size = new System.Drawing.Size(77, 33);
            this.rb100.TabIndex = 12;
            this.rb100.Tag = "100";
            this.rb100.Text = "100";
            this.rb100.UseVisualStyleBackColor = true;
            this.rb100.CheckedChanged += new System.EventHandler(this.rb100_CheckedChanged);
            this.rb100.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // rbExist
            // 
            this.rbExist.AutoSize = true;
            this.rbExist.Location = new System.Drawing.Point(247, 303);
            this.rbExist.Name = "rbExist";
            this.rbExist.Size = new System.Drawing.Size(89, 33);
            this.rbExist.TabIndex = 11;
            this.rbExist.Text = "Exist";
            this.rbExist.UseVisualStyleBackColor = true;
            this.rbExist.CheckedChanged += new System.EventHandler(this.rbExist_CheckedChanged);
            // 
            // rb50
            // 
            this.rb50.AutoSize = true;
            this.rb50.Location = new System.Drawing.Point(247, 63);
            this.rb50.Name = "rb50";
            this.rb50.Size = new System.Drawing.Size(64, 33);
            this.rb50.TabIndex = 10;
            this.rb50.Tag = "50";
            this.rb50.Text = "50";
            this.rb50.UseVisualStyleBackColor = true;
            this.rb50.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // rb20
            // 
            this.rb20.AutoSize = true;
            this.rb20.Location = new System.Drawing.Point(49, 63);
            this.rb20.Name = "rb20";
            this.rb20.Size = new System.Drawing.Size(64, 33);
            this.rb20.TabIndex = 9;
            this.rb20.Tag = "20";
            this.rb20.Text = "20";
            this.rb20.UseVisualStyleBackColor = true;
            this.rb20.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rb800_MouseClick);
            // 
            // lblAmountBalance
            // 
            this.lblAmountBalance.AutoSize = true;
            this.lblAmountBalance.Location = new System.Drawing.Point(485, 133);
            this.lblAmountBalance.Name = "lblAmountBalance";
            this.lblAmountBalance.Size = new System.Drawing.Size(18, 20);
            this.lblAmountBalance.TabIndex = 12;
            this.lblAmountBalance.Text = "0";
            // 
            // frmQuickWithdarw
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(800, 629);
            this.Controls.Add(this.lblAmountBalance);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmQuickWithdarw";
            this.Text = "QuickWithdarw";
            this.Load += new System.EventHandler(this.frmQuickWithdarw_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rb800;
        private System.Windows.Forms.RadioButton rb600;
        private System.Windows.Forms.RadioButton rb400;
        private System.Windows.Forms.RadioButton rb200;
        private System.Windows.Forms.RadioButton rb100;
        private System.Windows.Forms.RadioButton rbExist;
        private System.Windows.Forms.RadioButton rb50;
        private System.Windows.Forms.RadioButton rb20;
        private System.Windows.Forms.Label lblAmountBalance;
    }
}