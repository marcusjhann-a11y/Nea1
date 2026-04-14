using Microsoft.VisualBasic.ApplicationServices;
using ScottPlot;
using ScottPlot.TickGenerators.TimeUnits;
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
using static SkiaSharp.HarfBuzz.SKShaper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace NEA1
{
    public partial class Form3 : Form
    {
        public string username = "18HannawayM";
        public static string ticker = "AAPL";
        public string d = "";
        public double Cash;
        public string ID;
        public double assvalue;
        public static double GetAssetValue(string UserID, ref string d)
        {
            string sql = "SELECT StockShares.StockAmount, tblData.StockClose FROM tblData INNER JOIN (Users INNER JOIN StockShares ON Users.UserID = StockShares.UserID) ON tblData.Symbol = StockShares.StockTicker WHERE StockShares.UserID =" + UserID + " AND tblData.Pdate =#" + d + "#;";
            DataSet assets = Database_Connect.dataConnect("NEADatabase11", sql);
            double assetvalue = 0;
            foreach (DataRow assrow in assets.Tables[0].Rows)
            {
                if (double.TryParse(assrow[0].ToString(), out double stockAmount) &&
                double.TryParse(assrow[1].ToString(), out double stockClose))
                {
                    assetvalue += stockAmount * stockClose;
                }
            }
            return assetvalue;

        }
        private static double Getchange(string UserID, ref string d, double assvalue)
        {
            DataSet temp = null;
            DateTime today = DateTime.Now;
            while (temp == null)
            {
                today = today.Subtract(TimeSpan.FromDays(1));
                d = today.ToString("MM/dd/yyyy");
                string SQL = "SELECT Symbol FROM tblData WHERE Pdate =#" + d + "#;";
                temp = Database_Connect.dataConnect("NEADatabase11", SQL);
            }
            double prevassets = GetAssetValue(UserID, ref d);
            return (((assvalue - prevassets) * 100) / assvalue);
        }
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
        public void UpdateUserInfo()
        {
            label6.Text = username;
            UpdateData();
            string sql = "SELECT Username FROM Users WHERE Username ='" + username + "';";
            DataSet user = Database_Connect.dataConnect("NEADatabase11", sql);
            if (user.Tables[0].Rows.Count == 0)
            {
                sql = "INSERT INTO Users ( UserName, CashAv, Teacher )SELECT '" + username + "'AS Expr1, 1000 AS Expr2, 0 AS Expr3; ";
                Database_Connect.dataExecute("NEADatabase11", sql);
                MessageBox.Show("welcome to your new account, you are starting with 1000 GBP");
            }
            string ca = "";
            sql = "SELECT CashAv FROM Users WHERE Username ='" + username + "';";
            DataSet cashav = Database_Connect.dataConnect("NEADatabase11", sql);
            DataRow row = cashav.Tables[0].Rows[0];
            ca = row[0].ToString();
            double.TryParse(ca, out Cash);
            label9.Text = "£" + Cash.ToString("F2");
            sql = "SELECT UserID FROM Users WHERE Username ='" + username + "';";
            DataSet UserID = Database_Connect.dataConnect("NEADatabase11", sql);
            row = UserID.Tables[0].Rows[0];
            ID = row[0].ToString();
            double daychange = 0;
            assvalue = GetAssetValue(ID, ref d);
            label10.Text = "£" + assvalue.ToString("F2");
            daychange = Getchange(ID, ref d, assvalue);
            if (daychange < 0) { label11.ForeColor = System.Drawing.Color.Red; }
            if (daychange > 0) { label11.ForeColor = System.Drawing.Color.Green; }
            label11.Text = daychange.ToString("F2") + "%";
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            UpdateUserInfo();
            UpdateGraph(label8.Text);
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
            d = today.ToString("MM/dd/yyyy");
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
            d = today.ToString("MM/dd/yyyy");
            string SQL = "SELECT * FROM tblData WHERE Pdate =#" + d + "#; AND ";

        }
        public static List<string> StockTickers = new List<string>();
        static List<string> tickers = new List<string>();
        string strBody;
        public List<Data> data = new List<Data>();
        public List<string> tmpData;
        List<string> tmp = new List<string>();

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }


        public void UpdateGraph(string ticker)
        {
            label8.Text = ticker;
            formsPlot1.Plot.Clear();
            formsPlot1.Refresh();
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
            formsPlot1.Plot.Axes.DateTimeTicksBottom();
            formsPlot1.Refresh();


            // tell the plot to display dates on the bottom axis
            
            SQL = "SELECT StockClose FROM tblData WHERE Symbol ='" + ticker + "' AND Pdate=#" + nowToday + "#;";
            close = Database_Connect.dataConnect("NEADatabase11", SQL);
            DataRow row2 = close.Tables[0].Rows[0];
            string ca = row2[0].ToString();
            label12.Text = ca;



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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form5 buy = new Form5(label8.Text, Cash, ID);
            buy.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Form7 TPS = new Form7();
            TPS.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form4 sell = new Form4(label8.Text);
            sell.Show();
        }
        public void SetLabelText(string text)
        {
            label8.Text = text;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            UpdateUserInfo();
            UpdateGraph(ticker);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 Track = new Form6();
            Track.Show();
        }
    }
}
