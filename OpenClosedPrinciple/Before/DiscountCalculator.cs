using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.Before
{
    public class DiscountCalculator
    {
        public double Calculate(double amount, string customerType)
        {
            if (customerType == "Regular") return amount * 0.9;
            if (customerType == "Premium") return amount * 0.8;
            if (customerType == "VIP") return amount * 0.7;

            return amount;
        }
    }
}
