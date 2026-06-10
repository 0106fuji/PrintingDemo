using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Printing
{
    public class Member
    {
        public int ID { get; set; }



        private string _UserName = "";
        public string UserName
        {
            get { return _UserName; }

            set
            {
                if (value != "")
                {
                    _UserName = value;
                }
                else
                {
                    MessageBox.Show("請輸入你的名字!");
                }
            }
        }


        private string _UserEmail = "";
        public string UserEmail
        {
            get { return _UserEmail; }

            set
            {
                if (value != "")
                {
                    _UserEmail = value;
                }
                else
                {
                    MessageBox.Show("請輸入你的信箱!");
                }
            }
        }


        private string _Password = "";
        public string Password
        {
            get { return _Password; }

            set
            {
                if (value != "")
                {
                    _Password = value; //新寫入的值(Value)要寫右邊!!!才能寫進去
                }
                else
                {
                    MessageBox.Show("請輸入你的密碼!");
                }
            }
        }

        public string Phone { get; set; }


    }
}
