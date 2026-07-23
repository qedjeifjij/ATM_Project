using ATMdataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_BussinessLayer
{
    public class clsClient
    {


        public string AccountNumber { get; set; }
        public string ClientName { get; set; }
        public string PinCode { get; set; }
        public string Phone { get; set; }
        public double AmountBalance { get; set; }

        public clsClient()
        {
            this.AccountNumber = "";
            this.ClientName = "";
            this.PinCode = "";
            this.Phone = "";
            this.AmountBalance = 0;
        }
        
        private clsClient(string AccountNumber, string ClientName,string PinCode, string Phone, double AmountBalance)
        {
            this.AccountNumber = AccountNumber;
            this.ClientName = ClientName;
            this.PinCode = PinCode;
            this.Phone = Phone;
            this.AmountBalance = AmountBalance;
        }



        public static clsClient Find(string AccountNumber)
        {
            try
            {
                string ClientName = "", PinCode = "", Phone = "";
                double AmountBalance = 0;


                bool isFound = clsATMdataAccesslayer.GetClientByAccountNumber(AccountNumber, ref PinCode, ref Phone, ref ClientName, ref AmountBalance);


                return isFound ? new clsClient(AccountNumber, ClientName, PinCode, Phone, AmountBalance) : null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public static bool IsExisted(string AccountNumber,string PinCode)
        {

            return clsATMdataAccesslayer.IsExisted(AccountNumber, PinCode);
        }



        public bool UpdateAmountBalance()
        {

                return clsATMdataAccesslayer.UpdateAmountBalance(this.AccountNumber, this.AmountBalance);
        }



    }
}
