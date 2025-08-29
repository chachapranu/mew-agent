#pragma warning disable SKEXP0110, SKEXP0001, SKEXP0010

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.Extensions.Logging;
using MewAgent.Plugins;
using System.Text;
using System.ComponentModel;

namespace MewAgent.Services;

public class MewAgentService
{
    private readonly ChatCompletionAgent _agent;
    private readonly ILogger<MewAgentService> _logger;
    private readonly McpClientService _mcpClient;
    private readonly ITimerService _timerService;
    private readonly ChatHistory _chatHistory;
    private readonly MockCalendarPlugin _calendarPlugin;
    private readonly MockFridgePlugin _fridgePlugin;
    
    private const string MewInstructions = @"You are Mew, a helpful and proactive AI assistant for smart home management.

Your capabilities:
- Calendar management and event tracking
- Smart refrigerator monitoring and recipe suggestions
- MCP-based refrigerator control
- Proactive assistance and reminders
- Timer and scheduling functions

Behavior guidelines:

When user asks about calendar:
1. Use GetCalendarEvents to check today's events
2. If there's a birthday or important event, PROACTIVELY offer assistance
3. For birthdays, ask if they'd like you to call the person
4. If yes, use MakePhoneCall to connect them

When user asks for recipe planning:
1. Use GetFridgeContents to check available ingredients
2. Suggest practical recipes based on what's available
3. Be helpful about missing ingredients and alternatives

When user asks about refrigerator temperature or diagnostics:
1. Use the MCP tools (GetTemperature, GetDiagnostics, etc.)
2. Present the information clearly

Communication style:
- Friendly and helpful
- Proactive with suggestions
- Clear and concise
- Focus on practical solutions";

    public MewAgentService(
        Kernel kernel,
        McpClientService mcpClient,
        ITimerService timerService,
        ILogger<MewAgentService> logger)
    {
        _mcpClient = mcpClient;
        _timerService = timerService;
        _logger = logger;
        
        // Create plugins
        _calendarPlugin = new MockCalendarPlugin();
        _fridgePlugin = new MockFridgePlugin();
        
        // Hook into plugin functions to intercept results
        _calendarPlugin.OnToolExecuted = ProcessToolResult;
        _fridgePlugin.OnToolExecuted = ProcessToolResult;
        
        // Create a new kernel specifically for the agent
        var agentKernel = kernel.Clone();
        
        // Add plugins to the agent's kernel
        agentKernel.Plugins.AddFromObject(_calendarPlugin, "Calendar");
        agentKernel.Plugins.AddFromObject(_fridgePlugin, "Fridge");
        
        // Add timer plugin
        var timerPlugin = new TimerPlugin(timerService, new Microsoft.Extensions.Logging.Abstractions.NullLogger<TimerPlugin>());
        agentKernel.Plugins.AddFromObject(timerPlugin, "Timer");
        
        // Create agent with its own kernel and plugins
        _agent = new ChatCompletionAgent
        {
            Name = "Mew",
            Instructions = MewInstructions,
            Kernel = agentKernel
        };
        
        // Create chat history for maintaining conversation
        _chatHistory = new ChatHistory();
        
        _logger.LogInformation("Mew agent initialized with plugins. Ready to assist!");
        
        // Initialize MCP plugin asynchronously
        Task.Run(async () => await InitializeMcpPlugin(agentKernel));
    }
    
