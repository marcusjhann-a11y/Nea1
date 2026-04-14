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
    public partial class Form4 : Form
    {
        string username = "18HannawayM";
        double Value;
        double Amount;
        public Form4(string ticker)
        {
            InitializeComponent();
            label3.Text = ticker;


        }

        private void Form4_Load(object sender, EventArgs e)
        {
            
            string sql = "SELECT StockAmount FROM StockShares INNER JOIN Users ON StockShares.UserID = Users.UserID WHERE Users.UserName = '" + username + "' AND StockShares.StockTicker = '" + label3.Text + "';";
            DataSet Samount = Database_Connect.dataConnect("NEADatabase11", sql);
            if (Samount.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("you have none of this stock");
                this.Close();
                
            }
            else
            {
                DataRow row = Samount.Tables[0].Rows[0];
                string ca = row[0].ToString();
                double.TryParse(ca, out Amount);

                DateTime today = DateTime.Now;
                DataSet StockClose = new DataSet();
                string d = today.ToString("MM/dd/yyyy");
                string SQL = "SELECT StockClose FROM tblData WHERE Symbol ='" + label3.Text + "' AND Pdate=#" + d + "#;";

                StockClose = Database_Connect.dataConnect("NEADatabase11", SQL);

                while (StockClose == null)
                {
                    today = today.Subtract(TimeSpan.FromDays(1));
                    d = today.ToString("MM/dd/yyyy");
                    SQL = "SELECT StockClose FROM tblData WHERE Symbol ='" + label3.Text + "' AND Pdate=#" + d + "#;";
                    StockClose = Database_Connect.dataConnect("NEADatabase11", SQL);

                }
                DataRow row1 = StockClose.Tables[0].Rows[0];
                string price = row1[0].ToString();
                double.TryParse(price, out double p);
                label5.Text = price;
                Value = p * Amount;
                label9.Text = "£" + (Value).ToString("F2");
            }
                

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT CashAv FROM Users WHERE Username ='" + username + "';";
            DataSet cashav = Database_Connect.dataConnect("NEADatabase11", sql);
            DataRow row = cashav.Tables[0].Rows[0];
            string ca = row[0].ToString();
            double p = Value / Amount;
            double.TryParse(ca, out double Cash);
            if (double.TryParse(textBox1.Text, out double sellamount)) { 
               
                if (sellamount > Value)
                    {
                        MessageBox.Show("you do not have enough of this stock");
                    }
                else
                {
                    Cash = Cash + sellamount;
                    sql = "UPDATE Users SET CashAv = " + Cash.ToString() + " WHERE UserName = '" + username + "';";
                    Database_Connect.dataExecute("NEADatabase11", sql);
                    double newamount = Amount - (sellamount/p);
                    sql = "UPDATE StockShares SET StockAmount = " + Math.Round(newamount, 2) + " WHERE UserID = (SELECT UserID FROM Users WHERE UserName = '" + username + "')  AND StockTicker = '" + label3.Text + "';";
                    Database_Connect.dataExecute("NEADatabase11", sql);
                    MessageBox.Show("Succesfully sold " + Math.Round(Amount, 2).ToString() + " of " + label3.Text);
                    this.Close();
                }
            }
            else { MessageBox.Show("Please enter a correct value"); }
        }
    }
}
