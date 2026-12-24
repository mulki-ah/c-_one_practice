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

namespace CRUD_CA242
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        string constring = "Data Source =DESKTOP-1BCFL5J\\SQLEXPRESS ; " +
            "initial catalog= UNIVERSTY ;" + "integrated security= True;";

        private void btnread_Click(object sender, EventArgs e)
        {

            try
            {
                //dataGridView1.DataSource = dt;

                //sql conection


                SqlConnection conn = new SqlConnection(constring);

                //sreng query//

                string query = "select * from STUDNt";

                // load data into sql datadabter/
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                //datset xog kushubno//

                DataSet ds = new DataSet();

                //fill data set  xogta ku fill gareynena//

                da.Fill(ds);


                //display data using datagrade view//


                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {


            try
            {


                // Create SQL Connection
                SqlConnection conn = new SqlConnection(constring);

                // INSERT Query
                string query = "insert into STUDNt values (@StdId, @Fullname, @Age, @MOBile)";




                //sql command kow waxa lobahanhay conection in lafuro//

                conn.Open();


                //create sqlcomamnd\\
                SqlCommand cmd = new SqlCommand(query, conn);



                //reding
                cmd.Parameters.AddWithValue("@StdId", txtid.Text);
                cmd.Parameters.AddWithValue("@Fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Age", txtage.Text);
                cmd.Parameters.AddWithValue("@MOBile", txtmobile.Text);


                cmd.ExecuteNonQuery();

            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);

            }




        }

        private void btnupdate_Click(object sender, EventArgs e)

        {

            try
            {
                //SqlConnection connection = new SqlConnection("Data Source=;initial catalog= UNIVERSTY ;" + "integrated security= True;");

                SqlConnection conn = new SqlConnection(constring);

              
            string query= "UPDATE STUDNt set  " +
                        "Fullname = @Fullname, " +
                         "Age =@Age," +
                          "@MOBile= @MOBile"+
                         "  where StdId= @StdId";

                conn.Open();

                //sdql commamd


                SqlCommand cmd = new SqlCommand(query, conn);   
                //reding
                cmd.Parameters.AddWithValue("@StdId", int.Parse(txtid.Text));
                cmd.Parameters.AddWithValue("@Fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Age", int.Parse(txtage.Text));
                cmd.Parameters.AddWithValue("@MOBile", txtmobile.Text);


                //exute query//

                //cmd.ExecuteNonQuery();


                //  Execute
                int result = cmd.ExecuteNonQuery();

                // Close Connection
                conn.Close();

                //  Check Result
                if (result > 0)
                {
                    MessageBox.Show("Update Successfully!");

                    // Refresh DataGridView
                    btnread_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Student ID Not Found!");
                }



            }
            catch (Exception ex) { 
                MessageBox.Show(ex.Message);    
            
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {


            try
            {


                SqlConnection conn = new SqlConnection(constring);

                //delete query//
                string query = "DELETE FROM STUDNt WHERE StdId = @StdId";

                conn.Open();


                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@StdId", int.Parse(txtid.Text));


                //exute
                int result = cmd.ExecuteNonQuery();

                //close
                conn.Close();

                if (result > 0)
                {
                    MessageBox.Show("sucess updated");
                    btnread_Click(sender, e);


                }
                else
                {
                    MessageBox.Show("id lama helin wali");
                }

            }
            catch (Exception ex)
            { 
            
              MessageBox.Show(ex.Message );     
            }
        }
    }
}