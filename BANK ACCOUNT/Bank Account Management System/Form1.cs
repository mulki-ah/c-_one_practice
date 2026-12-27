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

            dataGridView1.AutoGenerateColumns = true;

            LoadRecords();
        }

        // SAVE ACCOUNT
        private void btn_save_Click(object sender, EventArgs e)
        {
            string query;

            if (txt_datacreated.Text == "")
            {
                query = "INSERT INTO Account (FullName, Deposit, DateOfCreateAccount) VALUES " +
                    "(@FullName, @Deposit, GETDATE())";
            }
            else
            {
                query = "INSERT INTO Account (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, @DateOfCreateAccount)";
            }

            SqlConnection conn = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@FullName", txt_accountname.Text.Trim());
            cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txt_deposit.Text));

            if (txt_datacreated.Text != "")
            {
                cmd.Parameters.AddWithValue("@DateOfCreateAccount", txt_datacreated.Text);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Saved Successfully");
            LoadRecords();
            ClearFields();
        }

        // LOAD RECORDS
        private void LoadRecords()
        {
            try
            {
                string query = "SELECT * FROM Account";

                SqlConnection conn = new SqlConnection(constring);
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // READ DATA
        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM Account";

                SqlConnection conn = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();

                    dt.Load(reader);

                    reader.Close();

                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;

                    MessageBox.Show("Data Read Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // GRID CLICK
        //private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    try
        //    {
        //        if (e.RowIndex >= 0)
        //        {
        //            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

        //            txt_accountid.Text =
        //                row.Cells["AccountID"].Value.ToString();

        //            txt_accountname.Text =
        //                row.Cells["FullName"].Value.ToString();

        //            txt_deposit.Text =
        //                row.Cells["Deposit"].Value.ToString();

        //            txt_datacreated.Text =
        //                Convert.ToDateTime(
        //                    row.Cells["DateOfCreateAccount"].Value
        //                ).ToString("yyyy-MM-dd");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

        // UPDATE ACCOUNT
        private void btn_update_Click(object sender, EventArgs e)
        {
            string query;

            if (txt_datacreated.Text == "")
            {
                query = "UPDATE Account SET FullName = @FullName, Deposit = @Deposit, DateOfCreateAccount = GETDATE() WHERE AccountID = @AccountID";
            }
            else
            {
                query = "UPDATE Account SET FullName =" +
                    " @FullName, Deposit = @Deposit, DateOfCreateAccount = @DateOfCreateAccount WHERE AccountID = @AccountID";
            }

            SqlConnection conn = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@AccountID", int.Parse(txt_accountid.Text));
            cmd.Parameters.AddWithValue("@FullName", txt_accountname.Text.Trim());
            cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txt_deposit.Text));

            if (txt_datacreated.Text != "")
            {
                cmd.Parameters.AddWithValue("@DateOfCreateAccount", txt_datacreated.Text);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Updated Successfully");
            LoadRecords();
            ClearFields();
        }

        // DELETE ACCOUNT
        private void btn_delete_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txt_accountid.Text.Trim(), out accountID))
                {
                    MessageBox.Show("Please select a valid Account ID");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.No)
                {
                    return;
                }

                string query =
                    "DELETE FROM Account WHERE AccountID = @AccountID";

                SqlConnection conn = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand(query, conn);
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
            
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // TOTAL COUNT
        private void btn_totalcount_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Account";

                SqlConnection conn = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    lbl_total.Text = count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txt_accountid.Clear();
            txt_accountname.Clear();
            txt_deposit.Clear();
            txt_datacreated.Clear();
        }

        // CLEAR BUTTON
        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lbl_total.Text = "";
        }

        // EXIT
        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // LABEL CLICK
        private void lbl_total_Click(object sender, EventArgs e)
        {
        }

        // EMPTY GRID EVENT
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}


