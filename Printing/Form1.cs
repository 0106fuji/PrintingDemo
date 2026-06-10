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

namespace Printing
{
    public partial class Form1 : Form
    {

        List<string> for海報紙質 = new List<string>()
        {
            "造模紙80g",
            "銅板紙100g"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            SqlConnection connection = new SqlConnection(DBHelper.ConnectionString);//連接數據庫

            SqlCommand cmd = new SqlCommand("SELECT ProductID, ProductName, BasePrice FROM Products", connection);//創建SQL命令

            connection.Open();//打開連接

            SqlDataReader reader = cmd.ExecuteReader(); //執行命令並獲取數據

            while (reader.Read()) //讀取數據
            {
                

                string productId = reader["ProductID"].ToString(); //獲取產品ID
                string productName = reader["ProductName"].ToString(); //獲取產品名稱
                decimal BasePrice = (decimal)reader["BasePrice"];
                // 在這裡可以將數據顯示在界面上，例如添加到ListBox或DataGridView中
                listBox1.Items.Add($"ID: {productId}, Name: {productName}, 單價: {BasePrice}");
            }

            reader.Close();
            connection.Close();

        }

        private void btn_insert_Click(object sender, EventArgs e)
        {
            if (txt_name.Text == "")
            {
                MessageBox.Show("請輸入產品名稱");
                return;
            }

            SqlConnection connection = new SqlConnection(DBHelper.ConnectionString);//連接數據庫

            SqlCommand cmd = new SqlCommand("INSERT INTO Products (ProductName, Description) VALUES (@ProductName, @Description)", connection);//創建SQL命令

            cmd.Parameters.AddWithValue("@ProductName", txt_name.Text); //添加產品名稱參數，(參數,值)
            cmd.Parameters.AddWithValue("@Description", txt_description.Text); //添加產品描述參數，(參數,值)

            connection.Open(); //打開連接   

            int rows = cmd.ExecuteNonQuery(); //執行命令並獲取受影響的行數
            

            if (rows > 0)
            {
                MessageBox.Show("產品已成功添加");
            }
            else
            {
                MessageBox.Show("產品添加失敗");
            }


            connection.Close(); //關閉連接

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (txt_delete.Text == "")
            {
                MessageBox.Show("請輸入要刪除的ID");
                return;
            }

            SqlConnection conn = new SqlConnection(DBHelper.ConnectionString);

            SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductID = @DelID",conn);

            conn.Open();

            cmd.Parameters.AddWithValue("@DelID", txt_delete.Text.Trim());

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("產品已成功刪除");
            }
            else
            {
                MessageBox.Show("產品刪除失敗");
            }

            conn.Close();

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (txt_update_id.Text == "" || txt_update_name.Text == "" || txt_update_description.Text == "")
            {
                MessageBox.Show("請輸入完整的更新信息");
                return;
            }

            SqlConnection conn = new SqlConnection(DBHelper.ConnectionString);

            SqlCommand cmd = new SqlCommand("UPDATE Products SET ProductName = @ProductName, Description = @Description WHERE ProductID = @ProductID", conn);

            cmd.Parameters.AddWithValue("@ProductID", txt_update_id.Text.Trim());
            cmd.Parameters.AddWithValue("@ProductName", txt_update_name.Text.Trim());
            cmd.Parameters.AddWithValue("@Description", txt_update_description.Text.Trim());

            conn.Open();

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("產品已成功更新");
            }
            else
            {
                MessageBox.Show("產品更新失敗");
            }

            conn.Close();



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = for海報紙質;
            comboBox1 .SelectedIndex = 0;
        }
    }
}
