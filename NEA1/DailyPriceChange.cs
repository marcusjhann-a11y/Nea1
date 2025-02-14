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
    public partial class DailyPriceChange : Form
    {
        Random PriceChange = new Random();
        float low = 5.0f;
        float high = 12.0f;
        float currPrice = 7.2f;
        float closePrice = 10.5f;
        public DailyPriceChange()
        {
            InitializeComponent();
        }

        private void DailyPriceChange_Load(object sender, EventArgs e)
        {
            tmrDay.Enabled = true;
        }
        private void PriceVariations()
        {
            float z = high - currPrice;
            float x =currPrice-low;
            
            
           // float priceChangeMag = PriceChange.Range(-x, z); // change?
           // if (priceChangeMag != 0) { 
            //    currPrice = currPrice + (PriceChange.NextSingle() * priceChangeMag);
           // }
           // lstPrices.Items.Add(currPrice);
       }

        private void tmrDay_Tick(object sender, EventArgs e) 
        {
            PriceVariations();
        }
    }
}
