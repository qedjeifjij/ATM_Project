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
    public partial class frmMain : Form
    {

        private string _AccountNumber="";
        private clsClient _Client;

        public frmMain(string AccountNumber )
        {
            InitializeComponent();

            _AccountNumber = AccountNumber;
        }


        Form1 mainForm = Application.OpenForms["Form1"] as Form1;

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            mainForm.Clear();

            this.Close();
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form frm = new frmQuickWithdarw(_Client);
            frm.ShowDialog();
        }

        private void PBNormalWithdraw_Click(object sender, EventArgs e)
        {
            Form frm = new frmNormalWithDraw( _Client);
            frm.ShowDialog();
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            _Client = clsClient.Find(_AccountNumber);
        }

        private void PBDepoite_Click(object sender, EventArgs e)
        {

            Form frm = new frmDeposite(_Client);
            frm.ShowDialog();
        }

        private void PBCheckBalance_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Your Amount Balance is {_Client.AmountBalance}", "Check Your Amount Balance..", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
    }
}
