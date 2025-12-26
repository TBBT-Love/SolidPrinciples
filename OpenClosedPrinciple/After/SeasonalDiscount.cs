using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.After
{
    public class SeasonalDiscount : ICustomerDiscount
    {
        public decimal GetDiscount(decimal amount)
        {
            return amount * 0.10M;// get extra seasonal discount
        }
    }
}
