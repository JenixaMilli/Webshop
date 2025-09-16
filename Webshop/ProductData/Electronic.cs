using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Webshop.ProductData
{
    public class Electronic : Product
    {
        public int WarrantyYears;

        public override string ProductInformation()
        {
            return $"{Name} is of brand {Brand}, price is {Price}, och has warranty is {WarrantyYears} ";
        }
    }
}
