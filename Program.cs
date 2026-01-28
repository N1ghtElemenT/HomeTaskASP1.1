namespace MyHomeWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            // Task 2
            app.MapGet("/", () => "Welcome to MyHomeWeb!");

            // Task 3
            app.MapGet("/hello/{name}", (string name) =>
            {
                return $"Hello, {name}!";
            });

            // Task 4
            app.MapGet("/api/status", () =>
            {
                return new
                {
                    message = "MyHomeWeb is running",
                    time = DateTime.Now
                };
            });

            app.Run();
        }
    }
}
