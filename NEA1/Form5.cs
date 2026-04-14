using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace NEA1
{
    public partial class Form5 : Form
    {
        string username = "18HannawayM";
        public Form5(string ticker, double cash, string ID)
        {
            InitializeComponent();
            label3.Text = ticker;
        }

        private void Form5_Load(object sender, EventArgs e)
        {

            string sql = "SELECT CashAv FROM Users WHERE Username ='" + username + "';";
            DataSet cashav = Database_Connect.dataConnect("NEADatabase11", sql);
            DataRow row = cashav.Tables[0].Rows[0];
            string ca = row[0].ToString();
            double.TryParse(ca, out double Cash);
            label9.Text = "£" + Cash.ToString("F2");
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
            label5.Text = price;

        }

        private void button1_Click(object sender, EventArgs e)
        {
          if(double.TryParse(textBox1.Text,out double buyprice))
            {
                string sql = "SELECT CashAv FROM Users WHERE Username ='" + username + "';";
                DataSet cashav = Database_Connect.dataConnect("NEADatabase11", sql);
                DataRow row = cashav.Tables[0].Rows[0];
                string ca = row[0].ToString();
                double.TryParse(ca, out double Cash);

                
                if (Cash >= buyprice)
                {
                    Cash = Cash - buyprice;
                    sql = "UPDATE Users SET CashAv = "+Cash.ToString()+ " WHERE UserName = '"+username+"';";
                    Database_Connect.dataExecute("NEADatabase11", sql);
                    sql = "SELECT StockAmount FROM StockShares INNER JOIN Users ON StockShares.UserID = Users.UserID WHERE Users.UserName = '" + username + "' AND StockShares.StockTicker = '"+label3.Text+"';";
                    DataSet StockAmount = Database_Connect.dataConnect("NEADatabase11", sql);
                    if(StockAmount.Tables[0].Rows.Count != 0)
                    {
                        DataRow row1 = StockAmount.Tables[0].Rows[0];
                        string cash = row1[0].ToString();
                        double.TryParse(cash, out double amount);
                        double.TryParse(label5.Text, out double Price);
                        double NewStockAmount = (buyprice / Price) + amount;
                        sql = "UPDATE StockShares SET StockAmount = "+ Math.Round(NewStockAmount, 2)+" WHERE UserID = (SELECT UserID FROM Users WHERE UserName = '"+username+"')  AND StockTicker = '"+label3.Text+"';";
                        Database_Connect.dataExecute("NEADatabase11", sql);
                        MessageBox.Show("Succesfully bought " + Math.Round(buyprice/Price,2).ToString() + " of " + label3.Text);
                        this.Close();



                    }
                    else
                    {
                        double.TryParse(label5.Text, out double Price);
                        double NewStockAmount = (buyprice / Price);
                        sql = "INSERT INTO StockShares(UserID, StockAmount, StockTicker) SELECT UserID AS Expr1, " + Math.Round(NewStockAmount, 2) + " AS Expr2, '"+label3.Text+ "' AS Expr3 FROM Users WHERE UserName = '"+username+"'; ";
                        Database_Connect.dataExecute("NEADatabase11", sql);
                        MessageBox.Show("Succesfully bought " + Math.Round(NewStockAmount, 2).ToString() + " of " + label3.Text);
                        this.Close();
                    }
                }
                else { MessageBox.Show("You do not have enough funds"); }
            }
            else { MessageBox.Show("Enter a correct value"); }
        }
    }
}
