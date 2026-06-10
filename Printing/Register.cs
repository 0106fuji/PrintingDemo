using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Printing
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void btn_signup_Click(object sender, EventArgs e)
        {
            string Name = txt_Name.Text;
            string Phone = txt_Phone.Text;
            string Email = txt_Email.Text;
            string Password = txt_Password.Text;
            string Check = txt_PasswordCheck.Text;


            //檢查1(必要欄位有沒有填)
            if ((string.IsNullOrEmpty(Name)) || (string.IsNullOrEmpty(Email)) ||
                (string.IsNullOrEmpty(Password)) || (string.IsNullOrEmpty(Check)))
            {
                lbl_Notice.Text = "請填寫所有所需欄位!";
                return;
            }

            //檢查2(帳號的格式對不對)
            string pattern = @"^[a-zA-Z0-9._]+$";

            if (!Regex.IsMatch(Name, pattern))
            {
                lbl_Notice.Text = "帳戶名稱僅供使用大小寫英文與數字!請重新填寫!";
                return;
            }



            //檢查3(有填Phone的話格式對不對)
            if (!string.IsNullOrEmpty(Phone))//如果有填非必要的Phone
            {
                string pattern1 = @"^09[0-9]{8}$";

                if (!Regex.IsMatch(Phone, pattern1))
                {
                    lbl_Notice.Text = "電話號碼格式不正確!請重新填寫!";
                    return;
                }
            }

            //檢查4(Email的格式對不對)
            string pattern2 = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            if (!Regex.IsMatch(Email, pattern2))
            {
                lbl_Notice.Text = "Email格式不正確!請重新填寫!";
                return;
            }

            //檢查5(密碼相不相符)
            if (Password != Check)
            {
                lbl_Notice.Text = "密碼不相同!請重新填寫!";
                return;
            }

            //這裡開始insert!
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();

                string insert = "INSERT INTO Members(Name,Email,Phone,PasswordHash) VALUES (@Name,@Email,@Phone,@PasswordHash)";

                using (SqlCommand cmd = new SqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", Name);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@Phone", String.IsNullOrEmpty(Phone) ?(object)DBNull.Value :Phone);
                    cmd.Parameters.AddWithValue("@PasswordHash", Password);

                    cmd.ExecuteNonQuery();
                }


            }

            MessageBox.Show("註冊成功!");
            Close();



        }
    }
}
