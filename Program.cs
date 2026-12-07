using System;
using SmartElectricityBillManagement.Models;
using SmartElectricityBillManagement.Services;


namespace SmartElectricityBillManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BillManager manager=new BillManager();
            int nextBillId = 1;
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== SMART ELECTRICITY MANAGEMENT =====");
                Console.WriteLine("1. Add Bill");
                Console.WriteLine("2. View Bills");
                Console.WriteLine("3. Search Bill");
                Console.WriteLine("4. Update Bill");
                Console.WriteLine("5. Delete Bill");
                Console.WriteLine("6. Pay Bill");
                Console.WriteLine("7. Monthly Report");
                Console.WriteLine("8. View Payment History");
                Console.WriteLine("9. Exit");

                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Customer ID: ");
                        int customerId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Meter ID: ");
                        int meterId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Previous Reading: ");
                        decimal previousReading = Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Enter Current Reading: ");
                        decimal currentReading = Convert.ToDecimal(Console.ReadLine());

                        Meter meter = new Meter(1, "MTR-001", customerId,
                                                previousReading, currentReading);

                        Tariff tariff = new Tariff(1, "Residential", 8, 100, 5);

                        Bill bill = new Bill(nextBillId++, customerId, meterId,
                      meter.CalculateUnits(), tariff);

                        manager.AddBill(bill);
                        Console.WriteLine("Total Bills:" + manager.GetTotalBills());
                        
                        break;

                    case 2:
                        manager.ViewAllBills();
                        break;

                    case 3:
                        Console.Write("Enter Bill ID: ");
                        int searchId = Convert.ToInt32(Console.ReadLine());

                        manager.SearchBillById(searchId);
                        break;

                    case 4:
                        Console.Write("Enter Bill ID: ");
                        int updateId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Bill Amount: ");
                        decimal newAmount = Convert.ToDecimal(Console.ReadLine());

                        manager.UpdateBill(updateId, newAmount);
                        break;

                    case 5:
                        Console.Write("Enter Bill ID to Delete: ");
                        int deleteId = Convert.ToInt32(Console.ReadLine());

                        manager.DeleteBill(deleteId);
                        break;

                    case 6:
                        Console.Write("Enter Bill ID: ");
                        int paymentBillId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Payment Amount: ");
                        decimal paymentAmount = Convert.ToDecimal(Console.ReadLine());

                        manager.PayBill(paymentBillId, paymentAmount);
                        break;

                    case 7:
                        Console.Write("Enter Month (1-12): ");
                        int month = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Year: ");
                        int year = Convert.ToInt32(Console.ReadLine());

                        manager.GenerateMonthlyReport(month, year);
                        break;
                    case 8:
                        Console.Write("Enter Bill ID: ");
                        int historyBillId = Convert.ToInt32(Console.ReadLine());

                        manager.ViewPaymentHistory(historyBillId);
                        break;

                    case 9:
                        running = false;
                        Console.WriteLine("Thank you for using our system!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
        
    

