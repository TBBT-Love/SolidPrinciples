// See https://aka.ms/new-console-template for more information
using SingleResponsibilityPrinciple;
using SingleResponsibilityPrinciple.After;

Console.WriteLine("Hello, World!");
IPrintReport _printReport = new PrintReport();

ICreateReport _createReport = new CreateReport();
ISaveReport _saveReport = new SaveReport();

ReportManagerAfter reportManager = new ReportManagerAfter(_printReport, _createReport, _saveReport);

reportManager.CreateReport();
reportManager.PrintReport();
reportManager.SaveToFile("file:Path");
Console.ReadLine();



