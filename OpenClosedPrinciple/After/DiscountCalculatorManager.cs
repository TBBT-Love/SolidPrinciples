using OpenClosedPrinciple.After;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.Before
{
    public class DiscountCalculatorManager
    {
      private readonly  List<ICustomerDiscount>? _customerDiscount = new List<ICustomerDiscount>();
      //  private readonly List<ILogger> _loggers = new List<ILogger>();
        public decimal Calculate(List<ICustomerDiscount> customerDiscounts, decimal amount)
        {
            decimal finalDiscountAmount =  0.0M;

            foreach (var discount in customerDiscounts)
            {
                finalDiscountAmount += discount.GetDiscount(100);
            }
            return finalDiscountAmount;
        }
    }
}
