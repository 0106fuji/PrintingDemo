using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Printing
{
    public partial class Backstage : Form
    {
        string selectedImagePath = "";
        string fileName = "";

        

        public Backstage()
        {
            InitializeComponent();
        }

        void all_order()
        {
            listView1.Items.Clear();
            listView1.Columns.Clear();

            // 加欄位標題
            listView1.Columns.Add("訂單ID", 80);
            listView1.Columns.Add("會員名稱", 100);
            listView1.Columns.Add("訂單日期", 130);
            listView1.Columns.Add("總金額", 80);
            listView1.Columns.Add("狀態", 100);

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();

                string search = @"SELECT o.OrderID, m.Name, o.OrderDate, o.TotalAmount, o.Status
                FROM Orders o
                JOIN Members m ON o.MemberID = m.MemberID";

                using (SqlCommand cmd = new SqlCommand(search, conn))
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        ListViewItem item = new ListViewItem(rdr["OrderID"].ToString());
                        item.SubItems.Add(rdr["Name"].ToString());
                        item.SubItems.Add(rdr["OrderDate"].ToString());
                        item.SubItems.Add(rdr["TotalAmount"].ToString());
                        item.SubItems.Add(rdr["Status"].ToString());
                        listView1.Items.Add(item);
                    }

                }
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if ((string.IsNullOrEmpty(txt_name.Text))||(string.IsNullOrEmpty(txt_baseprice.Text)))
            {
                MessageBox.Show("請填寫商品基本資訊!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();

                string insert = @"INSERT INTO Products(ProductName,Description,BasePrice,ImagePath,ProductsTag)
                VALUES(@name,@des,@baseprice,@imagepath,@tag)";

                using (SqlCommand cmd = new SqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@name", txt_name.Text);
                    cmd.Parameters.AddWithValue("@des", txt_des.Text);
                    cmd.Parameters.AddWithValue("@baseprice", decimal.Parse(txt_baseprice.Text));
                    cmd.Parameters.AddWithValue("@imagepath", fileName == "" ? (object)DBNull.Value : fileName);
                    cmd.Parameters.AddWithValue("@tag", cbox_tag.SelectedItem);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("商品新增成功！");

                }



            }


        }

        private void btn_searchorder_Click(object sender, EventArgs e)
        {
            all_order();
        }

        private void btn_updatestatu_Click(object sender, EventArgs e)
        {
            if (txt_order.Text == "" || cbox_status.SelectedItem == null)
            {
                MessageBox.Show("請輸入訂單ID並選擇狀態！");
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();

                string update = @"UPDATE Orders SET Status = @Status WHERE OrderID = @OrderID";

                using (SqlCommand cmd = new SqlCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", cbox_status.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@OrderID", txt_order.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("狀態更新成功！");
                        all_order();
                    }
                    else
                    {
                        MessageBox.Show("查無訂單！");
                    }
                }



            }
        }

        private void Backstage_Load(object sender, EventArgs e)
        {
            cbox_status.Items.Add("審稿中");
            cbox_status.Items.Add("待付款");
            cbox_status.Items.Add("製作中");
            cbox_status.Items.Add("待取件");
            cbox_status.Items.Add("已完成");

            cbox_tag.Items.Add("海報");
            cbox_tag.Items.Add("文宣");
            cbox_tag.Items.Add("名片");
            cbox_tag.Items.Add("書冊");
            cbox_tag.Items.Add("大圖");
        }

        private void btn_upload_pic_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "圖片檔案|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName; // 存原始路徑
                PictureBox1.Image = Image.FromFile(selectedImagePath); // 預覽
                PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

                fileName = Path.GetFileName(ofd.FileName);//取檔名
                string dest = Path.Combine(DBHelper.picture, fileName);//組路徑
                File.Copy(ofd.FileName, dest);//存進去

                MessageBox.Show($"上傳成功!檔案名稱{fileName}");
            }
        }
    }
}
