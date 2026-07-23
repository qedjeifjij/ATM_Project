using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMdataAccessLayer
{
    public class clsATMdataAccesslayer
    {

        public static bool IsExisted(string AccountNumber, string PinCode)
        {
            bool isFounded = false;

            SqlConnection connection = new SqlConnection(clsATMdataAccesslayerSetting.ConnectionString);

            string query = "SELECT 1 FROM ATM WHERE AccountNumber = @AccountNumber AND PinCode = @PinCode";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            command.Parameters.AddWithValue("@PinCode", PinCode);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                isFounded = reader.HasRows;

                reader.Close();

            }
            catch (Exception ex)
            {

                isFounded = false;
            }
            finally
            {
                connection.Close();
            }

            return isFounded;
        }



        public static bool GetClientByAccountNumber(string AccountNumber, ref string PinCode, ref string Phone, ref string ClientName, ref double AmountBalance)
        {
            bool isFounded = false;


            SqlConnection connection = new SqlConnection(clsATMdataAccesslayerSetting.ConnectionString);

            string query = "SELECT * FROM ATM WHERE AccountNumber = @AccountNumber ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFounded = true;

                    // استخدام Convert.ToString() لتجنب NullReferenceException
                    PinCode = Convert.ToString(reader["PinCode"]);
                    ClientName = Convert.ToString(reader["ClientName"]);
                    Phone = reader["Phone"] != DBNull.Value ? Convert.ToString(reader["Phone"]) : "";

                    AmountBalance = Convert.ToDouble(reader["AccountBalance"]);
                }
            }
            catch (Exception ex)
            {
                // سجل الخطأ لمعرفة السبب الحقيقي للمشكلة
                isFounded = false;
            }



            return isFounded;
        }


        public static bool UpdateAmountBalance(string AccountNumber, double ACCOUNTBALANCE)
        {

            int rowAffected = 0;

            SqlConnection connection = new SqlConnection(clsATMdataAccesslayerSetting.ConnectionString);

            string query = "UPDATE ATM SET ACCOUNTBALANCE=@ACCOUNTBALANCE WHERE AccountNumber=@AccountNumber";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ACCOUNTBALANCE", ACCOUNTBALANCE);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

            try
            {
                connection.Open();

                rowAffected = command.ExecuteNonQuery();

            }
            catch(Exception ex)
            {

                return false;
            }
            finally
            {
                connection.Close();
            }

            return (rowAffected > 0);
        }







    }
}
    
    
    

    

