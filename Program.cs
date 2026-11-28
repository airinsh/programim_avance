using System;
using Microsoft.Data.SqlClient;

Console.WriteLine("Versioni i runtime: " + Environment.Version);

string connectionstring = "Server=.\\SQLEXPRESS;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

try
{
    //lidhja me databazen
    using (SqlConnection conn = new SqlConnection(connectionstring))
    {
        conn.Open();
        string selectQuery = "SELECT COUNT(*) FROM Studentet";

        //query per numerimin e studenteve
        using (SqlCommand command = new SqlCommand(selectQuery, conn))
        {
            int studentCount = Convert.ToInt32(command.ExecuteScalar());
            Console.WriteLine("Numri i studenteve ne StudentDB eshte: " + studentCount);
        }
       
    }
}
catch (Exception e)
{
    Console.WriteLine("Error: " + e.Message);
}



