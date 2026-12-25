using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class clsCartsDataAccess
    {
        /*
            Value      	Status  	Meaning
              1	         Active	      The cart is open and the customer can still add, edit, or remove items.
              2	         CheckedOut	  The cart has been converted into an order.
              3	         Abandoned	  The customer left the cart without completing the purchase for a period of time.
         */

        public static bool GetCartInfoByCartID(int CartID, ref int CustomerID,ref byte Status, ref DateTime CreatedAt, ref DateTime UpdatedAt)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Carts WHERE CartID = @CartID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CartID", CartID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    CustomerID = (int)reader["CustomerID"];
                    Status = (byte)reader["Status"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
                    UpdatedAt = (DateTime)reader["UpdatedAt"];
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

        public static DataTable GetCartsByCustomerID(int CustomerID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Carts WHERE CustomerID = @CustomerID ORDER BY CreatedAt DESC;";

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
                // console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool GetActiveCartByCustomerID(int CustomerID, ref int CartID, ref DateTime CreatedAt, ref DateTime UpdatedAt)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Carts WHERE CustomerID = @CustomerID AND Status = 1;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    CartID = (int)reader["CartID"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
                    UpdatedAt = (DateTime)reader["UpdatedAt"];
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

        public static int AddNewCart(int CustomerID, byte Status, DateTime CreatedAt, DateTime UpdatedAt)
        {
            int CartID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Carts (CustomerID, Status, CreatedAt, UpdatedAt)
                            VALUES (@CustomerID, @Status, @CreatedAt, @UpdatedAt);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@CreatedAt", CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    CartID = InsertedID;
                }
                else
                {
                    CartID = -1; // Insertion failed
                }
            }
            catch (Exception ex)
            {
                CartID = -1;
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return CartID;
        }

        public static bool UpdateCart(int CartID, int CustomerID, byte Status, DateTime UpdatedAt)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Carts
                            SET CustomerID = @CustomerID,
                                Status = @Status,
                                UpdatedAt = @UpdatedAt
                            WHERE CartID = @CartID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CartID", CartID);
            command.Parameters.AddWithValue("@CustomerID", CustomerID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);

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

        public static bool DeleteCart(int CartID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "DELETE FROM Carts WHERE CartID = @CartID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CartID", CartID);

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

        public static bool UpdateCartStatus(int CartID, byte Status, DateTime UpdatedAt)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Carts
                            SET Status = @Status,
                                UpdatedAt = @UpdatedAt
                            WHERE CartID = @CartID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CartID", CartID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);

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

        public static bool IsCartExists(int CartID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM Carts WHERE CartID = @CartID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CartID", CartID);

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

        public static bool HasActiveCart(int CustomerID)
        {
            bool hasActiveCart = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM Carts WHERE CustomerID = @CustomerID AND Status = 1;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                hasActiveCart = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                // console.WriteLine("Error: " + ex.Message);
                hasActiveCart = false;
            }
            finally
            {
                connection.Close();
            }

            return hasActiveCart;
        }

        public static bool MarkAsAbandoned(int CartID, DateTime UpdatedAt)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Carts
                            SET Status = 3,
                                UpdatedAt = @UpdatedAt
                            WHERE CartID = @CartID AND Status = 1;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CartID", CartID);
            command.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);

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

        public static bool MarkAsCheckedOut(int CartID, DateTime UpdatedAt)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Carts
                            SET Status = 2,
                                UpdatedAt = @UpdatedAt
                            WHERE CartID = @CartID AND Status = 1;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CartID", CartID);
            command.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);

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

        public static DataTable GetAllCarts()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Carts ORDER BY Status;";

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
