using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Printing
{
    public partial class cart_uc : UserControl
    {
        public cart_uc()
        {
            InitializeComponent();
        }




        public void data(CartItem item)
        {
            lbl_name.Text = item.ProductName;
            lbl_quantity.Text = $"數量 : {item.Quantity.ToString()}";
            txt__subtotal.Text = item.Subtotal.ToString();

            string options = "";
            foreach (var op in item.options)
            {
                options += $"{op.OptionValue} ";
            }
            lbl_options.Text = options;
        }


        public event EventHandler delete;//刪除的事件
        private void button1_Click(object sender, EventArgs e)
        {
            delete?.Invoke(this, e);
        }
    }
}
