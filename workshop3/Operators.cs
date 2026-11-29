public class Operators
{
    public void Add(int a , int b)
    {
        Console.WriteLine(a + b);
    }
    public void Subtract(int a, int b)
    {
        Console.WriteLine(a - b);
    }

    public void Multiply(int a, int b)
    {
        Console.WriteLine(a * b);
    }
    public void Divide(int a, int b)
    {
        Console.WriteLine(a / b);
    }
    public void CheckOddEven(int num)
    {
        string result = (num % 2 == 0) ? "Even" :"Odd";
        Console.WriteLine(result);
    
    }
}