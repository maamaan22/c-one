using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BANK_Account_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // One connection used by all buttons
        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-FRUT2N7;Initial Catalog=Bank;Integrated Security=True;");

        // Read all accounts from the database and show them in the grid
        private void LoadData()
        {
            try
            {
                string query = "SELECT * FROM Accounts";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);   // Fill opens and closes the connection itself
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // READ button (your designer may use either of these two names)
        private void btnRead_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnRead_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }

        // INSERT button
        private void btnInsert_Click(object sender, EventArgs e)
        {
            // 1. Check the name
            if (txtAccountName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the account name.");
                return;
            }

            // 2. Check the deposit is a number
            decimal deposit;
            if (!decimal.TryParse(txtDeposit.Text, out deposit))
            {
                MessageBox.Show("Please enter a number for the deposit.");
                return;
            }

            // 3. Use today's date if the date box is empty
            DateTime date = DateTime.Now;
            if (txtDateCreated.Text.Trim() != "" && !DateTime.TryParse(txtDateCreated.Text, out date))
            {
                MessageBox.Show("Please enter a correct date, or leave it empty.");
                return;
            }

            // 4. Save to the database
            try
            {
                string query = "INSERT INTO Accounts (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, @DateOfCreateAccount)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text.Trim());
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateOfCreateAccount", date);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data Inserted Successfully!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // UPDATE button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "UPDATE Accounts SET FullName=@FullName, Deposit=@Deposit WHERE AccountID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text.Trim());
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtDeposit.Text));
                cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Data Updated Successfully!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Data Wasn't Found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // DELETE button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM Accounts WHERE AccountID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("The Data Was Deleted Successfully.");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Data Wasn't Found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // CLEAR button
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAccountName.Clear();
            txtDateCreated.Clear();
            txtDeposit.Clear();
            txtID.Clear();
        }

        // Count the accounts in the database
        private int CountAccounts()
        {
            string query = "SELECT COUNT(*) FROM Accounts";
            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
            finally
            {
                conn.Close();
            }
        }

        // TOTAL COUNT button
        private void btnTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Total Accounts: " + CountAccounts());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            try
            {
                lblDisplay.Text = CountAccounts().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Empty events: kept so the designer does not show errors
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}