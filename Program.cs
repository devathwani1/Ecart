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
                while (adminChoice != 5)
                {
                    Console.WriteLine("\n1. Display All Items\n2.Add new item\n3. Delete item\n4. Update Quantity\n5. Back\nEnter your choice : ");
                    adminChoice = int.Parse(Console.ReadLine());

                    switch (adminChoice)
                    {
                        case 1:
                            stock.displayAll();
                            break;
                        case 2:
                            stock.addItem();
                            break;
                        case 3:
                            stock.removeItem();
                            break;
                        case 4:
                            stock.updateQuantity();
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