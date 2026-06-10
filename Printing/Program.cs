using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Printing
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            Login login = new Login();//型別要宣告成Login才能讀到Login裡的東西!!(就是這個login.LoginUser)

            if (login.ShowDialog() == DialogResult.OK)
            {
                if (login.IsAdmin)
                {
                    Application.Run(new Backstage());
                }
                else
                {
                    Application.Run(new Main(login.LoginUser));
                }
                
            }




        }


    }
}
