using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Threading.Tasks.Dataflow;
using System.Windows.Forms.Design.Behavior; 
using static System.Net.WebRequestMethods;
using System.Data.OleDb;
using System.Data;
using System.Security.Cryptography.Xml;

namespace NEA1
{


    public partial class Form1 : Form
    {
        List<string> StockTickers = new List<string>();
        static List<string> tickers = new List<string>();
        string strBody;
        public List<Data> d = new List<Data>();
        public List<string> tmpData;
        static List<Stocks> StockHistory;
        List<string> tmp = new List<string>(); // Remove after testinmg


        public Form1()
        {
            InitializeComponent();
            strBody = string.Empty;

            tmpData = new List<string>();

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            UpdateData();


        }
        //private async void loadStocks()
        //{

        //for(int i = 0; i<10;i++)
        //{
        //GetStockData(StockTickers[i]);
        //}

        // string[] tempStockData = tmpData.Split(',');

        //}
        //private async void GetStockData(string ticker) // int num)
        //{


        // var client = new HttpClient();
        // string name = Console.ReadLine();

        //var request = new HttpRequestMessage
        //{

        //Method = HttpMethod.Get,
        // RequestUri = new Uri("https://real-time-finance-data.p.rapidapi.com/search?query=" + ticker + "&language=en"),
        //Headers =
        // {
        //{ "X-RapidAPI-Key", "67ed61c7eemshe9ba251bf8176ecp128f4fjsna83603732b31" },
        //{ "X-RapidAPI-Host", "real-time-finance-data.p.rapidapi.com" },
        //}
        // };
        //using (var response = await client.SendAsync(request))
        // {
        // response.EnsureSuccessStatusCode();
        // var body = await response.Content.ReadAsStringAsync();
        //strBody = body;
        //rtbTest.Text = strBody;
        // d.Add(new Data(strBody));
        // Testing individual stock value returns
        //if (num != 9)
        //{
        //    cleanseData(num);
        //}
        //else
        //{
        //    string[] cleansedata = strBody.Split(',');
        //    string DateTime = cleansedata[9];
        //    string[] cleanseDate = DateTime.Split('"');
        //    rtbTest.Text = cleanseDate[3];
        //}

        //}
        // }

        // private void cleanseData(int num)
        //{
        // string[] cleansedata = strBody.Split(',');
        // rtbTest.Text = cleansedata[num];


        //StockHistory.Add(new Stocks(GetStockData(ticker, 5)))
        //}
        //private void PriceButton_Click(object sender, EventArgs e)
        //{
        //string ticker = txtStockName.Text;
        // int num = 5;

        //}

        //private void PerChangeButton_Click(object sender, EventArgs e)
        //{
        //string ticker = txtStockName.Text;
        //int num = 7;
        //GetStockData(ticker);
        //tmpData.Add(d[0].AllData);
        //}

        // private void TimeButton_Click(object sender, EventArgs e)
        //{ 
        //string ticker = txtStockName.Text;
        //int num = 9;
        // GetStockData(ticker);
        // }

        public void UpdateData()
        {
            string today = DateTime.Now.ToLongDateString();
            string SQL = "SELECT Symbol FROM tblData WHERE Pdate =#" + today + "#;";
            DataSet Tickers = new DataSet();
            Tickers = Database_Connect.dataConnect("NEA Database11", SQL);
            foreach (DataRow TickerRow in Tickers.Tables[0].Rows)
            {
                StockTickers.Add(TickerRow.Field<string>("Symbol"));
            }
            MessageBox.Show("Finish");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //loadStocks();
            for (int i = 0; i < 1; i++)
            {
                {
                    //MessageBox.Show(d.getAllData());
                }
            }
        }
        class Stocks
        {

            string StockTicker;
            double StockValue;
            string Time;
            double Change;
            double PChange;
            string Date;

            public Stocks(string StockName, double StockValue, string Time, double Change, double PChange, string Date)
            {
                this.StockTicker = StockName;
                this.StockValue = StockValue;
                this.Time = Time;
                this.Change = Change;
                this.PChange = PChange;
                this.Date = Date;
            }

            public string GetStockName() { return this.StockTicker; }
            public double GetStockValue() { return this.StockValue; }
            public string GetTime() { return this.Time; }
            public double GetChange() { return this.Change; }
            public double GetPChange() { return this.PChange; }
            public string GetDate() { return this.Date; }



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

        private void btnInterogateD_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < StockTickers.Count; i++)
            {
                MessageBox.Show(d[i].getAllData());
            }
        }

        private void PriceButton_Click(object sender, EventArgs e)
        {

        }

        private void btnDailyPriceChange_Click(object sender, EventArgs e)
        {
            Form frmPriceChange = new DailyPriceChange();
            frmPriceChange.Show();
        }
    }

}