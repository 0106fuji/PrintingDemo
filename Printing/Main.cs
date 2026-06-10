using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Printing
{
    public partial class Main : Form
    {
        public Member MainUser;

        List<Product> products = new List<Product>();//放Product的list
        List<CartItem> cartItems = new List<CartItem>();//結帳用


        public Main(Member User)//LoginUser跑來這邊
        {
            InitializeComponent();
            MainUser = User;
        }

        private void Main_Load(object sender, EventArgs e)
        {
            lblwelcome.Text = $"Welcome!{MainUser.UserName}";
            LoadProduce();
            information();
        }




        private void nightForm1_Click(object sender, EventArgs e)
        {

        }



        void LoadProduce()
        {
            listView1.Clear();

            ImageList image = new ImageList();
            image.ImageSize = new Size(100, 100);
            image.ColorDepth = ColorDepth.Depth32Bit;


            //SqlConnection conn = new SqlConnection(DBHelper.ConnectionString);

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();

                string sqlview = "SELECT * FROM Products";

                using (SqlCommand cmd = new SqlCommand(sqlview, conn))
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    int index = 0;//ListView從0開始讀

                    while (rdr.Read())
                    {
                        Product product = new Product();
                        product.ProductID = (int)rdr["ProductID"];
                        product.ProductName = rdr["ProductName"].ToString();
                        product.ProductDec = rdr["Description"].ToString();
                        product.ProductBasePrice = (decimal)rdr["BasePrice"];
                        product.ProductImage = rdr["ImagePath"].ToString();
                        product.ProductTag = rdr["ProductsTag"].ToString();

                        products.Add(product);//把生出的每筆物件放進list裡

                        string img = Path.Combine(DBHelper.picture, product.ProductImage);

                        if (File.Exists(img))
                        {
                            image.Images.Add(Image.FromFile(img));
                        }
                        else
                        {
                            image.Images.Add(SystemIcons.Question.ToBitmap());
                        }

                        ListViewItem listViewP = new ListViewItem($"{product.ProductName}\n{product.ProductDec}", index);
                        listViewP.Tag = product.ProductID;
                        listView1.Items.Add(listViewP);

                        index++;
                    }


                    listView1.LargeImageList = image;
                }




            }
        }

        public void listView1_ItemActivate(object sender, EventArgs e)
        {
            //開啟
            Customized customForm = new Customized();
            int index = listView1.SelectedItems[0].Index;
            customForm.P1 = products[index];//傳給客製化視窗
            customForm.M1 = MainUser;//傳給客製化視窗

            //傳內容回來
            if (customForm.ShowDialog() == DialogResult.OK)
            {
                CartItem item = customForm.cartresult;//客製化視窗裡的內容
                cartItems.Add(item);//結帳統計用的

                cart_uc uc = new cart_uc();
                uc.data(item);//把客製化視窗裡的內容放進uc裡


                uc.delete += (s, ev) =>
                {
                    flowLayoutPanel1.Controls.Remove(uc); //刪除按了Delete的uc
                    cartItems.Remove(item);//結帳統計用的
                    UpdateTotal();
                };

                flowLayoutPanel1.Controls.Add(uc);
                UpdateTotal();
            }
        }

        private void btn_checkout_Click(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Controls.Count == 0)
            {
                MessageBox.Show("購物車是空的！");
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                // 開始交易
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    //先加進orders
                    string orderstr = @"INSERT INTO Orders (MemberID, OrderDate, TotalAmount, Status) 
                    VALUES (@MemberID, @OrderDate, @TotalAmount, @Status) SELECT SCOPE_IDENTITY();";

                    int orderID;
                    using (SqlCommand cmd = new SqlCommand(orderstr, conn, transaction))
                    {
                        decimal totalAmount = cartItems.Sum(x => x.Subtotal);//把每筆的總價加在一起
                        cmd.Parameters.AddWithValue("@MemberID", MainUser.ID);
                        cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmd.Parameters.AddWithValue("@Status", "待審稿");

                        orderID = Convert.ToInt32(cmd.ExecuteScalar());
                        //SELECT SCOPE_IDENTITY()取到的ID，往下存Orderitem用
                    }

                    foreach (CartItem item in cartItems)
                    {
                        string orderitemstr = @"INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice, Subtotal, Note, PrintFile)
                        VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @Subtotal, @Note, @PrintFile);
                        SELECT SCOPE_IDENTITY();";

                        int orderitemID;
                        using (SqlCommand cmd = new SqlCommand(orderitemstr, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderID", orderID);
                            cmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                            cmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            cmd.Parameters.AddWithValue("@Subtotal", item.Subtotal);
                            cmd.Parameters.AddWithValue("@Note", string.IsNullOrWhiteSpace(item.Note) ? (object)DBNull.Value : item.Note);
                            cmd.Parameters.AddWithValue("@PrintFile", string.IsNullOrWhiteSpace(item.PrintFile) ? (object)DBNull.Value : item.PrintFile);

                            orderitemID = Convert.ToInt32(cmd.ExecuteScalar());
                            //SELECT SCOPE_IDENTITY()取到的ID，往下存Orderitemoption用
                        }

                        foreach (Option op in item.options)
                        {
                            string sqlOption = @"INSERT INTO OrderItemsOptions (OrderItemID, ProductOptionID, OptionType, OptionValue, PriceAdjust)
                            VALUES (@OrderItemID, @ProductOptionID, @OptionType, @OptionValue, @PriceAdjust);";

                            using (SqlCommand cmd = new SqlCommand(sqlOption, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OrderItemID", orderitemID);
                                cmd.Parameters.AddWithValue("@ProductOptionID", op.ProductOptionID);
                                cmd.Parameters.AddWithValue("@OptionType", op.OptionType);
                                cmd.Parameters.AddWithValue("@OptionValue", op.OptionValue);
                                cmd.Parameters.AddWithValue("@PriceAdjust", op.PriceAdjust);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit(); //全部成功才寫入
                    MessageBox.Show("訂單送出成功！");
                    cartItems.Clear();
                    flowLayoutPanel1.Controls.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback(); //出錯就全部取消
                    MessageBox.Show($"訂單送出失敗！{ex.Message}");
                }

                UpdateTotal();
            }

        }

        void UpdateTotal()
        {
            txt_total.Text = cartItems.Sum(x => x.Subtotal).ToString();
        }//購物車總價計算

        void load_order()
        {
            string sql = @"SELECT OrderID, OrderDate, TotalAmount, Status 
            FROM Orders 
            WHERE MemberID = @MemberID
            ORDER BY OrderDate DESC";

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", MainUser.ID);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgv_order.DataSource = dt;

                }
            }
        }//查詢訂單

        void information()
        {
            lbl_name.Text = MainUser.UserName;
            lbl_email.Text = MainUser.UserEmail;
            txt_phone.Text = MainUser.Phone;
        }//基本資料

        private void btn_search_Click(object sender, EventArgs e)
        {
            load_order();
        }

        private void btn_save_phone_Click(object sender, EventArgs e)
        {
            string newPhone = txt_phone.Text.Trim();

            if (!string.IsNullOrEmpty(newPhone))//檢查新號碼的格式
            {
                string pattern1 = @"^09[0-9]{8}$";

                if (!Regex.IsMatch(newPhone, pattern1))
                {
                    MessageBox.Show("電話號碼格式不正確!請重新填寫!");
                    return;
                }
            }

            string sql = "UPDATE Members SET Phone = @Phone WHERE MemberID = @MemberID";

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Phone", newPhone);
                    cmd.Parameters.AddWithValue("@MemberID", MainUser.ID);
                    cmd.ExecuteNonQuery();
                }
            }

            // 更新main裡的資料
            MainUser.Phone = newPhone;
            MessageBox.Show("儲存成功!");
        }//改電話號碼

        private void btn_save_password_Click(object sender, EventArgs e)
        {
            string oldpassword = MainUser.Password;

            string newpassword = txt_newpassword.Text.Trim();

            string newpasswordcheck = txt_newpasswordcheck.Text.Trim();

            if (oldpassword == newpassword || newpassword != newpasswordcheck)
            {
                MessageBox.Show("密碼不符合。請重新填寫!");
                return;
            }

            string sql = "UPDATE Members SET PasswordHash = @Password WHERE MemberID = @MemberID";

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Password", newpassword);
                    cmd.Parameters.AddWithValue("@MemberID", MainUser.ID);
                    cmd.ExecuteNonQuery();
                }
            }

            MainUser.Password = newpassword;
            MessageBox.Show("儲存成功!");
        }//改密碼

        private void moonButton1_Click(object sender, EventArgs e)
        {
            load_order();
        }
    }
}
