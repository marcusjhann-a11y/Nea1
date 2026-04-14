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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        public void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Form3.ticker = listBox1.SelectedItem.ToString();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (string s in Form3.StockTickers)
            {
                if (s.Contains(textBox1.Text.ToUpper())) { 
                    listBox1.Items.Add(s);
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

    }
}
