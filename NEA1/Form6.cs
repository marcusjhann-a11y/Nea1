using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA1
{
    public partial class Form6 : Form
    {
        string username = "18HannawayM";
        //string username = System.Environment.UserName; in school environment this will be used
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Now;
            string nowToday = DateTime.Now.ToShortDateString();
            string sql = "SELECT StockShares.StockTicker, StockShares.StockAmount, tblData.StockClose " +
                "FROM tblData INNER JOIN (Users INNER JOIN StockShares ON Users.UserID = StockShares.UserID) " +
                "ON tblData.Symbol = StockShares.StockTicker " +
                "WHERE StockShares.UserID = (SELECT UserID FROM Users WHERE UserName = '" + username + "') " +
                "AND tblData.Pdate = #" + nowToday + "#;";

            DataSet assets = Database_Connect.dataConnect("NEADatabase11", sql);

            DataTable table = assets.Tables[0];

            table.Columns.Add("AssetValue", typeof(double));

            foreach (DataRow row in table.Rows)
            {
                double amount = Convert.ToDouble(row["StockAmount"]);
                double closePrice = Convert.ToDouble(row["StockClose"]);
                row["AssetValue"] = Math.Round((amount * closePrice),2);
            }

            dataGridView1.DataSource = table;
        }
    }
}
