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
    public partial class frmQuickWithdarw : Form
    {

        private clsClient _Client;

        public frmQuickWithdarw(clsClient Client)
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
            _Client.AmountBalance = _Client.AmountBalance - Convert.ToDouble(rb800.Tag);
            _Client.UpdateAmountBalance();
            MessageBox.Show($"Transaction performed successfully. your Amount Balance is {_Client.AmountBalance}","Confirm",MessageBoxButtons.OK,MessageBoxIcon.Information);
            lblAmountBalance.Text = Convert.ToString(_Client.AmountBalance);

        }
 


        private void rb800_MouseClick(object sender, MouseEventArgs e)
        {

           if( MessageBox.Show("Are you sure you want to perform this transaction", "Withdraw", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if(_Client.AmountBalance>Convert.ToDouble(rb800.Tag))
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



        private void frmQuickWithdarw_Load(object sender, EventArgs e)
        {
           _RefreshAmountBalance();

        }



        private void rbExist_CheckedChanged(object sender, EventArgs e)
        {
            this.Close();
        }




        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rb100_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
