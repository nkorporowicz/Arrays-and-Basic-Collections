List<string> backpack = new List<string>
{
  "Sword",
  "Potion",
  "Map"  
};

Console.WriteLine("Items in backpack:");

foreach (string item in backpack)
{
    Console.WriteLine(item);
}

Console.WriteLine("Number of items: " + backpack.Count);

string newItem;

while (true)
{
    Console.WriteLine("Enter the name of a new item:");
    newItem = Console.ReadLine()??"";
    newItem = newItem.Trim();

    if (string.IsNullOrWhiteSpace(newItem))
    {
        Console.WriteLine("Item name cannot be empty!");
        continue;
    }

    break;
}

backpack.Add(newItem);

Console.WriteLine("Item added successfully!");

string removedItem;

while (true)
{
    Console.WriteLine("Enter the name of the itemn you want to remove:");
    removedItem = Console.ReadLine()??"";
    removedItem = removedItem.Trim();

    if (string.IsNullOrWhiteSpace(removedItem))
    {
        Console.WriteLine("Item name cannot be empty!");
        continue;
    }

    break;
}

bool wasRemoved = backpack.Remove(removedItem);

if (wasRemoved)
{
    Console.WriteLine("Item removed successfully!");
}
else
{
    Console.WriteLine("Item not found in backpack!");
}

Console.WriteLine("Updated backpack:");

foreach(string item in backpack)
{
    Console.WriteLine(item);
}

Console.WriteLine("Number of items: " + backpack.Count);