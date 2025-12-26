// See https://aka.ms/new-console-template for more information
using OpenClosedPrinciple.After;
using OpenClosedPrinciple.Before;

Console.WriteLine("Deciding customer on run time!!");




ICustomerDiscount _vipCustomer = new VIPCustomerDiscount();

ICustomerDiscount _seasonalDiscount  = new SeasonalDiscount();
var activeDiscounts = new List<ICustomerDiscount>();
activeDiscounts.Add(_vipCustomer);

activeDiscounts.Add(_seasonalDiscount);

DiscountCalculatorManager discountCalculatorManager = new DiscountCalculatorManager();

Decimal disCountReceived  = discountCalculatorManager.Calculate(activeDiscounts, 111);
//_vipCustomer.GetDiscount(100);

Console.WriteLine("Discount Received, " +  disCountReceived);
Console.ReadLine();

