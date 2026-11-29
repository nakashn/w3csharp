using System;

class Program
{
    static void Main(string[] args)
    {
        Operators oper = new Operators();

        oper.Add(10, 5);
        oper.Subtract(10, 5);
        oper.Multiply(10, 5);
        oper.Divide(10, 5);
        oper.CheckOddEven(10);

        NullOperations nullOp = new NullOperations();

        nullOp.PerformNullChecks();

        CheckAge checkAge = new CheckAge();
        checkAge.AgeChecker();

        DayFinder dayFinder = new DayFinder();

        dayFinder.FindDay();

        Loops obj = new Loops();
        obj.forloop();

        obj.WhileLoop();


    }
}