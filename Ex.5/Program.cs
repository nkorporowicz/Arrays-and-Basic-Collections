
int[] artifacts = { 104, 208, 315, 421, 512, 630, 745, 890, 950 };

int left = 0;
int right = artifacts.Length - 1;

int searched;

Console.WriteLine("Provide artifact's id:");

while (!int.TryParse(Console.ReadLine(), out searched))
{
    Console.WriteLine("Incorrect format. Provide number once again:");
}

int foundIndex = -1;
bool found = false;

while (left <= right)
{
    int middle = (left + right) / 2;

    if (artifacts[middle] == searched)
    {
        foundIndex = middle;
        found = true;
        break;
    }
    else if (artifacts[middle] < searched)
    {
        left = middle + 1;
    }
    else
    {
        right = middle - 1;
    }
}

if (found)
{
    Console.WriteLine("Artifact found at index: " + foundIndex);
}
else
{
    Console.WriteLine("Artifact not found.");
}