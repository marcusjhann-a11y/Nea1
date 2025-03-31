using ScottPlot;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace NEA1
{
    public partial class Form3 : Form
    {
        string username = System.Environment.UserName;
        public Form3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label6.Text = username;
            UpdateData();
            string sql = "SELECT CashAvailable FROM Users WHERE Username ='" + username + "';";
            DataSet cashav = Database_Connect.dataConnect("NEADatabase11", sql);
            if (cashav.Tables.Count <= 0)
            {
                Form frmRegister = new Form1();
                frmRegister.Show();
            } 
            string ca = cashav.ToString();
            double.TryParse(ca, out double Cash);
        }
        class Stocks
        {

            string Symbol;
            double StockValue;
            double Open;
            double Close;
            double High;
            double Low;

            public Stocks(string Symbol, double StockValue, double Open, double Close, double High, double Low)
            {
                this.Low = Low;
                this.Symbol = Symbol;
                this.StockValue = Open;
                this.Open = Open;
                this.Close = Close;
                this.High = High;
            }

            public string GetSymbol() { return this.Symbol; }
            public double GetStockValue() { return this.StockValue; }
            public double GetOpen() { return this.Open; }
            public double GetClose() { return this.Close; }
            public double GetHigh() { return this.High; }
            public double GetLow() { return this.Low; }



        }
        public class Data
        {
            public string AllData;
            public Data(string allData)
            {
                AllData = allData;
            }
            public string getAllData()
            {
                return this.AllData;
            }
        }
        public void UpdateData()
        {
            DateTime today = DateTime.Now;
            DataSet Tickers = new DataSet();
            string d = today.ToString("MM/dd/yyyy");
            string SQL = "SELECT Symbol FROM tblData WHERE Pdate =#" + d + "#;";
            // SQL = "SELECT tblData.*, tblData.Pdate FROM tblData WHERE Pdate=#2/11/2025#;";

            Tickers = Database_Connect.dataConnect("NEADatabase11", SQL);

            while (Tickers == null)
            {
                today = today.Subtract(TimeSpan.FromDays(1));
                d = today.ToString("MM/dd/yyyy");
                SQL = "SELECT Symbol FROM tblData WHERE Pdate =#" + d + "#;";
                Tickers = Database_Connect.dataConnect("NEADatabase11", SQL);
            }
            foreach (DataRow TickerRow in Tickers.Tables[0].Rows)
            {
                StockTickers.Add(TickerRow.Field<string>("Symbol"));
            }
            MessageBox.Show("Finish");
        }
        public void FillAllStocks()
        {
            DataSet StockData = new DataSet();
            DateTime today = new DateTime(2025, 2, 11);
            string d = today.ToString("MM/dd/yyyy");
            string SQL = "SELECT * FROM tblData WHERE Pdate =#" + d + "#; AND ";

        }
        public static List<string> StockTickers = new List<string>();
        static List<string> tickers = new List<string>();
        string strBody;
        public List<Data> d = new List<Data>();
        public List<string> tmpData;
        List<string> tmp = new List<string>();

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }


        public void UpdateGraph(string ticker)
        {
            label8.Text = ticker;
            formsPlot1.Reset();
            DataSet close = new DataSet();
            DateTime today = DateTime.Now;
            string nowToday = DateTime.Now.ToShortDateString();
            string SQL = "SELECT StockClose FROM tblData WHERE Symbol ='" + ticker + "' AND Pdate<#" + nowToday + "#;";
            close = Database_Connect.dataConnect("NEADatabase11", SQL);
            DataSet dates = new DataSet();
            SQL = "SELECT Pdate FROM tblData WHERE Symbol ='" + ticker + "' AND Pdate<#" + today.ToShortDateString() + "#;";
            dates = Database_Connect.dataConnect("NEADatabase11", SQL);
            List<DateTime> d = new List<DateTime>();

            DateTime[] xs = new DateTime[dates.Tables[0].Rows.Count];
            int count = 0;
            foreach (DataRow row in dates.Tables[0].Rows)
            {
                xs[count] = row.Field<DateTime>(0);
                count++;
            }
            double[] ys = new double[count];
            count = 0;
            foreach (DataRow row in close.Tables[0].Rows)
            {
                ys[count] = row.Field<double>(0);
                count++;
            }

            formsPlot1.Plot.Add.Scatter(xs, ys);

            // tell the plot to display dates on the bottom axis
            formsPlot1.Plot.Axes.DateTimeTicksBottom();



        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 Search = new Form2();
            Search.Show();
        }

        private void label8_TextChanged(object sender, EventArgs e)
        {
            UpdateGraph(label8.Text);
        }
    }
}
