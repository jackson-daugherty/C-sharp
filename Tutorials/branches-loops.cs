int a = 6;
int b = 6;
if ((a + b > 10) && (a == b))
    Console.WriteLine("The answer is greater than 10 AND the two numbers are equal.");
else
    Console.WriteLine("NO!!!!!!!!!!!!!!!");

int i = 0;

void ExploreIf()
{
    Console.WriteLine("Farpie Exploration");
    Console.WriteLine($"{i}");
}

while (i < 10)
{
    ExploreIf();
    i++;
}

i = 0;

do
{
    Console.WriteLine("This is.... meanwhile.... a do-while loop. Okay. It will run at least once....\n");
    ExploreIf();
    i++;
} while (i < 10);


for (int j = 0; j < 10; j++)
{
    Console.WriteLine($"My famous for loop. This is my Number: {j}");
}

for (int row = 1; row < 11; row++)
{
    for (char column = 'a'; column < 'k'; column++)
    {
        Console.WriteLine($"The cell is ({row}, {column})");
    }
}

Console.WriteLine("And don't forget my famous apple pie.");
Console.WriteLine("Here is the challenge:");

int farpie = 0;
for (int number = 0; number < 20; number++)
{
    if (number % 3 == 0)
    {
        farpie += number;
    }
}

Console.WriteLine($"Sum of farpie: {farpie}");