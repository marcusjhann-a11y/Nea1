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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {

            DateTime today = DateTime.Today;
            DateTime yesterday = today.AddDays(-1);

            // Format the dates for Access SQL (MM/dd/yyyy)
            string todayStr = today.ToString("MM/dd/yyyy");
            string yesterdayStr = yesterday.ToString("MM/dd/yyyy");

            string sql = $@"SELECT StockTicker, StockClose, Pdate FROM tblData WHERE Pdate IN (# {yesterdayStr} #, # {todayStr} #);";

            // Execute the SQL query
            DataSet stockData = Database_Connect.dataConnect("NEADatabase11", sql);
        }
    }
}
