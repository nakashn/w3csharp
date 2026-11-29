public class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;
        string result = (username == null)? "username is not available" : username;
        Console.WriteLine(result);

        string user = username ?? "username not available";
        Console.WriteLine(user);
        username??= "Akash";
        Console.WriteLine(username);      
    }
}
