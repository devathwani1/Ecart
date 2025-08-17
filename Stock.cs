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
            Console.WriteLine($"Item Id  : {item.Id}\nItem Name : {item.Name}\nItem Quantity : {item.Quantity}\nItem Price : Rs. {item.Price}\nItem Cateogory : {item.Category}\n_________________________");
        }
    }

    public int addItem(string name, int qty, decimal price, string category)
    {
        Items item = new Items(name, price, qty, category);
        items.Add(item);
        return item.Id;
    }

    public int removeItem(int id)
    {
        foreach (var item in items)
        {
            if (item.Id == id)
            {
                items.Remove(item);
                return id;
            }
        }
        return -1;
    }
}
