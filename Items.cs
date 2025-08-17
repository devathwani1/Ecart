namespace item;



public class Items
{

    private string[] categories = [
        "kitchen",
        "decoration",
        "entertainment",
        "accessroies",
        "toys"
    ];

    private Random rand = new Random();
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Category { get; set; }

    public Items(string item_name, decimal item_price, int item_qty, string item_cat)
    {

        Id = rand.Next(10000, 99999);
        Name = item_name;
        Price = item_price;
        Quantity = item_qty;
        Category = item_cat;

        if (categories.Contains(item_cat))
        {
            Category = item_cat;
        }
        else
        {
            Console.WriteLine("This category does not exists setting it to default!");
            Category = "default";
        }

    }

    public void display()
    {
         Console.WriteLine($"_________________________\nItem Id  : {Id}\nItem Name : {Name}\nItem Quantity : {Quantity}\nItem Price : Rs. {Price}\nItem Cateogory : {Category}\n_________________________");
    }

    public int addStock(int n)
    {
        Quantity += n;
        return Quantity;
    }
    public int deductStock(int n)
    {
        if (Quantity < n)
        {
            Console.WriteLine("Not enough quantity avaiable!");
            return -1;
        }
        else
        {
            Quantity -= n;
            return Quantity;
        }
        
    }

    
}
