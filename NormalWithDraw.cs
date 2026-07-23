using ATM_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM_Windows_Form
{
    public partial class frmNormalWithDraw : Form
    {

        private clsClient _Client;

        public frmNormalWithDraw(clsClient Client)
        {
            InitializeComponent();

            _Client = Client;
        }


        private void _RefreshAmountBalance()
        {
            if (_Client != null)
            {
                lblAmountBalance.Text = Convert.ToString(_Client.AmountBalance);
            }
            else
            {
                MessageBox.Show("Account not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void _PerformWithdarw()
        {
            _Client.AmountBalance = _Client.AmountBalance - Convert.ToDouble(txtWithdrawAmount.Text);
            _Client.UpdateAmountBalance();
            MessageBox.Show($"Transaction performed successfully. your Amount Balance is {_Client.AmountBalance}", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblAmountBalance.Text = Convert.ToString(_Client.AmountBalance);
            txtWithdrawAmount.Clear();
        }


        private bool _Validations()
        {
            double depositAmount = 0;

            if (string.IsNullOrWhiteSpace(txtWithdrawAmount.Text)){


                MessageBox.Show("Please enter Withdarw amount !!", "ALert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else if(double.TryParse(txtWithdrawAmount.Text, out depositAmount) && depositAmount < 0)
            {
                MessageBox.Show("Please enter Withdarw amount greater than Zero !!", "ALert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;

            }
            else if (Convert.ToDouble(txtWithdrawAmount.Text) % 5 != 0)
            {
                MessageBox.Show("Enter an amount multiple of 5's", "ALert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else
            {
                return true;
            }



        }


        private void btnWithdraw_Click(object sender, EventArgs e)
        {

            if (_Validations())
            {

                if (MessageBox.Show("Are you sure you want to perform this transaction", "Withdraw", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    if (_Client.AmountBalance > Convert.ToDouble(txtWithdrawAmount.Text))
                    {

                        _PerformWithdarw();
                    }
                    else
                    {

                        MessageBox.Show("The amount exceeds your balance, make another choice...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                }

            }

        }



        private void frmNormalWithDraw_Load(object sender, EventArgs e)
        {
            _RefreshAmountBalance();
        }



        private void btnExit_Click(object sender, EventArgs e)
        {

            this.Close();
        }



    }
}
