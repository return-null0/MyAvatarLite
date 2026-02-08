using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyAvatarLite;

// 1. Setup the Host Builder (The Container)
using IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        
        // This tells .NET: "When someone asks for an HttpClient, configure it with this BaseAddress."
        services.AddHttpClient<IUserService, UserService>(client =>
        {
            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
        });
    })
    .Build();

// 2. Create a Scope to resolve services (simulating a request scope)
using (var scope = host.Services.CreateScope())
{
    // Ask the container for the implementation of IUserService
    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

    Console.WriteLine("Fetching User #1...");
    var user = await userService.GetUserByIdAsync(1);

    if (user != null)
    {
        Console.WriteLine($"User Found: {user.Name}");
        Console.WriteLine($"Company: {user.Company.Name}");
        Console.WriteLine($"Motto: {user.Company.CatchPhrase}");
    }
    
    Console.WriteLine("\nFetching All Users...");
    var allUsers = await userService.GetAllUsersAsync();
    foreach(var u in allUsers) 
    {
        Console.WriteLine($"- {u.Name} ({u.Email})");
    }
}