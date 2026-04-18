using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BookStore_Windows_App
{
    public partial class Form1 : Form
    {

        SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BooksStoreV1;
                                                Integrated Security=True;");

        public void display_data()
        {
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from [Books]";
            cmd.ExecuteNonQuery();
            DataTable dta = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dta);
            DataGridRep.DataSource = dta;
            conn.Close();
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'booksStoreV1DataSet.Books' table. You can move, or remove it, as needed.
            this.booksTableAdapter.Fill(this.booksStoreV1DataSet.Books);

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void delete_btn_Click(object sender, EventArgs e)
        {

        }

        private void DataGridRep_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Insert_btn_Click(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand sqcmd = new SqlCommand("SELECT * FROM [Books] WHERE BookID='" + BookID_txtBox.Text + "'", conn);

            SqlDataAdapter da = new SqlDataAdapter(sqcmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                conn.Close();
                MessageBox.Show("Book ID already exists");
            }
            else
            {
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "INSERT INTO [BooksStoreV1](BookID,BookTitle,BookAuthor,Stock) VALUES ('" +
                    BookTitle_txtBox.Text + " ','" + BookAuthor_txtBox + "','" + Stock_txtBox + "')'";
                
                cmd.ExecuteNonQuery();
                conn.Close();
                BookTitle_txtBox.Text = "";
                BookAuthor_txtBox.Text = "";
                Stock_txtBox.Text = "";
                display_data();
                MessageBox.Show("Book Added successfully");
            }

        }
    }
}
