using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace Bank_Account_Management_System
{
    public partial class Form1 : Form
    {
        // DATABASE CONNECTION
        string constring =
            "Data Source=DESKTOP-1BCFL5J\\SQLEXPRESS;" +
            "Initial Catalog=Banki;" +
            "Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();

            
            txt_accountid.ReadOnly = false;

           
            txt_datacreated.ReadOnly = false;

            LoadRecords();
        }

        // 1. SAVE ACCOUNT
        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                string fullname = txt_accountname.Text.Trim();

                decimal deposit;

                if (fullname == "")
                {
                    MessageBox.Show("Please enter Account Name");
                    return;
                }

                if (!decimal.TryParse(txt_deposit.Text, out deposit))
                {
                    MessageBox.Show("Please enter valid Deposit");
                    return;
                }

                if (deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than zero");
                    return;
                }

                string query =
                    "INSERT INTO Account " +
                    "(FullName, Deposit, DateOfCreateAccount) " +
                    "VALUES (@FullName, @Deposit, GETDATE())";

                using (SqlConnection conn = new SqlConnection(constring))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullname);
                    cmd.Parameters.AddWithValue("@Deposit", deposit);

                    conn.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Account Saved Successfully");

                        LoadRecords();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 2. LOAD RECORDS
        private void LoadRecords()
        {
            try
            {
                string query = "SELECT * FROM Account";

                using (SqlConnection conn = new SqlConnection(constring))
                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 3. DATAGRIDVIEW CELL CLICK
        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row =
                        dataGridView1.Rows[e.RowIndex];

                    txt_accountid.Text =
                        row.Cells["AccountID"].Value.ToString();

                    txt_accountname.Text =
                        row.Cells["FullName"].Value.ToString();

                    txt_deposit.Text =
                        row.Cells["Deposit"].Value.ToString();

                    txt_datacreated.Text =
                        row.Cells["DateOfCreateAccount"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 4. UPDATE ACCOUNT
        private void btn_update_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txt_accountid.Text.Trim(), out accountID))
                {
                    MessageBox.Show("Please enter a valid Account ID");
                    return;
                }

                string fullname = txt_accountname.Text.Trim();

                decimal deposit;

                if (fullname == "")
                {
                    MessageBox.Show("Please enter Account Name");
                    return;
                }

                if (!decimal.TryParse(txt_deposit.Text, out deposit)
                    || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than zero");
                    return;
                }

                string query =
                    "UPDATE Account SET " +
                    "FullName = @FullName, " +
                    "Deposit = @Deposit " +
                    "WHERE AccountID = @AccountID";

                using (SqlConnection conn = new SqlConnection(constring))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", accountID);
                    cmd.Parameters.AddWithValue("@FullName", fullname);
                    cmd.Parameters.AddWithValue("@Deposit", deposit);

                    conn.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Updated Successfully");

                        LoadRecords();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Account Not Found");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 5. DELETE ACCOUNT
        private void btn_delete_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txt_accountid.Text.Trim(), out accountID))
                {
                    MessageBox.Show("Please enter a valid Account ID");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.No)
                    return;

                string query =
                    "DELETE FROM Account WHERE AccountID = @AccountID";

                using (SqlConnection conn = new SqlConnection(constring))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", accountID);

                    conn.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Deleted Successfully");

                        LoadRecords();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Account ID Not Found");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 6. TOTAL COUNT
        private void btn_totalcount_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Account";

                using (SqlConnection conn = new SqlConnection(constring))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    lbl_total.Text = count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 7. CLEAR FIELDS
        private void ClearFields()
        {
            txt_accountid.Clear();
            txt_accountname.Clear();
            txt_deposit.Clear();
            txt_datacreated.Clear();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();

            lbl_total.Text = "";
        }

        // 8. EXIT
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbl_total_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(
            object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


