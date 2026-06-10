using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printing
{
    internal class ProductOption
    {
        public int ProductOptionID { get; set; }
        public string OptionValue { get; set; }
        public decimal PriceAdjust { get; set; }

        public bool IsMultiple { get; set; }

        public override string ToString()
        {
            //把這個類別的ToString()改成只顯示OptionValue
            //for comboxbox
            return OptionValue;
        }

        public string OptionType { get; set; }
        //購物車用
        //動態生成的Type另外裝
    }
}
