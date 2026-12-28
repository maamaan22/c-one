using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            double weight, Height, bmi;
            if (double.TryParse(txtweight.Text, out weight))
                if (double.TryParse(txtheight.Text, out Height))
                {
                    if (weight > 0 &&Height > 0)
                    {
                        bmi = Height * 783/ (weight* weight);
                        listBox3.Items.Add(" weight:" + weight +"kg" );
                        listBox3.Items.Add(" Height:" + Height+"m" );
                        listBox3.Items.Add(" bmi:" + bmi+"f2");


                    }
                    else
                    {
                        MessageBox.Show("enter positive values");
                    }
                }
                else
                {
                    MessageBox.Show("please enter  valid numbers");

                }





        }



    

        private void button2_Click(object sender, EventArgs e)
        {
            listBox3.Items.Clear();
            txtweight.Text = string.Empty;
            txtheight.Text = string.Empty;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
