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
    public partial class Login : Form
    {

        public Member LoginUser = new Member();

        string managerID = "M1";
        string managerPassword = "123456";

        public bool IsAdmin { get; set; } = false;

        public Login()
        {
            InitializeComponent();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string email = txt_email.Text;
            string password = txt_password.Text;


            if ((!string.IsNullOrEmpty(email)) && (!string.IsNullOrEmpty(password)))//確認都有填寫完畢
            {
                if (metroComboBox1.SelectedItem.ToString() == "用戶")
                {
                    SqlConnection conn = new SqlConnection(DBHelper.ConnectionString);
                    conn.Open();

                    string search = "SELECT * FROM Members WHERE (Email = @email);";
                    SqlCommand cmd = new SqlCommand(search, conn);
                    cmd.Parameters.AddWithValue("@email", email);

                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.Read())
                    {
                        string DBpwd = rdr["PasswordHash"].ToString();//資料庫裡的密碼

                        if (DBpwd == password)
                        {//登入成功
                            Member LoginMember = new Member();

                            LoginMember.ID = (int)rdr["MemberID"];
                            LoginMember.UserName = rdr["Name"].ToString();
                            LoginMember.UserEmail = rdr["Email"].ToString();
                            LoginMember.Password = rdr["PasswordHash"].ToString();
                            LoginMember.Phone = rdr["Phone"].ToString();

                            rdr.Close();
                            conn.Close();

                            MessageBox.Show($"歡迎你，{LoginMember.UserName}");

                            IsAdmin = false;
                            LoginUser = LoginMember;
                            DialogResult = DialogResult.OK;

                        }
                        else
                        {//登入失敗
                            MessageBox.Show("帳號或密碼錯誤!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("帳號或密碼錯誤!");
                    }

                }
                else if (metroComboBox1.SelectedItem.ToString() == "管理員")
                {
                    if (managerPassword == password)
                    {//登入成功
                        Member LoginMember = new Member();

                        
                        MessageBox.Show($"歡迎你，管理員");

                        IsAdmin = true;
                        DialogResult = DialogResult.OK;

                    }
                    else
                    {//登入失敗
                        MessageBox.Show("帳號或密碼錯誤!");
                    }
                }

            }
            else
            {
                MessageBox.Show("請填寫完整信息!");
            }



        }



        private void btn_SignUp_Click(object sender, EventArgs e)
        {
            Register NewMember = new Register();
            NewMember.ShowDialog();

        }

        private void txt_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            metroComboBox1.Items.Add("用戶");
            metroComboBox1.Items.Add("管理員");
            metroComboBox1.SelectedIndex = 0;
        }

        private void metroComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
