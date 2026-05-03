using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calc
{
    public partial class Form1 : Form
    {
        string operation = "";
        double result= 0;
        bool isOperation = false;
        public Form1()
        {
            InitializeComponent();
            
        }

        private void button17_Click(object sender, EventArgs e)
        {
            txtShow.Text = " ";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if(txtShow.Text == "0" || isOperation == true) { txtShow.Clear(); }
            if(btn.Text== ".")
            {
                if (!txtShow.Text.Contains(".")) { txtShow.Text = txtShow.Text + btn.Text; }
            }
            else
            {
                 txtShow.Text = txtShow.Text + btn.Text;
            }
               isOperation = false;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            switch (operation)
            {
                case "+":
                    result = result + Convert.ToDouble(txtShow.Text);
                    txtShow.Text = result.ToString();
                    break;
                case "-":
                    result = result - Convert.ToDouble(txtShow.Text);
                    txtShow.Text = result.ToString();
                    break;
                case "*":
                    result = result * Convert.ToDouble(txtShow.Text);
                    txtShow.Text = result.ToString();
                    break;
                case "/":
                    result = result / Convert.ToDouble(txtShow.Text);
                    txtShow.Text = result.ToString();
                    break;
            }

        }

        private void button16_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            operation = btn.Text;
            result =Convert.ToDouble(txtShow.Text);
            isOperation = true;
        }
    }
}
