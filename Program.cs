// See https://aka.ms/new-console-template for more information
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using item;
using stock;

class Program
{

    public static void Main(string[] args)
    {
        Stock stock = new Stock();

        while (true)
        {
            Console.WriteLine("1. Login as Admin\n2.Login as Customer");
            int userChoice = int.Parse(Console.ReadLine());

            if (userChoice == 1)
            {
                int adminChoice = 0;
                while (adminChoice != 4)
                {
                    Console.WriteLine("1. Display All Items\n2.Add new item\n3. Delete item\n4. Back\nEnter your choice : ");
                    adminChoice = int.Parse(Console.ReadLine());

                    switch (adminChoice)
                    {
                        case 1:
                            stock.displayAll();
                            break;
                        case 2:
                            Console.Write("Enter Name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter Qty: ");
                            int qty = int.Parse(Console.ReadLine());
                            Console.Write("Enter Price: ");
                            decimal price = decimal.Parse(Console.ReadLine());
                            Console.Write("Enter Category: ");
                            string category = Console.ReadLine();

                            stock.addItem(name, qty, price, category);
                            break;
                        case 3:
                            Console.Write("Enter item id : ");
                            int id = int.Parse(Console.ReadLine());
                            stock.removeItem(id);
                            break;
                        default:
                            Console.WriteLine("this is defaul");
                            break;

                    }
                }
                
            }
        }



    }
}