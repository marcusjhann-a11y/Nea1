using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;

namespace NEA1
{
    internal class Database_Connect
    {

        public static DataSet dataConnect(string database, string SQL)
        {
            OleDbConnection con = conn(database);

            try
            {
                OleDbDataAdapter customerAdapter = new OleDbDataAdapter(SQL, con);

                DataSet dataSet = new DataSet();
                customerAdapter.Fill(dataSet, "DATA");
               // MessageBox.Show("Dataset Connected!");
                con.Close();
                return dataSet;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dataset Failed!" + ex);
                con.Close();
                return null;
            }
        }
        public static void UpdateStockMarketDBase(string database, string SQL) {
            OleDbConnection con = conn(database);
            try
            {
                OleDbCommand cmd = con.CreateCommand();
                cmd.CommandText = SQL;
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                // Data Inserted!
            }
            catch (Exception ex)
            {
                //Insert Failed
                MessageBox.Show("Error writing." + ex.ToString());
            }
            con.Close();
        }
        static OleDbConnection conn(string database)
        {
            // This works woth the Access Database being in the debug/net6.0 folder (or similar)'
            string connection = "Provider=Microsoft.ACE.OLEDB.16.0;Data Source="
                + database + ".accdb";
            OleDbConnection con = new OleDbConnection(connection);
            try
            {
                con.Open();
               // MessageBox.Show("Connected!", "Database Connection Status", MessageBoxButtons.OK);
                return con;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed." + ex, "Database Connection Status" , MessageBoxButtons.OK);
                return null;
            }
        }
        public static void dataExecute(string database, string sql)
        {
            string connectionstring = "Provider=Microsoft.ACE.OLEDB.16.0;Data Source="
                 + database + ".accdb";

            using (OleDbConnection connection = new OleDbConnection(connectionstring))
            {
                try
                {
                    connection.Open();
                    using (OleDbCommand command = new OleDbCommand(sql, connection))
                    {
                        command.ExecuteNonQuery(); // Execute command (no results expected)
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
