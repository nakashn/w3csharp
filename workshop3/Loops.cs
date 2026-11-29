using System.Globalization;

public class Loops
{
    public void forloop()
    {
        Console.Write("Enter a number N: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int total = 0;
        for( int i = 0 ; i <=5; i++)
        {
            total = total + i;
            
        }
        Console.WriteLine(total);
    }

    public void WhileLoop()
    {
        int num = 1;
        while(num <= 20)
        {
            if (num == 15)
            {
                break;
            }
            if(num % 4 == 0)
            {
                num = num +1;
                continue;
            }
            Console.WriteLine(num);
            num = num +1;

        }

    }

}
