public class CheckAge
{
  public void AgeChecker()
    {
        
        int age = Convert.ToInt32(Console.ReadLine());
        if (age < 13) {
            Console.WriteLine("child");
        }else if (age >= 13 && age <= 19)
        {
            Console.WriteLine("teenager");
        }
        else
        {
            Console.WriteLine("adult");
        }
    }  
}