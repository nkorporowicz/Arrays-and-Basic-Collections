Dictionary<string, int> priceList = new Dictionary<string, int>();

priceList.Add("Sword", 100);
priceList.Add("Shield", 75);
priceList.Add("Potion", 20);

Console.WriteLine("Current price list:");

foreach(KeyValuePair<string, int> item in priceList)
{
    Console.WriteLine(item.Key + " - " + item.Value + " gold");    
}

string newItem;

while (true)
{
    Console.WriteLine("Enter the name of a new item:");
    newItem = Console.ReadLine() ?? "";

    newItem = newItem.Trim();

    if (string.IsNullOrWhiteSpace(newItem))
    {
        Console.WriteLine("Item name cannot be empty!");
        continue;
    }

    if (priceList.ContainsKey(newItem))
    {
        Console.WriteLine("This item already exists!");
        continue;
    }

    break;
}

int newPrice;

while (true)
{
    Console.WriteLine("Enter the item price:");

    if (int.TryParse(Console.ReadLine(), out newPrice) && newPrice >= 0)
    {
        break;
    }
    Console.WriteLine("Invalid price! Enter a non-negative integer.");
}

priceList.Add(newItem, newPrice);

Console.WriteLine("Item added successfully!");

string searchedItem;

while (true)
{
    Console.WriteLine("Enter the name of the item you want to find:");
    searchedItem = Console.ReadLine()?? "";
    searchedItem = searchedItem.Trim();

    if (!string.IsNullOrWhiteSpace(searchedItem))
    {
        break;
    }

    Console.WriteLine("Item name cannot be empty!");
}

if (priceList.ContainsKey(searchedItem))
{
    Console.WriteLine("Item found! Price: " + priceList[searchedItem] + " gold");
}
else
{
    Console.WriteLine("Item not found!");
}

Console.WriteLine("Updated price list:");

foreach (KeyValuePair<string, int> item in priceList)
{
    Console.WriteLine(item.Key + " - " + item.Value + " gold");
}