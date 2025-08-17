using System.ComponentModel;
using System.Runtime.InteropServices;
using item;

namespace stock;

public class Stock
{
    private List<Items> items = [];
    public void displayAll()
    {
        foreach (var item in items)
        {
            item.display();
        }
    }

    public void addItem()
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();
        Console.Write("Enter Qty: ");
        int qty = int.Parse(Console.ReadLine());
        Console.Write("Enter Price: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.Write("Enter Category: ");
        string category = Console.ReadLine();
        Items item = new Items(name, price, qty, category);
        items.Add(item);
        Console.WriteLine($"Added a new item with id : {item.Id}");
    }

    public void removeItem()
    {
        Console.Write("Enter item id : ");
        int id = int.Parse(Console.ReadLine());
        foreach (var item in items)
        {
            if (item.Id == id)
            {
                items.Remove(item);
                Console.WriteLine($"Removed a item with id : {id}");
                return;
            }
        }
        Console.WriteLine($"Fail to remove item (id not found)");
    }

    public void updateQuantity()
    {
        Console.Write("Enter item id : ");
        int id = int.Parse(Console.ReadLine());
        foreach (var item in items)
        {
            if (item.Id == id)
            {
                Console.WriteLine($"Selected Item : ");
                item.display();
                Console.Write("Select from below : \n1. Add Quantity\n2. Deduct Quantity\nEnter your choice : ");
                int choice = int.Parse(Console.ReadLine());
                Console.Write("Enter Quantity : ");
                int quantity = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        item.addStock(quantity);
                        break;
                    case 2:
                        item.deductStock(quantity);
                        break;
                    default:
                        Console.WriteLine("Not valid!");
                        break;
                }
                Console.WriteLine("Updated Item : ");
                item.display();
                return;
            }
        }
        Console.WriteLine($"Item not found");
    }
}
