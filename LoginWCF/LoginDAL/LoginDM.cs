using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginDAL
{
    public class LoginDM
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public bool GetLoginDetails(string username,string password)
        {
            string GetLoginDetails_Proc = "GetUsers";
            bool isUserExist = false;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Getusers",con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName",username);
                    cmd.Parameters.AddWithValue("@UserPassword",password);
                    SqlParameter outputParameter = new SqlParameter();
                    outputParameter.ParameterName = "@IsUserExist";
                    outputParameter.SqlDbType = System.Data.SqlDbType.Bit;
                    outputParameter.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParameter);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    isUserExist = Convert.ToBoolean(outputParameter.Value);
                }
            }
            return isUserExist;
        }
    }
}