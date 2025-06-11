using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public  class clsLicenseClassesData
    {
            public static int GetClassFees(int ID)
            {
                int fees = 0;
                string query = "SELECT ClassFees FROM LicenseClasses WHERE LicenseClassID = @ID";

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", ID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fees = Convert.ToInt32(reader["ClassFees"]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }

                return fees;
            
        }

    }
}
