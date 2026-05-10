//variable
Random random = new Random();
int reel1, reel2, reel3;

//process
Console.WriteLine("Welcom to Sec2 Casino");
Console.WriteLine("Press any key to start");
Console.ReadKey();

reel1 = random.Next(1, 4);
reel2 = random.Next(1, 4);
reel3 = random.Next(1, 4);
//在C plus里面，1，3指从一到3以下

switch (reel1)
{
    case 1:
        Console.Write(" @ ");
        break;
    case 2:
        Console.Write(" & ");
        break;
    case 3:
        Console.Write(" # ");
        break;

}

switch (reel2)
{
    case 1:
        Console.Write(" @ ");
        break;
    case 2:
        Console.Write(" & ");
        break;
    case 3:
        Console.Write(" # ");
        break;

}

switch (reel3)
{
    case 1:
        Console.Write(" @ ");
        break;
    case 2:
        Console.Write(" & ");
        break;
    case 3:
        Console.Write(" # ");
        break;

}

if (reel1 == reel2 && reel1 == reel3)
    Console.WriteLine("\nYou win");

else if (reel1 == reel2 || reel1 == reel3 || reel2 == reel3)
    Console.WriteLine("\nSo close,Try again");

else
    Console.WriteLine("\nBetter luck next time");

Console.ReadKey();