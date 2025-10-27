Console.WriteLine("enter the number");
int num = Convert.ToInt32(Console.ReadLine());
switch (num)
{
    case 1:
        Console.WriteLine("sunday");
        break;
    case 2:
        Console.WriteLine("monday");
        break;
    case 3:
        Console.WriteLine("tuesday");
        break;
    case 4:
        Console.WriteLine("wenesday");
        break;
    case 5:
        Console.WriteLine("thursday");
        break;
    case 6:
        Console.WriteLine("friday");
        break;
    case 7:
        Console.WriteLine("saturday");
        break;
    default:
        Console.WriteLine("invalid input");
        break;
}
Console.WriteLine("enter the month");
int month = Convert.ToInt32(Console.ReadLine());
if (month > 12 || month < 1)
    Console.WriteLine("invalid input");
else if (month == 1)
    Console.WriteLine("31 days in this month");
else if (month == 2)
    Console.WriteLine("28 days in this month");
else if (month == 3)
    Console.WriteLine("31 days in this month");
else if (month == 4)
    Console.WriteLine("30 days in this month");
else if (month == 5)
    Console.WriteLine("31 days in this month");
else if (month == 6)
    Console.WriteLine("30 days in this month");
else if (month == 7)
    Console.WriteLine("31 days in this month");
else if (month == 8)
    Console.WriteLine("31 days in this month");
else if (month == 9)
    Console.WriteLine("30 days in this month");
else if (month == 10)
    Console.WriteLine("31 days in this month");
else if (month == 11)
    Console.WriteLine("30 days in this month");
else if (month == 12)
    Console.WriteLine("31 days in this month");


