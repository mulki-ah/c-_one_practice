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
        //prepare sqlconnection string//

        string constring = "Data Source =DESKTOP-1BCFL5J\\SQLEXPRESS ; " +
            "initial catalog= UNIVERSTY ;" + "integrated security= True;";

        private void btnread_Click(object sender, EventArgs e)
        {

            try
            {
              
                //sql conection//

                SqlConnection conn = new SqlConnection(constring);

                //sreng query//

                string query = "select * from STUDNt";

                // load data into sql datadabter/
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                //datset xog kushubno//

                DataSet ds = new DataSet();

                //fill data set  xogta ku fill gareynena//

                da.Fill(ds);


                //display data using data gride view//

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
            //update -using connect mode//
            try
            {
             
                SqlConnection conn = new SqlConnection(constring);


                conn.Open();

                string query = "UPDATE STUDNt set  " +
                                "Fullname = @Fullname, " +
                                 "Age =@Age," +
                                  "@MOBile= @MOBile" +
                                 "  where StdId= @StdId";




                SqlCommand cmd = new SqlCommand(query, conn);
                //reding
                cmd.Parameters.AddWithValue("@StdId", int.Parse(txtid.Text));
                cmd.Parameters.AddWithValue("@Fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Age", int.Parse(txtage.Text));
                cmd.Parameters.AddWithValue("@MOBile", txtmobile.Text);


                //create variable to check rows//

                int rows;
                rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {

                    MessageBox.Show("Waa la cusbooneysiiyay xogtaan");


                }
                else
                {
                    MessageBox.Show(" record not found");
                }

                conn.Close();   

            }
            catch (Exception ex)
            {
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


                //exute//

                int result;
                result = cmd.ExecuteNonQuery();


                if (result >0) {

                    MessageBox.Show("delete walagu guleystay");
                }
            
                else
                {

                    MessageBox.Show("not found");
                }

                //close
                conn.Close();
              

            }
            catch (Exception ex)
            { 
            
              MessageBox.Show(ex.Message );     
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {
                //read sql data reader-using method open//

                SqlConnection conn = new SqlConnection(constring);

                conn.Open();


                //prepare the query

                string query = "select *from STUDNt";

                //using  sqlCommand//

                SqlCommand cmd = new SqlCommand(query, conn);

                //using sqlAdapter- read//

                SqlDataReader dr = cmd.ExecuteReader();


                //using loop//
                while (dr.Read())
                {


                    listBox1.Items.Add(dr["Fullname"]);
                }


                ///close connections //
                ///
                dr.Close();

                conn.Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
           



        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(constring);
            conn.Open();

            string query = "select count(*) from STUDNt";

            SqlCommand cmd=new SqlCommand(query, conn);

            //create variable  store total count//

            int count;

            ///assign variable//

            count = (int)cmd.ExecuteScalar();

            //display//

            listBox1.Items.Add("total count is" + count);


            conn.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                txtid.Text = dataGridView1.Rows[e.RowIndex].Cells["StdId"].Value.ToString();

                txtfullname.Text = dataGridView1.Rows[e.RowIndex].Cells["Fullname"].Value.ToString();

                txtage.Text = dataGridView1.Rows[e.RowIndex].Cells["Age"].Value.ToString();

                txtmobile.Text = dataGridView1.Rows[e.RowIndex].Cells["MOBile"].Value.ToString();

            }
            catch (Exception ex) 
            { 

                MessageBox.Show(ex.Message);
            }
            
        }
    }
}