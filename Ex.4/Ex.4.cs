int[] artifacts = { 104, 208, 315, 104, 421, 512, 208, 630};
int id = 0;
bool correctData = false;

while (!correctData)
{
    Console.WriteLine("Provide id of the artifact: ");
    string enteringData = Console.ReadLine()!;

    if (int.TryParse(enteringData, out id))
    {
        correctData = true;
    }
    else
    {
        Console.WriteLine("Error! Provide correct numerous id.");
    }
}

int indexOfFirstAppearance = -1;
int numberOfAppearances = 0;

for (int i = 0; i < artifacts.Length; i++)
{
    if (artifacts[i] == id)
    {
        if (indexOfFirstAppearance == -1)
        {
            indexOfFirstAppearance = i;
        }

        numberOfAppearances++;
    }
}

if (indexOfFirstAppearance != -1)
{
    Console.WriteLine("Artifact found!");
    Console.WriteLine("Index of first appearance: " + indexOfFirstAppearance);
    Console.WriteLine("Number of appearances: " + numberOfAppearances);
}
else
{
    Console.WriteLine("Artifact not found.");
}