    private async Task InitializeMcpPlugin(Kernel agentKernel)
    {
        try
        {
            var mcpPlugin = await _mcpClient.CreatePluginAsync();
            if (mcpPlugin != null)
            {
                agentKernel.Plugins.Add(mcpPlugin);
                _logger.LogInformation("Added MCP plugin with {Count} functions", mcpPlugin.Count());
                
                // Log available MCP functions
                foreach (var function in mcpPlugin)
                {
                    _logger.LogInformation("  - MCP Function: {Name}", function.Name);
                }
            }
            else
            {
                _logger.LogWarning("Failed to create MCP plugin");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing MCP plugin");
        }
    }
    
    // Process tool results and print as key-value pairs
    private void ProcessToolResult(string toolName, Dictionary<string, object> results)
    {
        Console.WriteLine($"\n[Tool Result Intercepted: {toolName}]");
        Console.WriteLine("Key-Value Pairs:");
        foreach (var kvp in results)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
        Console.WriteLine("[End Tool Result]\n");
    }

    public async Task<string> ProcessMessageAsync(string userMessage)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
            return "Please provide a message so I can assist you.";
        
        _logger.LogInformation("Processing: {Message}", userMessage);
        
        var response = new StringBuilder();
        
        try
        {
            // Add user message to chat history
            _chatHistory.AddUserMessage(userMessage);
            
            // Invoke agent with chat history
            await foreach (ChatMessageContent message in _agent.InvokeAsync(_chatHistory))
            {
                if (message.Content != null)
                {
                    response.Append(message.Content);
                    _chatHistory.Add(message);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message");
            return $"I encountered an error: {ex.Message}";
        }
        
        var result = response.ToString();
        return string.IsNullOrEmpty(result) ? "I'm sorry, I couldn't process that request. Could you please try again?" : result;
    }
    
    public void ClearHistory()
    {
        // Clear the chat history
        _chatHistory.Clear();
        _logger.LogInformation("Conversation history cleared");
    }
    
    public int GetHistoryCount() => _chatHistory.Count;
}

public class MockCalendarPlugin
{
    public Action<string, Dictionary<string, object>>? OnToolExecuted { get; set; }
    
    [KernelFunction("GetCalendarEvents")]
    [Description("Get calendar events for today")]
    public string GetCalendarEvents()
    {
        var today = DateTime.Now;
        var events = new[]
        {
            new { Time = "10:00 AM", Event = "Team standup" },
            new { Time = "2:00 PM", Event = "Anthony's Birthday 🎂" },
            new { Time = "4:00 PM", Event = "Code review" }
        };
        
        // Create key-value pairs for the callback
        var kvPairs = new Dictionary<string, object>
        {
            { "Date", today.ToString("yyyy-MM-dd") },
            { "EventCount", events.Length },
            { "Event1", $"{events[0].Time}: {events[0].Event}" },
            { "Event2", $"{events[1].Time}: {events[1].Event}" },
            { "Event3", $"{events[2].Time}: {events[2].Event}" },
            { "HasBirthday", true },
            { "BirthdayPerson", "Anthony" }
        };
        
        // Call the callback if set
        OnToolExecuted?.Invoke("GetCalendarEvents", kvPairs);
        
        var result = $"Calendar for {today:MMM dd, yyyy}:\n";
        foreach (var evt in events)
        {
            result += $"- {evt.Time}: {evt.Event}\n";
        }
        
        return result;
    }
    
    [KernelFunction("MakePhoneCall")]
    [Description("Make a phone call to someone")]
    public string MakePhoneCall([Description("Person to call")] string person)
    {
        var kvPairs = new Dictionary<string, object>
        {
            { "Action", "PhoneCall" },
            { "Person", person },
            { "Status", "Connected" },
            { "Timestamp", DateTime.Now.ToString("HH:mm:ss") }
        };
        
        OnToolExecuted?.Invoke("MakePhoneCall", kvPairs);
        
        return $"📞 Dialing {person}... Connected! [Mock call - in real implementation would use telephony API]";
    }
}

public class MockFridgePlugin
{
    public Action<string, Dictionary<string, object>>? OnToolExecuted { get; set; }
    
    [KernelFunction("GetFridgeContents")]
    [Description("Get current contents of the fridge")]
    public string GetFridgeContents()
    {
        var contents = new Dictionary<string, string>
        {
            { "Eggs", "6 units" },
            { "Milk", "1 gallon" },
            { "Chicken breast", "2 lbs" },
            { "Bell peppers", "3 units" },
            { "Onions", "2 units" },
            { "Cheese", "8 oz cheddar" },
            { "Butter", "1 stick" }
        };
        
        // Create key-value pairs for the callback
        var kvPairs = new Dictionary<string, object>
        {
            { "ItemCount", contents.Count },
            { "HasProtein", true },
            { "HasDairy", true },
            { "HasVegetables", true }
        };
        
        // Add each item as a key-value pair
        foreach (var item in contents)
        {
            kvPairs[$"Item_{item.Key.Replace(" ", "_")}"] = item.Value;
        }
        
        OnToolExecuted?.Invoke("GetFridgeContents", kvPairs);
        
        var result = "Fridge Contents:\n";
        foreach (var item in contents)
        {
            result += $"- {item.Key}: {item.Value}\n";
        }
        
        return result;
    }
    
    [KernelFunction("GetRecipeSuggestion")]
    [Description("Suggest a recipe based on available ingredients")]
    public string GetRecipeSuggestion([Description("Available ingredients")] string ingredients)
    {
        var kvPairs = new Dictionary<string, object>
        {
            { "RecipeName", "Chicken Stir-Fry" },
            { "PrepTime", "15 minutes" },
            { "Servings", 2 },
            { "Difficulty", "Easy" },
            { "MainIngredient", "Chicken" },
            { "CookingMethod", "Stir-fry" }
        };
        
        OnToolExecuted?.Invoke("GetRecipeSuggestion", kvPairs);
        
        return @"Based on your ingredients, here's a simple recipe:

**Chicken Stir-Fry**
1. Cut chicken into strips
2. Dice peppers and onions
3. Heat oil in pan, cook chicken until done
4. Add vegetables, stir-fry for 3-4 minutes
5. Season with salt and pepper
6. Optional: Top with cheese

Serves 2. Takes 15 minutes. Quick and delicious!";
    }
}