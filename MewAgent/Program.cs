using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using MewAgent.Services;
using MewAgent.Plugins;

namespace MewAgent;

class Program
{
    static async Task Main(string[] args)
    {
        var services = ConfigureServices();
        var serviceProvider = services.BuildServiceProvider();
        
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        var agent = serviceProvider.GetRequiredService<MewAgentService>();
        
        logger.LogInformation("Starting Mew Agent...");
        
        try
        {
            await RunConsoleLoop(agent, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Fatal error occurred");
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            var mcpClient = serviceProvider.GetService<McpClientService>();
            mcpClient?.Dispose();
            serviceProvider.Dispose();
        }
    }
    
    static IServiceCollection ConfigureServices()
    {
        var services = new ServiceCollection();
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
        
        services.AddSingleton<IConfiguration>(configuration);
        
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });
        
        var builder = Kernel.CreateBuilder();
        
        var apiKey = configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured");
        var modelId = configuration["OpenAI:ModelId"] ?? "gpt-4";
        var endpoint = configuration["OpenAI:Endpoint"];
        
        if (!string.IsNullOrEmpty(endpoint))
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(endpoint);
            
            builder.AddOpenAIChatCompletion(
                modelId: modelId,
                apiKey: apiKey,
                httpClient: httpClient);
        }
        else
        {
            builder.AddOpenAIChatCompletion(modelId, apiKey);
        }
        
        var kernel = builder.Build();
        services.AddSingleton(kernel);
        
        services.AddSingleton<McpClientService>();
        services.AddSingleton<ITimerService, TimerService>();
        services.AddSingleton<MewAgentService>();
        
        services.AddHttpClient();
        
        return services;
    }
    
    static async Task RunConsoleLoop(MewAgentService agent, ILogger<Program> logger)
    {
        Console.Clear();
        Console.WriteLine("Mew Agent - Smart Home Assistant");
        Console.WriteLine("=================================");
        Console.WriteLine();
        
        ShowHelp();
        
        var testScenarios = new[]
        {
            "Check my calendar for today",
            "What ingredients do I have in the fridge?",
            "Plan a recipe for dinner"
        };
        
        Console.WriteLine("\nTest Scenarios (type number to run):");
        for (int i = 0; i < testScenarios.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {testScenarios[i]}");
        }
        
        int messageCount = 0;
        const int maxMessages = 10;
        
        while (messageCount < maxMessages)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"\nYou [{messageCount + 1}/{maxMessages}]: ");
            Console.ResetColor();
            
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                messageCount++;
                if (messageCount >= maxMessages)
                {
                    Console.WriteLine($"\n[Reached {maxMessages} message limit]");
                    break;
                }
                continue;
            }
            
            if (input.StartsWith("/"))
            {
                if (!await HandleCommand(input, agent))
                    break;
                continue;
            }
            
            if (int.TryParse(input, out int scenario) && scenario > 0 && scenario <= testScenarios.Length)
            {
                input = testScenarios[scenario - 1];
                Console.WriteLine($"Running scenario: {input}");
            }
            
            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nMew: ");
                Console.ResetColor();
                
                var response = await agent.ProcessMessageAsync(input);
                Console.WriteLine(response);
                
                messageCount++;
                
                if (messageCount >= maxMessages)
                {
                    Console.WriteLine($"\n[Reached {maxMessages} message limit to prevent infinite loops]");
                    break;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing message");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }
        }
        
        Console.WriteLine("\nThank you for using Mew Agent. Goodbye!");
    }
    
    static void ShowHelp()
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("  /help   - Show this help");
        Console.WriteLine("  /clear  - Clear conversation history");
        Console.WriteLine("  /quit   - Exit");
        Console.WriteLine();
    }
    
    static async Task<bool> HandleCommand(string command, MewAgentService agent)
    {
        switch (command.ToLower())
        {
            case "/help":
                ShowHelp();
                return true;
                
            case "/clear":
                agent.ClearHistory();
                Console.WriteLine("History cleared.");
                return true;
                
            case "/quit":
            case "/exit":
                return false;
                
            default:
                Console.WriteLine($"Unknown command: {command}");
                return true;
        }
    }
}