using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsAddressesDataAccess
    {
        public static bool GetAddressInfoByAddressID(int AddressID, ref int CustomerID, ref string RecipientName, ref string PhoneNumber,
            ref int CountryID, ref string StateOrProvince, ref string City, ref string Street, ref string BuildingNumber,
            ref string ApartmentNumber, ref string PostalCode, ref string AddressDetails, ref bool IsDefault, ref DateTime CreatedAt)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Addresses WHERE AddressID = @AddressID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AddressID", AddressID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    CustomerID = (int)reader["CustomerID"];
                    RecipientName = (string)reader["RecipientName"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    CountryID = (int)reader["CountryID"];
                    StateOrProvince = (string)reader["StateOrProvince"];
                    City = (string)reader["City"];
                    Street = (string)reader["Street"];
                    BuildingNumber = reader["BuildingNumber"] != DBNull.Value ? (string)reader["BuildingNumber"] : "";
                    ApartmentNumber = reader["ApartmentNumber"] != DBNull.Value ? (string)reader["ApartmentNumber"] : "";
                    PostalCode = reader["PostalCode"] != DBNull.Value ? (string)reader["PostalCode"] : "";
                    AddressDetails = reader["AddressDetails"] != DBNull.Value ? (string)reader["AddressDetails"] : "";
                    IsDefault = (bool)reader["IsDefault"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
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
                // Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewAddress(int CustomerID, string RecipientName, string PhoneNumber, int CountryID, string StateOrProvince,
            string City, string Street, string BuildingNumber, string ApartmentNumber, string PostalCode,
            string AddressDetails, bool IsDefault, DateTime CreatedAt)
        {
            int AddressID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Addresses (CustomerID, RecipientName, PhoneNumber, CountryID, StateOrProvince,
                            City, Street, BuildingNumber, ApartmentNumber, PostalCode, AddressDetails, IsDefault, CreatedAt)
                            VALUES (@CustomerID, @RecipientName, @PhoneNumber, @CountryID, @StateOrProvince,
                            @City, @Street, @BuildingNumber, @ApartmentNumber, @PostalCode,
                            @AddressDetails, @IsDefault, @CreatedAt);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);
            command.Parameters.AddWithValue("@RecipientName", RecipientName);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@StateOrProvince", StateOrProvince);
            command.Parameters.AddWithValue("@City", City);
            command.Parameters.AddWithValue("@Street", Street);

            if (string.IsNullOrEmpty(BuildingNumber))
            {
                command.Parameters.AddWithValue("@BuildingNumber", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@BuildingNumber", BuildingNumber);
            }

            if (string.IsNullOrEmpty(ApartmentNumber))
            {
                command.Parameters.AddWithValue("@ApartmentNumber", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@ApartmentNumber", ApartmentNumber);
            }

            if (string.IsNullOrEmpty(PostalCode))
            {
                command.Parameters.AddWithValue("@PostalCode", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@PostalCode", PostalCode);
            }

            if (string.IsNullOrEmpty(AddressDetails))
            {
                command.Parameters.AddWithValue("@AddressDetails", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@AddressDetails", AddressDetails);
            }

            command.Parameters.AddWithValue("@IsDefault", IsDefault);
            command.Parameters.AddWithValue("@CreatedAt", CreatedAt);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    AddressID = InsertedID;
                }
                else
                {
                    AddressID = -1; // Insertion failed
                }
            }
            catch (Exception ex)
            {
                AddressID = -1;
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return AddressID;
        }

        public static bool UpdateAddress(int AddressID, string RecipientName, string PhoneNumber, int CountryID, string StateOrProvince,
            string City, string Street, string BuildingNumber, string ApartmentNumber, string PostalCode,
            string AddressDetails, bool IsDefault)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Addresses
                            SET RecipientName = @RecipientName,
                                PhoneNumber = @PhoneNumber,
                                CountryID = @CountryID,
                                StateOrProvince = @StateOrProvince,
                                City = @City,
                                Street = @Street,
                                BuildingNumber = @BuildingNumber,
                                ApartmentNumber = @ApartmentNumber,
                                PostalCode = @PostalCode,
                                AddressDetails = @AddressDetails,
                                IsDefault = @IsDefault
                            WHERE AddressID = @AddressID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AddressID", AddressID);
            command.Parameters.AddWithValue("@RecipientName", RecipientName);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@StateOrProvince", StateOrProvince);
            command.Parameters.AddWithValue("@City", City);
            command.Parameters.AddWithValue("@Street", Street);

            if (string.IsNullOrEmpty(BuildingNumber))
            {
                command.Parameters.AddWithValue("@BuildingNumber", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@BuildingNumber", BuildingNumber);
            }

            if (string.IsNullOrEmpty(ApartmentNumber))
            {
                command.Parameters.AddWithValue("@ApartmentNumber", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@ApartmentNumber", ApartmentNumber);
            }

            if (string.IsNullOrEmpty(PostalCode))
            {
                command.Parameters.AddWithValue("@PostalCode", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@PostalCode", PostalCode);
            }

            if (string.IsNullOrEmpty(AddressDetails))
            {
                command.Parameters.AddWithValue("@AddressDetails", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@AddressDetails", AddressDetails);
            }

            command.Parameters.AddWithValue("@IsDefault", IsDefault);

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

        public static bool DeleteAddress(int AddressID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "DELETE FROM Addresses WHERE AddressID = @AddressID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AddressID", AddressID);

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

        public static bool SetDefaultAddress(int AddressID, int CustomerID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Addresses
                            SET IsDefault = 0
                            WHERE CustomerID = @CustomerID AND IsDefault = 1;

                            UPDATE Addresses
                            SET IsDefault = 1
                            WHERE AddressID = @AddressID;";


            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AddressID", AddressID);
            command.Parameters.AddWithValue("@CustomerID", CustomerID);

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

        public static bool UnsetDefaultAddress(int AddressID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Addresses
                            SET IsDefault = 0
                            WHERE AddressID = @AddressID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AddressID", AddressID);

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

        public static bool GetDefaultAddressByCustomerID(int CustomerID, ref int AddressID, ref string RecipientName, ref string PhoneNumber,
            ref int CountryID, ref string StateOrProvince, ref string City, ref string Street, ref string BuildingNumber,
            ref string ApartmentNumber, ref string PostalCode, ref string AddressDetails, ref bool IsDefault, ref DateTime CreatedAt)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * FROM Addresses
                            WHERE CustomerID = @CustomerID AND IsDefault = 1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    AddressID = (int)reader["AddressID"];
                    RecipientName = (string)reader["RecipientName"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    CountryID = (int)reader["CountryID"];
                    StateOrProvince = (string)reader["StateOrProvince"];
                    City = (string)reader["City"];
                    Street = (string)reader["Street"];
                    BuildingNumber = reader["BuildingNumber"] != DBNull.Value ? (string)reader["BuildingNumber"] : "";
                    ApartmentNumber = reader["ApartmentNumber"] != DBNull.Value ? (string)reader["ApartmentNumber"] : "";
                    PostalCode = reader["PostalCode"] != DBNull.Value ? (string)reader["PostalCode"] : "";
                    AddressDetails = reader["AddressDetails"] != DBNull.Value ? (string)reader["AddressDetails"] : "";
                    IsDefault = (bool)reader["IsDefault"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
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
                // Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static DataTable GetAllAddressesForCustomer(int CustomerID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Addresses WHERE CustomerID = @CustomerID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);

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
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool IsThereDefaultAddressForCustomer(int CustomerID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM Addresses WHERE CustomerID = @CustomerID AND IsDefault = 1;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
    }
}
