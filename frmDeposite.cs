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
    public partial class frmDeposite : Form
    {

        private clsClient _Client;


        public frmDeposite(clsClient Client)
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


        private void _PerformDeposite()
        {
            _Client.AmountBalance = _Client.AmountBalance + Convert.ToDouble(txtDepositeAmount.Text);
            _Client.UpdateAmountBalance();
            MessageBox.Show($"Transaction performed successfully. your Amount Balance is {_Client.AmountBalance}", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblAmountBalance.Text = Convert.ToString(_Client.AmountBalance);
            txtDepositeAmount.Clear();
        }


        private void frmDeposite_Load(object sender, EventArgs e)
        {
            _RefreshAmountBalance();
        }


        private bool _Validations()
        {
            double depositAmount = 0;

            if (string.IsNullOrWhiteSpace(txtDepositeAmount.Text))
            {

                MessageBox.Show("Please enter Deposite amount !!", "ALert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else if (double.TryParse(txtDepositeAmount.Text, out depositAmount) && depositAmount < 0)
            {

                MessageBox.Show("Please enter Deposite amount greater than Zero !!", "ALert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else
            {

                return true;
            }

        }


        private void btnDeposite_Click(object sender, EventArgs e)
        {
            double depositAmount = 0;

            if (_Validations( ))
            {

                if (MessageBox.Show("Are you sure you want to perform this transaction", "Withdraw", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    if (_Client.AmountBalance > Convert.ToDouble(txtDepositeAmount.Text))
                    {

                        _PerformDeposite();
                    }
                    else
                    {

                        MessageBox.Show("The amount exceeds your balance, make another choice...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }




    }
}
