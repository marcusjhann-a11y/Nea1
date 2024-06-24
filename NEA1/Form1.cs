using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Windows.Forms.Design.Behavior;
using static System.Net.WebRequestMethods;
namespace NEA1
{

    public partial class Form1 : Form
    {
        string strBody;
        List<Stocks> StockHistory;
        public Form1()
        {
            InitializeComponent();
            strBody = string.Empty;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {



        }
        private async void GetStockData(string ticker, int num)
        {
            var client = new HttpClient();
            // string name = Console.ReadLine();
            var request = new HttpRequestMessage
            {

                Method = HttpMethod.Get,
                RequestUri = new Uri("https://real-time-finance-data.p.rapidapi.com/search?query=" + ticker + "&language=en"),
                Headers =
                {
                    { "X-RapidAPI-Key", "67ed61c7eemshe9ba251bf8176ecp128f4fjsna83603732b31" },
                    { "X-RapidAPI-Host", "real-time-finance-data.p.rapidapi.com" },
                }
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                strBody = body;
                if (num != 9)
                {
                    cleanseData(num);
                }
                else
                {
                    string[] cleansedata = strBody.Split(',');
                    string DateTime = cleansedata[9];
                    string[] cleanseDate = DateTime.Split('"');
                    rtbTest.Text = cleanseDate[3];
                }
            }
        }

        private void cleanseData(int num)
        {
            string[] cleansedata = strBody.Split(',');
            rtbTest.Text = cleansedata[num];
        }
        private void PriceButton_Click(object sender, EventArgs e)
        {
            string ticker = txtStockName.Text;
            int num = 5;
            GetStockData(ticker, num);
        }

        private void PerChangeButton_Click(object sender, EventArgs e)
        {
            string ticker = txtStockName.Text;
            int num = 7;
            GetStockData(ticker, num);
        }

        private void TimeButton_Click(object sender, EventArgs e)
        {
            string ticker = txtStockName.Text;
            int num = 9;
            GetStockData(ticker, num);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
    }
    class Stocks
    {

        string StockTicker;
        double StockValue;
        string Time;
        double PChange;
        string Date;
        public Stocks(string StockName, double StockValue, string Time, double PChange, string Date)
        {
            this.StockTicker = StockName;
            this.StockValue = StockValue;
            this.Time = Time;
            this.PChange = PChange;
            this.Date = Date;
        }

        public string GetStockName() { return this.StockTicker; }
        public double GetStockValue() { return this.StockValue; }
        public string GetTime() { return this.Time;}
        public double GetPChange() { return this.PChange;}
        public string GetDate() { return this.Date;}



    }

}