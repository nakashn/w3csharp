class DayFinder
{
     public void FindDay()
    {
        Console.Write("Enter number 1-7");
        int day = Convert.ToInt32(Console.ReadLine());

        switch (day)
        {
            case 1:
                Console.WriteLine("Sunday");
                break;

            case 2:
                Console.WriteLine("Monday");
                break;
            
            case 3:
                Console.WriteLine("Tue");
                break;

            case 4:
                Console.WriteLine("wed");
                break;

            case 5:
                Console.WriteLine("Thus");
                break;

            case 6:
                Console.WriteLine("Fri");
                break;
            case 7:
                Console.WriteLine("Sat");
                break;

            default:
                Console.WriteLine("invalid number ");
                break;

        }
    }
}