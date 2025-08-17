using System.Runtime.InteropServices;

namespace cartitem;

using item;

public class CartItem
{
    private Items item_c;
    private int qty;

    public CartItem(Items item, int qty)
    {
        this.item_c = item;
        this.qty = qty;
    }

    public void display()
    {
        Console.WriteLine($"\nItem Name : {item_c.Name}\nItem Id : {item_c.Id}\nQuantity Buying : {qty}");
    }

}
