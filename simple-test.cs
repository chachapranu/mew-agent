using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MewAgent.Services;
using MewAgent.Plugins;

namespace MewAgent.Test;

class SimpleTest
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Simple Agent Test ===");
        
        // Setup services
        var services = ConfigureServices();
        var serviceProvider = services.BuildServiceProvider();
        
        var logger = serviceProvider.GetRequiredService<ILogger<SimpleTest>>();
        var agent = serviceProvider.GetRequiredService<MewAgentService>();
        
        try
        {
            await agent.InitializeAsync();
            
            // Test 1: Recipe question
            Console.WriteLine("\n🧪 TEST 1: Recipe Question");
            Console.WriteLine("Question: What recipes can I make with chicken?");
            
            var response1 = await agent.ProcessMessageAsync("What recipes can I make with chicken?");
            Console.WriteLine($"Response: {response1}");
            
            // Test 2: Temperature question  
            Console.WriteLine("\n🧪 TEST 2: Temperature Question");
            Console.WriteLine("Question: What's the current temperature?");
            
            var response2 = await agent.ProcessMessageAsync("What's the current temperature?");
            Console.WriteLine($"Response: {response2}");
            
            // Show available agents
            Console.WriteLine("\n🤖 Available Agents:");
            var agents = agent.GetAvailableAgents();
            foreach (var agentInfo in agents)
            {
                Console.WriteLine($"  • {agentInfo}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        finally
        {
            serviceProvider.Dispose();
        }
        
        Console.WriteLine("\n✅ Test completed!");
    }
    
    static IServiceCollection ConfigureServices()
    {
        var services = new ServiceCollection();
        
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
        
        services.AddSingleton<IConfiguration>(configuration);
        
        // Register logging
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Warning); // Reduce noise
        });
        
        // Register services
        services.AddSingleton<McpClientService>();
        services.AddSingleton<ITimerService, TimerService>();
        services.AddSingleton<MewAgentService>();
        services.AddHttpClient();
        
        return services;
    }
}