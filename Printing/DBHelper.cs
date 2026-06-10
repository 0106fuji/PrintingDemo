using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Printing
{
    public class DBHelper
    {

        public static string ConnectionString = "Server=DESKTOP-6BOQ4J3;Database=PrintingOrderDB;Integrated Security = True; TrustServerCertificate=True;";

        public static string picture = @"C:\Users\User\Desktop\c#練習\Printing\pic\";
        public static string printfile = @"C:\Users\User\Desktop\c#練習\Printing\PrintingPic\";

        public static int LoginID = 0;
        public static string LoginUserName = "";
        public static string LoginUserEmail = "";
        public static string LoginPassword = "";
        public static string LoginUserPhone = "";


    }
}
