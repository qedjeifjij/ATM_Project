namespace ATM_Windows_Form
{
    partial class frmDeposite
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
            this.btnExit = new System.Windows.Forms.Button();
            this.lblAmountBalance = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnDeposite = new System.Windows.Forms.Button();
            this.txtDepositeAmount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.GhostWhite;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(473, 354);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(131, 47);
            this.btnExit.TabIndex = 21;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblAmountBalance
            // 
            this.lblAmountBalance.AutoSize = true;
            this.lblAmountBalance.Font = new System.Drawing.Font("Microsoft YaHei", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountBalance.Location = new System.Drawing.Point(517, 121);
            this.lblAmountBalance.Name = "lblAmountBalance";
            this.lblAmountBalance.Size = new System.Drawing.Size(26, 30);
            this.lblAmountBalance.TabIndex = 20;
            this.lblAmountBalance.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(237, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(273, 30);
            this.label3.TabIndex = 19;
            this.label3.Text = "Your Amount Balance is ";
            // 
            // btnDeposite
            // 
            this.btnDeposite.BackColor = System.Drawing.Color.GhostWhite;
            this.btnDeposite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeposite.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeposite.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeposite.Location = new System.Drawing.Point(211, 348);
            this.btnDeposite.Name = "btnDeposite";
            this.btnDeposite.Size = new System.Drawing.Size(172, 59);
            this.btnDeposite.TabIndex = 18;
            this.btnDeposite.Text = "Deposite";
            this.btnDeposite.UseVisualStyleBackColor = false;
            this.btnDeposite.Click += new System.EventHandler(this.btnDeposite_Click);
            // 
            // txtDepositeAmount
            // 
            this.txtDepositeAmount.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.txtDepositeAmount.Location = new System.Drawing.Point(507, 218);
            this.txtDepositeAmount.Name = "txtDepositeAmount";
            this.txtDepositeAmount.Size = new System.Drawing.Size(148, 34);
            this.txtDepositeAmount.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(128, 218);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(373, 30);
            this.label2.TabIndex = 16;
            this.label2.Text = "Enter a Positive Amount Number :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 21F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(276, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 56);
            this.label1.TabIndex = 15;
            this.label1.Text = "Deposite";
            // 
            // frmDeposite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblAmountBalance);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnDeposite);
            this.Controls.Add(this.txtDepositeAmount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmDeposite";
            this.Text = "Deposite Screen";
            this.Load += new System.EventHandler(this.frmDeposite_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblAmountBalance;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnDeposite;
        private System.Windows.Forms.TextBox txtDepositeAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}