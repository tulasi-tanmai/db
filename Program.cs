using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.PortableExecutable;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;




    Console.WriteLine("Enter your choice (insert / update / delete):");

    string connectionString = "Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = tt2; Integrated Security = True; Connect Timeout = 30; Encrypt = False; Trust Server Certificate=False; Application Intent = ReadWrite; Multi Subnet Failover=False";
    using (SqlConnection conn = new SqlConnection(connectionString))
    {

        conn.Open();





        string choice = Console.ReadLine().ToLower();



    
        
        switch (choice)
        {
            case "insert":
                string insertQuery = "INSERT INTO emplo ( name, salary) VALUES ( 'ura ', 70000)";
                SqlCommand insertCommand = new SqlCommand(insertQuery, conn);

                int rowsInserted = insertCommand.ExecuteNonQuery();

                Console.WriteLine("Rows inserted: " + rowsInserted);

                display(conn);
                break;
            case "update":
                string updateQuery = "UPDATE emplo SET salary = 60000 WHERE id=5";
                SqlCommand updateCommand = new SqlCommand(updateQuery, conn);

                int rowsUpdated = updateCommand.ExecuteNonQuery();

                Console.WriteLine("Rows updated: " + rowsUpdated);


                display(conn);
                break;
            case "delete":
                string deleteQ = "DELETE FROM emplo WHERE name='John Doe'";
                SqlCommand deleteC = new SqlCommand(deleteQ, conn);

                int rowsD = deleteC.ExecuteNonQuery();

                Console.WriteLine("Rows deleted: " + rowsD);

                display(conn);
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        
    }

}




static void display(SqlConnection conn)
{
    string query = "SELECT * FROM emplo";

    SqlCommand cmd = new SqlCommand(query, conn);
    SqlDataReader reader = cmd.ExecuteReader();
    


        while (reader.Read())
        {

            Console.WriteLine(reader["id"] + "  " + reader["name"] + " " + reader["salary"]);
        
    }
        reader.Close();

}



//using (SqlConnection conn = new SqlConnection(connectionString))
//{
//    conn.Open();

//    Console.WriteLine("Enter your choice (insert / update / delete):");
//    string choice = Console.ReadLine().ToLower();

//    switch (choice)
//    {
//        case "insert":
//            string insertQuery = "INSERT INTO emplo (name, salary) VALUES ('John Doe', 50000)";
//            SqlCommand insertCommand = new SqlCommand(insertQuery, conn);
//            int rowsInserted = insertCommand.ExecuteNonQuery();
//            Console.WriteLine("Rows inserted: " + rowsInserted);
//            display(conn);   // ✅ Now display uses SELECT
//            break;

//        case "update":
//            string updateQuery = "UPDATE emplo SET salary = 60000 WHERE id = 2";
//            SqlCommand updateCommand = new SqlCommand(updateQuery, conn);
//            int rowsUpdated = updateCommand.ExecuteNonQuery();
//            Console.WriteLine("Rows updated: " + rowsUpdated);
//            display(conn);   // ✅ Display after update
//            break;

//        case "delete":
//            string deleteQuery = "DELETE FROM emplo WHERE id = 0";
//            SqlCommand deleteCommand = new SqlCommand(deleteQuery, conn);
//            int rowsDeleted = deleteCommand.ExecuteNonQuery();
//            Console.WriteLine("Rows deleted: " + rowsDeleted);
//            display(conn);   // ✅ Display after delete
//            break;

//        default:
//            Console.WriteLine("Invalid choice");
//            break;
//    }
//}


//    // ✅ Display always runs a SELECT query
//    static void display(SqlConnection conn)
//{
//    string query = "SELECT * FROM emplo";
//    SqlCommand cmd = new SqlCommand(query, conn);

//    using (SqlDataReader reader = cmd.ExecuteReader())
//    {
//        Console.WriteLine("\n--- Employee Records ---");
//        while (reader.Read())
//        {
//            Console.WriteLine(reader["id"] + " | " + reader["name"] + " | " + reader["salary"]);
//        }
//    }
//}
//public class Program
//{
//    static void Main(string[] args)
//    {
//        string connectionString = "Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = tt2; Integrated Security = True; Connect Timeout = 30; Encrypt = False; Trust Server Certificate=False; Application Intent = ReadWrite; Multi Subnet Failover=False";
//using (SqlConnection conn = new SqlConnection(connectionString))
//{
//    conn.Open();

//    Console.WriteLine("Enter your choice (insert / update / delete):");
//    string choice = Console.ReadLine().ToLower();

//    switch (choice)
//    {
//        case "insert":
//            string insertQuery = "INSERT INTO emplo (name, salary) VALUES ('John Doe', 50000)";
//            using (SqlCommand insertCommand = new SqlCommand(insertQuery, conn))
//            {
//                int rowsInserted = insertCommand.ExecuteNonQuery();
//                Console.WriteLine("Rows inserted: " + rowsInserted);
//            }
//            display(conn);   // ✅ Show after insert
//            break;

//        case "update":
//            string updateQuery = "UPDATE emplo SET salary = 60000 WHERE id = 2";
//            using (SqlCommand updateCommand = new SqlCommand(updateQuery, conn))
//            {
//                int rowsUpdated = updateCommand.ExecuteNonQuery();
//                Console.WriteLine("Rows updated: " + rowsUpdated);
//            }
//            display(conn);   // ✅ Show after update
//            break;

//        case "delete":
//            string deleteQuery = "DELETE FROM emplo WHERE id = 0";
//            using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, conn))
//            {
//                int rowsDeleted = deleteCommand.ExecuteNonQuery();
//                Console.WriteLine("Rows deleted: " + rowsDeleted);
//            }
//            display(conn);   // ✅ Show after delete
//            break;

//        default:
//            Console.WriteLine("Invalid choice");
//            break;
//    }
//}
//    }

//    static void display(SqlConnection conn)
//{
//    string query = "SELECT * FROM emplo";
//    using (SqlCommand cmd = new SqlCommand(query, conn))
//    using (SqlDataReader reader = cmd.ExecuteReader())
//    {
//        Console.WriteLine("\n--- Employee Records ---");
//        while (reader.Read())
//        {
//            Console.WriteLine(reader["id"] + " | " + reader["name"] + " | " + reader["salary"]);
//        }
//    } // ✅ Reader closed automatically here
//}
//}