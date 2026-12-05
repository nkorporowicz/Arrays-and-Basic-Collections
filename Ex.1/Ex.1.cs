int[] goldInRounds = { 5, 12, 0, 8, 15};

Console.WriteLine("Number of rounds: " + goldInRounds.Length);

Console.WriteLine("Gold collected in each rounds:");

for (int i = 0; i < goldInRounds.Length; i++)
{
    Console.WriteLine("Round " + (i + 1) + ": " + goldInRounds[i]);
}

int sumGold = 0;

foreach (int gold in goldInRounds)
{
    sumGold += gold;
}
Console.WriteLine("Total gold: " + sumGold);

double averageGold = (double)sumGold / goldInRounds.Length;

Console.WriteLine("Average gold per round: " + averageGold);

int numberOfRounds = 0;

foreach (int gold in goldInRounds)
{
    if (gold >= 10)
    {
        numberOfRounds++;
    }
}
Console.WriteLine("Rounds with at least 10 gold: " + numberOfRounds);

Console.WriteLine("Gold in reverse order:");

for (int i = goldInRounds.Length - 1; i >= 0; i--)
{
    Console.WriteLine(goldInRounds[i]);
}