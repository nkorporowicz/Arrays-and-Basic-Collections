int[,] map =
{
    { 5, 0, 12, 3},
    { 8, 15, 2, 0},
    { 4, 7, 20, 6}
};

int rows = map.GetLength(0);
int columns = map.GetLength(1);
int sumGold = 0;
int max = map[0, 0];
int maxRow = 0;
int maxColumn = 0;

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write(map[i, j] + "\t");
        sumGold += map[i, j];

        if (map[i,j] > max)
        {
            max = map[i, j];
            maxRow = i;
            maxColumn = j;
        }
    }

    Console.WriteLine();
}

//wyświetlanie wyników
Console.WriteLine("Number of rows: " + rows);
Console.WriteLine("Number of columns: " + columns);
Console.WriteLine("Total amount of gold: " + sumGold);
Console.WriteLine("Maxium value: " + max);
Console.WriteLine("Row: " + maxRow);
Console.WriteLine("Coulmn: " + maxColumn);