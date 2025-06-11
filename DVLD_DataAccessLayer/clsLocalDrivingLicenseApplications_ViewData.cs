using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsLocalDrivingLicenseApplications_ViewData
    {
        public static int AddNewLocalDrivingLicenseApplication_View(string className, string nationalNo,
            string fullName, DateTime applicationDate, int passedTestCount, string status)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = @"INSERT INTO LocalDrivingLicenseApplications_View 
                            (ClassName, NationalNo, FullName, ApplicationDate, PassedTestCount, Status)
                            VALUES (@ClassName, @NationalNo, @FullName, @ApplicationDate, 
                            @PassedTestCount, @Status);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClassName", className);
            command.Parameters.AddWithValue("@NationalNo", nationalNo);
            command.Parameters.AddWithValue("@FullName", fullName);
            command.Parameters.AddWithValue("@ApplicationDate", applicationDate);
            command.Parameters.AddWithValue("@PassedTestCount", passedTestCount);
            command.Parameters.AddWithValue("@Status", status);

            int LocalDrivingLicenseApplicationID = -1;

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    LocalDrivingLicenseApplicationID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return LocalDrivingLicenseApplicationID;
        }

        public static bool UpdateLocalDrivingLicenseApplication_View(int localDrivingLicenseApplicationID,
            string className, string nationalNo, string fullName, DateTime applicationDate,
            int passedTestCount, string status)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);

            string query = @"UPDATE LocalDrivingLicenseApplications_View 
                     SET ClassName = @ClassName, 
                         NationalNo = @NationalNo, 
                         FullName = @FullName, 
                         ApplicationDate = @ApplicationDate, 
                         PassedTestCount = @PassedTestCount, 
                         Status = @Status
                     WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ClassName", className);
            command.Parameters.AddWithValue("@NationalNo", nationalNo);
            command.Parameters.AddWithValue("@FullName", fullName);
            command.Parameters.AddWithValue("@ApplicationDate", applicationDate);
            command.Parameters.AddWithValue("@PassedTestCount", passedTestCount);
            command.Parameters.AddWithValue("@Status", status);

            int rowsAffected;

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected > 0;
        }

        public static bool GetLocalDrivingLicenseApplication_ViewById(int localDrivingLicenseApplicationID,
            ref string className, ref string nationalNo, ref string fullName,
            ref DateTime applicationDate, ref int passedTestCount, ref string status)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "SELECT * FROM LocalDrivingLicenseApplications_View WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    className = reader["ClassName"].ToString();
                    nationalNo = reader["NationalNo"].ToString();
                    fullName = reader["FullName"].ToString();
                    applicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    passedTestCount = Convert.ToInt32(reader["PassedTestCount"]);
                    status = reader["Status"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool GetLocalDrivingLicenseApplication_ViewByNationalNo(
            ref int localDrivingLicenseApplicationID, ref string className, string nationalNo,
            ref string fullName, ref DateTime applicationDate, ref int passedTestCount, ref string status)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "SELECT * FROM LocalDrivingLicenseApplications_View WHERE NationalNo = @NationalNo;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", nationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    localDrivingLicenseApplicationID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                    className = reader["ClassName"].ToString();
                    fullName = reader["FullName"].ToString();
                    applicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    passedTestCount = Convert.ToInt32(reader["PassedTestCount"]);
                    status = reader["Status"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool IsLocalDrivingLicenseApplication_ViewExist(string nationalNo)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "SELECT x = 1 FROM LocalDrivingLicenseApplications_View WHERE NationalNo = @NationalNo;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", nationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool IsLocalDrivingLicenseApplication_ViewExist(int localDrivingLicenseApplicationID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "SELECT x = 1 FROM LocalDrivingLicenseApplications_View WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static DataTable GetData()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "SELECT * FROM LocalDrivingLicenseApplications_View;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool DeleteLocalDrivingLicenseApplication_View(int localDrivingLicenseApplicationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "DELETE FROM LocalDrivingLicenseApplications_View WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected > 0;
        }

        public static int GetCount()
        {
            int count = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionstring);
            string query = "SELECT COUNT(*) FROM LocalDrivingLicenseApplications_View;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int parsedCount))
                {
                    count = parsedCount;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return count;
        }
    }
}