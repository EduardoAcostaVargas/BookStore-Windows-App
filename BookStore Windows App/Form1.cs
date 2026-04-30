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
            cmd.CommandText = "SELECT * FROM [Books]";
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
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "DELETE FROM [Books] WHERE BookID = '" + BookID_txtBox.Text + "'";
            cmd.ExecuteNonQuery();
            conn.Close();
            display_data();

            conn.Close();
            display_data();

            BookID_txtBox.Text = "";
            BookTitle_txtBox.Text = "";
            BookAuthor_txtBox.Text = "";
            Stock_txtBox.Text = "";

            Insert_btn.Enabled = true;
            update_btn.Enabled = true;
            delete_btn.Enabled = true;

            BookID_txtBox.Enabled = true;

            MessageBox.Show("Data deleted successfully");
        }

        private void DataGridRep_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int myIndex = e.RowIndex;
            DataGridViewRow row = DataGridRep.Rows[myIndex];

            string reg = row.Cells[0].Value.ToString();
            string value1 = row.Cells[1].Value.ToString();
            string value2 = row.Cells[2].Value.ToString();
            string value3 = row.Cells[3].Value.ToString();

            BookID_txtBox.Text = reg;
            BookID_txtBox.Enabled = false;

            BookTitle_txtBox.Text = value1;
            BookAuthor_txtBox.Text = value2;
            Stock_txtBox.Text= value3;

            Insert_btn.Enabled = false;
            update_btn.Enabled = true;
            delete_btn.Enabled = true;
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
                cmd.CommandText = "INSERT INTO [Books](BookID,BookTitle,BookAuthor,Stock) VALUES ('" +
                    BookID_txtBox.Text + "','" + BookTitle_txtBox.Text + "','" + BookAuthor_txtBox.Text + "','" + Stock_txtBox.Text + "')";
                
                cmd.ExecuteNonQuery();
                conn.Close();
                BookID_txtBox.Text = "";
                BookTitle_txtBox.Text = "";
                BookAuthor_txtBox.Text = "";
                Stock_txtBox.Text = "";
                display_data();
                MessageBox.Show("Book Added successfully");
            }

        }

        private void update_btn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "UPDATE [Books] SET BookID='" + BookID_txtBox.Text +
                "', BookTitle ='" + BookTitle_txtBox.Text +
                "', BookAuthor ='" + BookAuthor_txtBox.Text +
                "', Stock = '" +Stock_txtBox.Text + "'";

            cmd.ExecuteNonQuery();
            conn.Close();
            display_data();

            BookID_txtBox.Text = "";
            BookTitle_txtBox.Text = "";
            BookAuthor_txtBox.Text = "";
            Stock_txtBox.Text = "";

            Insert_btn.Enabled = true;
            update_btn.Enabled = false;
            delete_btn.Enabled = false;

            BookID_txtBox.Enabled = true;

            MessageBox.Show("Data updated successfully");
        }

        private void search_btn_Click(object sender, EventArgs e)
        {
            conn.Open();
            string search = search_txtBox.Text;
            SqlCommand sqcmd = new SqlCommand("SELECT * FROM [Books] WHERE BookTitle LIKE '%" + search +
                "%' OR BookAuthor LIKE '%" + search + "'", conn);

            SqlDataAdapter da = new SqlDataAdapter(sqcmd);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);

            if (dataTable.Rows.Count > 0)
            {
                DataGridRep.DataSource = dataTable;
                conn.Close();
            }
            else
            {
                MessageBox.Show("No record found");
                conn.Close();
            }
        }

        private void cancel_btn_Click(object sender, EventArgs e)
        {
            conn.Close();
            display_data();

            BookID_txtBox.Text = "";
            BookTitle_txtBox.Text = "";
            BookAuthor_txtBox.Text = "";
            Stock_txtBox.Text = "";

            Insert_btn.Enabled = true;
            update_btn.Enabled = false;
            delete_btn.Enabled = false;

            BookID_txtBox.Enabled = true;
        }

        private void BookTitle_txtBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
