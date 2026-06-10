using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Printing
{
    public partial class Customized : Form
    {
        public Product P1 = new Product();
        public Member M1 = new Member();

        public string newFileName = "";
        private string filePath = "";
        public int quantity = 0;
        public decimal UnitPrice = 0;
        public decimal Subtotal = 0;
        public CartItem cartresult = new CartItem();

        public Customized()
        {
            InitializeComponent();
            
        }

        private void Customized_Load(object sender, EventArgs e)
        {
            lbl_pname.Text = P1.ProductName;//商品名稱當標題

            INeedComboBoxThankYou();
        }
        
        void INeedComboBoxThankYou()
        {
            CrownComboBox a = new CrownComboBox();//放數量的
            a.Location = new Point(180, 20);

            if (P1.ProductTag == "海報")
            {
                a.Items.AddRange(new string[] { "5", "10", "20", "50", "100", "200", "500" });
            }
            else if (P1.ProductTag == "名片")
            {
                a.Items.AddRange(new string[] { "1", "2", "3", "5", "10", "20", "50" });
            }
            else if (P1.ProductTag == "文宣")
            {
                a.Items.AddRange(new string[] { "10", "20", "30", "50", "100", "200", "500" });
            }

            a.SelectedIndex = 0;

            panel2.Controls.Add(a);//放品名旁邊

            a.SelectedIndexChanged += (s, e) =>
            {
                txt_price.Text = INeedTotalPriceThankYou().ToString();
            };

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {

                conn.Open();

                string sqlcbox = $"SELECT * FROM ProductOptions where ProductID = @id ORDER BY IsMultiple, OptionType;";
                //用IsMultiple排把複選都放最下面

                using (SqlCommand cmd = new SqlCommand(sqlcbox, conn))
                {
                    cmd.Parameters.AddWithValue("@id", (int)P1.ProductID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {

                        Dictionary<string, List<ProductOption>> Options = new Dictionary<string, List<ProductOption>>();

                        while (rdr.Read())//這邊把值裝進去
                        {

                            string type = rdr["OptionType"].ToString();

                            ProductOption value = new ProductOption();
                            value.ProductOptionID = (int)rdr["ProductOptionID"];//Combobox要的ID從這裡拿
                            value.OptionType = rdr["OptionType"].ToString();
                            value.OptionValue = rdr["OptionValue"].ToString();
                            value.PriceAdjust = (decimal)rdr["PriceAdjust"];
                            value.IsMultiple = (bool)rdr["IsMultiple"];

                            if (!Options.ContainsKey(type))
                            {
                                Options[type] = new List<ProductOption>();
                                //給新的key(type)對應一個新的value(new List<ProductOption>())
                            }

                            Options[type].Add(value);//全部裝進去裝進去

                        }
                        //=======================================================
                        int y = 20;

                        foreach (var op in Options)
                        {
                            //生一個新標籤
                            Label lbl = new Label();
                            lbl.Text = op.Key;
                            lbl.ForeColor = Color.White;
                            lbl.Font = new Font("微軟正黑體", 12);
                            lbl.Location = new Point(50, y);
                            panel1.Controls.Add(lbl);
                            //==================================================



                            //是不是複選的判斷
                            if (op.Value[0].IsMultiple)//用第一個選項的bool確認整組是不是複選
                            {


                                foreach (var vv in op.Value)
                                {
                                    CrownCheckBox cb = new CrownCheckBox();

                                    cb.Location = new Point(160, y);
                                    cb.Text = vv.OptionValue.ToString();
                                    cb.Tag = vv;//CheckBox要的加價跟ID都從這邊拿


                                    cb.CheckedChanged += (s, e) =>
                                    {
                                        txt_price.Text = INeedTotalPriceThankYou().ToString();
                                    };

                                    panel1.Controls.Add(cb);//放進panel1裡面

                                    y += 30;
                                }

                            }
                            else
                            {
                                //生一個新combobox
                                PoisonComboBox cc = new PoisonComboBox();
                                cc.Location = new Point(160, y);

                                foreach (var v in op.Value)//把Value放進combobox
                                {
                                    cc.Items.Add(v);//類別裡override寫過只會顯示OptionValue
                                }

                                cc.SelectedIndexChanged += (s, e) =>
                                {
                                    txt_price.Text = INeedTotalPriceThankYou().ToString();
                                };
                                cc.SelectedIndex = 0;

                                //把計算方法放進選擇的事件裡


                                panel1.Controls.Add(cc);//放進panel1裡面
                            }

                            y += 30;//下一組的位置
                        }
                    }
                }

            }

        }//客製化選項在這裡

        decimal INeedTotalPriceThankYou()
        {
            decimal total = 0;

            total = P1.ProductBasePrice;

            foreach (var c in panel1.Controls)
            {

                if (c is PoisonComboBox cc)
                {
                    ProductOption t = cc.SelectedItem as ProductOption;

                    total += t.PriceAdjust;
                }
                else if (c is CrownCheckBox cb && cb.Checked)
                {
                    ProductOption t = cb.Tag as ProductOption;

                    total += t.PriceAdjust;
                }


            }

            UnitPrice = total;

            foreach (var c in panel2.Controls)
            {
                if (c is CrownComboBox a)
                {
                    quantity = Int32.Parse(a.SelectedItem.ToString());

                    total = total * quantity;
                }

            }

            Subtotal = total;
            return total;

        }//計算價格在這裡

        public CartItem Cart()
        {

            CartItem cart = new CartItem();
            //for 購物車顯示名稱
            cart.ProductName = P1.ProductName;
            
            //for 這個客製化視窗的商品
            cart.ProductID = P1.ProductID;
            cart.Quantity = quantity;
            cart.UnitPrice = UnitPrice;
            cart.Subtotal = Subtotal;

            //for訂單
            cart.PrintFile = newFileName;
            cart.Note = txt_note.Text;

            //for 客製化選項的內容

            foreach (var c in panel1.Controls)
            {
                if (c is PoisonComboBox cc)//裝combobox
                {
                    ProductOption t = cc.SelectedItem as ProductOption;
                    Option op = new Option();
                    op.ProductOptionID = t.ProductOptionID;
                    op.OptionType = t.OptionType;
                    op.OptionValue = t.OptionValue;
                    op.PriceAdjust = t.PriceAdjust;

                    cart.options.Add(op);
                }
                else if (c is CrownCheckBox cb && cb.Checked)//裝checkbox
                {
                    ProductOption t = cb.Tag as ProductOption;
                    Option op = new Option();
                    op.ProductOptionID = t.ProductOptionID;
                    op.OptionType = t.OptionType;
                    op.OptionValue = t.OptionValue;
                    op.PriceAdjust = t.PriceAdjust;

                    cart.options.Add(op);
                }


            }
            cartresult = cart;
            return cart;
        }//購物車內容在這裡

        private void btn_upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "上傳列印檔案(可接受jpg、jpeg、png、pdf)";
            ofd.Filter = "檔名|*.jpg;*.jpeg;*.png;*.pdf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string ex = Path.GetExtension(ofd.FileName);//上傳檔案的副檔名

                //上傳的檔案的新名字
                newFileName = $"{DateTime.Now.ToString("yyMMddHHmmss")}ProductID{P1.ProductID}FOR{M1.ID}{ex}";

                //上傳的檔案的路徑
                string dest = Path.Combine(DBHelper.printfile, newFileName);
                //把檔案送到指定路徑順便給新檔名
                File.Copy(ofd.FileName, dest);

                MessageBox.Show("檔案上傳完畢!");
            }
        }

        private void btn_cart_Click(object sender, EventArgs e)
        {
            
            Cart();

            DialogResult = DialogResult.OK;//要回傳給main的
            Close();
        }
    }
}
