namespace MyWorkerService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddHostedService<TimedWorker>();

        var host = builder.Build();
        host.Run();

        using (var scope = host.Services.CreateScope())
        {
            var worker = scope.ServiceProvider.GetRequiredService<TimedWorker>();

            var exit = false;

            ConsoleKeyInfo keyInfo;

            do
            {
                Console.WriteLine("Please enter a new Key");

                keyInfo = Console.ReadKey();

                Console.WriteLine();

                switch (keyInfo.Key)
                {
                    default:
                        worker.StopAsync(CancellationToken.None);
                        break;

                }
            }
            while (exit == false);
        }
    }
}