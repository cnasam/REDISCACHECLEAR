using StackExchange.Redis;

public class Program
{
    public static void Main()
    {

       //  string redisConnectionString = "10.192.5.42:6379";//---uat
        string redisConnectionString = "10.192.10.58:6379";//live
        var con = ConnectionMultiplexer.Connect($"{redisConnectionString},allowAdmin=true");
        var server = con.GetServer(redisConnectionString);
         server.FlushDatabase();
         Console.WriteLine("Current database flushed successfully.");
    }

}


