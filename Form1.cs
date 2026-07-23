using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ATM_BussinessLayer;
namespace ATM_Windows_Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int LoginFailed = 0;

        private void btnLogin_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtAccountNumber.Text) || string.IsNullOrWhiteSpace(txtPinCode.Text)) {

                MessageBox.Show("Please Enter your Account Number and PinCode", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string AccountNumber = txtAccountNumber.Text;
            string Pincode = txtPinCode.Text;

            if (clsClient.IsExisted(AccountNumber, Pincode))
            {
                Form frm = new frmMain(AccountNumber);
                frm.ShowDialog();

            }
            else
            {
                LoginFailed++;
                MessageBox.Show("Login Failed", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (LoginFailed == 3)
                {
                    this.Close();
                }

            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (txtPinCode.UseSystemPasswordChar)
            {
                txtPinCode.UseSystemPasswordChar = false;
            }
            else
            {
                txtPinCode.UseSystemPasswordChar = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPinCode.UseSystemPasswordChar = true;

        }

        public void Clear()
        {
            txtAccountNumber.Clear();
            txtPinCode.Clear();
        }
    }
}
