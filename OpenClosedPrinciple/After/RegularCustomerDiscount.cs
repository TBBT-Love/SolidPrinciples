using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.After
{
    internal class RegularCustomerDiscount : ICustomerDiscount
    {
        const decimal discountRate = 0.90M;
        public decimal GetDiscount(decimal amount)
        {
            return amount * discountRate;
        }
    }
}
