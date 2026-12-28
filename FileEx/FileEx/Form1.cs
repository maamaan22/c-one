using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileEx
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // import Class - creating new 
            StreamWriter outputfile;


            // OPen file
            // creating new file using -- createText()

            outputfile = File.CreateText("CA242.txt");


            // Process File
            // Writing the file using write or writteline
            outputfile.Write("BEst Class In smester 5");

            MessageBox.Show("The File Was seccessefully Created");



            //Close File - Using Close fuction
            outputfile.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // import Class
            StreamReader reads;

            //open the file
            reads = File.OpenText("CA242.txt");


            //Process
            string lines;
            lines = reads.ReadLine();

            listBox1.Items.Add(reads);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // REading THe filen using ReadAllText.
           
            string lines;
            lines= File.ReadAllText("CA242.txt");



            listBox1.Items.Add(lines);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            // import 
            StreamWriter writers;
            

            /// Append Text
            writers= File.AppendText("CA242.txt");

            // THe process File 
            //Write Or writeLine
            writers.WriteLine("C#");
            writers.WriteLine("html");
            writers.WriteLine("JAva");
            writers.WriteLine("C++");


        }
    }
}
