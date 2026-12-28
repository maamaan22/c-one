using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace JustDbCommandBuilder
{
    public partial class Form1 : Form
    {
        private readonly string conString =
             "Data Source=(local);Initial Catalog=justdb;Integrated Security=SSPI;";

        private SqlConnection sqlCon;
        private SqlCommand sqlCmd;
        private SqlDataAdapter sqlDa;
        public Form1()
        {
            InitializeComponent();
        }


        private void Display()
        {
            using (sqlCon = new SqlConnection(conString))
            {
                DataSet ds = new DataSet();
                sqlDa = new SqlDataAdapter("SELECT id, name, email, phone FROM student", sqlCon);
                sqlDa.Fill(ds, "student");
                dataGridView1.DataSource = ds.Tables["student"];
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                            string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Fadlan geli Name iyo Email.", "Student App",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (sqlCon = new SqlConnection(conString))
            {
                string query = "INSERT INTO student (name, email, phone) VALUES (@name, @email, @phone)";
                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@name", textBox1.Text);
                    sqlCmd.Parameters.AddWithValue("@email", textBox2.Text);
                    sqlCmd.Parameters.AddWithValue("@phone", textBox3.Text);

                    sqlCon.Open();
                    int result = sqlCmd.ExecuteNonQuery();
                    MessageBox.Show("Inserted Succesfully");

                }
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
        }
         

        private void BtnRead_Click(object sender, EventArgs e)
        {
            Display();
        }
    }
}
