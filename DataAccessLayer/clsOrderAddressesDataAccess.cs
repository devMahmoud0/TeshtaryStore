using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsOrderAddressesDataAccess
    {
        // This class is treated as a snapshot of the address; consequently, its data cannot be modified.

        public static bool GetOrderAddressByID(int OrderAddressID, ref int OrderID, ref int AddressID, ref string RecipientName,
            ref string PhoneNumber, ref string CountryName, ref string StateOrProvince, ref string City, ref string Street,
            ref string BuildingNumber, ref string ApartmentNumber, ref string PostalCode, ref string AddressDetails)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM OrderAddresses WHERE OrderAddressID = @OrderAddressID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderAddressID", OrderAddressID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    OrderID = (int)reader["OrderID"];
                    AddressID = (int)reader["AddressID"];
                    RecipientName = (string)reader["RecipientName"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    CountryName = (string)reader["CountryName"];
                    StateOrProvince = (string)reader["StateOrProvince"];
                    City = (string)reader["City"];
                    Street = (string)reader["Street"];
                    BuildingNumber = reader["BuildingNumber"] != DBNull.Value ? (string)reader["BuildingNumber"] : "";
                    ApartmentNumber = reader["ApartmentNumber"] != DBNull.Value ? (string)reader["ApartmentNumber"] : "";
                    PostalCode = reader["PostalCode"] != DBNull.Value ? (string)reader["PostalCode"] : "";
                    AddressDetails = reader["AddressDetails"] != DBNull.Value ? (string)reader["AddressDetails"] : "";
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetOrderAddressByOrderID(int OrderID, ref int OrderAddressID, ref int AddressID, ref string RecipientName,
            ref string PhoneNumber, ref string CountryName, ref string StateOrProvince, ref string City, ref string Street,
            ref string BuildingNumber, ref string ApartmentNumber, ref string PostalCode, ref string AddressDetails)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM OrderAddresses WHERE OrderID = @OrderID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderID", OrderID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    OrderAddressID = (int)reader["OrderAddressID"];
                    AddressID = (int)reader["AddressID"];
                    RecipientName = (string)reader["RecipientName"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    CountryName = (string)reader["CountryName"];
                    StateOrProvince = (string)reader["StateOrProvince"];
                    City = (string)reader["City"];
                    Street = (string)reader["Street"];
                    BuildingNumber = reader["BuildingNumber"] != DBNull.Value ? (string)reader["BuildingNumber"] : "";
                    ApartmentNumber = reader["ApartmentNumber"] != DBNull.Value ? (string)reader["ApartmentNumber"] : "";
                    PostalCode = reader["PostalCode"] != DBNull.Value ? (string)reader["PostalCode"] : "";
                    AddressDetails = reader["AddressDetails"] != DBNull.Value ? (string)reader["AddressDetails"] : "";
                }
                else
                {
                    // The record was not found
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewOrderAddress(int OrderID, int AddressID, string RecipientName, string PhoneNumber,
            string CountryName, string StateOrProvince, string City, string Street, string BuildingNumber,
            string ApartmentNumber, string PostalCode, string AddressDetails)
        {
            int OrderAddressID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO OrderAddresses (OrderID, AddressID, RecipientName, PhoneNumber, CountryName,
                StateOrProvince, City, Street, BuildingNumber, ApartmentNumber, PostalCode, AddressDetails)
                VALUES (@OrderID, @AddressID, @RecipientName, @PhoneNumber, @CountryName,
                @StateOrProvince, @City, @Street, @BuildingNumber, @ApartmentNumber,
                @PostalCode, @AddressDetails); SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderID", OrderID);
            command.Parameters.AddWithValue("@AddressID", AddressID);
            command.Parameters.AddWithValue("@RecipientName", RecipientName);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@StateOrProvince", StateOrProvince);
            command.Parameters.AddWithValue("@City", City);
            command.Parameters.AddWithValue("@Street", Street);
            command.Parameters.AddWithValue("@BuildingNumber", string.IsNullOrWhiteSpace(BuildingNumber) ? (object)DBNull.Value : BuildingNumber);
            command.Parameters.AddWithValue("@ApartmentNumber", string.IsNullOrWhiteSpace(ApartmentNumber) ? (object)DBNull.Value : ApartmentNumber);
            command.Parameters.AddWithValue("@PostalCode", string.IsNullOrWhiteSpace(PostalCode) ? (object)DBNull.Value : PostalCode);
            command.Parameters.AddWithValue("@AddressDetails", string.IsNullOrWhiteSpace(AddressDetails) ? (object)DBNull.Value : AddressDetails);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newOrderAddressID))
                {
                    OrderAddressID = newOrderAddressID;
                }
                else
                {
                    // Handle the case where the insert did not return a valid ID
                    OrderAddressID = -1;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                OrderAddressID = -1;
            }
            finally
            {
                connection.Close();
            }

            return OrderAddressID;
        }

        public static bool DeleteOrderAddress(int OrderAddressID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "DELETE FROM OrderAddresses WHERE OrderAddressID = @OrderAddressID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderAddressID", OrderAddressID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
                rowsAffected = 0;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static bool IsOrderAddressExists(int OrderAddressID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM OrderAddresses WHERE OrderAddressID = @OrderAddressID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderAddressID", OrderAddressID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                // console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static DataTable GetAllOrderAddresses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM OrderAddresses";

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
                // console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }


    }
}
