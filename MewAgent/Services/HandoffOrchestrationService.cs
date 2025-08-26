#pragma warning disable SKEXP0110, SKEXP0001 // Experimental SK features - Agent coordination

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.Extensions.Logging;
using MewAgent.Agents;

namespace MewAgent.Services;

/// <summary>
/// Orchestration service using Semantic Kernel's Agent Chat pattern
/// for dynamic agent coordination based on context and expertise requirements
/// </summary>
public class HandoffOrchestrationService
{
    private readonly Kernel _kernel;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<HandoffOrchestrationService> _logger;
    private readonly AgentGroupChat _groupChat;
    
    private readonly ChatCompletionAgent _generalAgent;
    private readonly ChatCompletionAgent _chefAgent;
    private readonly ChatCompletionAgent _maintenanceAgent;

    public HandoffOrchestrationService(Kernel kernel, ILoggerFactory loggerFactory)
    {
        _kernel = kernel;
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<HandoffOrchestrationService>();
        
        // Create SK ChatCompletion agents
        _generalAgent = HandoffAgents.CreateGeneralMew(kernel, loggerFactory);
        _chefAgent = HandoffAgents.CreateChefMew(kernel, loggerFactory);
        _maintenanceAgent = HandoffAgents.CreateMaintenanceMew(kernel, loggerFactory);
        
        // Create AgentGroupChat for coordinated multi-agent conversation
        _groupChat = new AgentGroupChat(_generalAgent, _chefAgent, _maintenanceAgent);
        
        _logger.LogInformation("🔀 AGENT-CHAT: Initialized with GeneralMew, ChefMew, and MaintenanceMew");
    }

    /// <summary>
    /// Process user request using Agent Group Chat pattern
    /// The system will coordinate between agents to provide the best response
    /// </summary>
    public async Task<string> ProcessRequestAsync(
        string userMessage, 
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
        {
            return "Please provide a message for me to help with.";
        }

        _logger.LogInformation("🔀 AGENT-CHAT: Processing request: '{Request}'", userMessage);
        progress?.Report("🔀 AGENT-CHAT: Starting agent coordination...");

        try
        {
            // Simple routing: determine which agent should handle the request based on keywords
            var selectedAgent = DetermineAgentForRequest(userMessage);
            
            progress?.Report($"🔀 AGENT-CHAT: Routing to {selectedAgent.Name}...");
            _logger.LogInformation("🔀 AGENT-CHAT: Selected agent {AgentName} for request", selectedAgent.Name);
            
            // Create a single-turn conversation with the selected agent
            var chatHistory = new ChatHistory();
            chatHistory.AddUserMessage(userMessage);
            
            var responses = new List<ChatMessageContent>();
            await foreach (var response in selectedAgent.InvokeAsync(chatHistory, cancellationToken: cancellationToken))
            {
                responses.Add(response.Message);
                // For single-turn, just get the first response
                break;
            }
            
            var finalResponse = responses.FirstOrDefault()?.Content ?? "I apologize, but I couldn't process your request.";
            
            progress?.Report("🔀 AGENT-CHAT: Response ready");
            _logger.LogInformation("🔀 AGENT-CHAT: Agent {AgentName} completed request successfully ({Length} chars)", 
                selectedAgent.Name, finalResponse.Length);
            
            return finalResponse;
        }
        catch (Exception ex)
        {
            var errorMessage = $"Agent chat coordination failed: {ex.Message}";
            _logger.LogError(ex, "🔀 AGENT-CHAT: Request processing failed - {ErrorType}: {ErrorMessage}", ex.GetType().Name, ex.Message);
            
            if (ex.InnerException != null)
            {
                _logger.LogError("🔀 AGENT-CHAT: Inner exception: {InnerErrorType}: {InnerErrorMessage}", 
                    ex.InnerException.GetType().Name, ex.InnerException.Message);
            }
            
            progress?.Report($"🔀 AGENT-CHAT: ❌ Error occurred");
            return errorMessage;
        }
    }

    /// <summary>
    /// Get information about the available agents and their capabilities
    /// </summary>
    public string GetAgentInfo()
    {
        return @"🔀 AGENT GROUP CHAT SYSTEM:

🤖 GeneralMew (Primary)
   - Handles basic refrigerator queries
   - Temperature, inventory, timers, system status
   - Coordinates with specialists when needed

👨‍🍳 ChefMew (Culinary Specialist) 
   - Recipe suggestions and cooking guidance
   - Meal planning and ingredient optimization
   - Food waste reduction strategies

🔧 MaintenanceMew (Technical Specialist)
   - Hardware diagnostics and troubleshooting
   - System maintenance guidance
   - Error resolution and safety protocols

The system uses SK AgentGroupChat for coordinated multi-agent collaboration and expertise sharing.";
    }

    /// <summary>
    /// Determine which agent should handle the request based on keywords and context
    /// </summary>
    private ChatCompletionAgent DetermineAgentForRequest(string userMessage)
    {
        var messageLower = userMessage.ToLower();

        // Route to ChefMew for cooking/recipe requests
        var recipeKeywords = new[] { "recipe", "cook", "cooking", "meal", "dish", "ingredient", "chef", "kitchen", "food", "dinner", "lunch", "breakfast" };
        if (recipeKeywords.Any(keyword => messageLower.Contains(keyword)))
        {
            return _chefAgent;
        }

        // Route to MaintenanceMew for technical/hardware requests
        var maintenanceKeywords = new[] { "broken", "repair", "fix", "error", "malfunction", "diagnostic", "maintenance", "problem", "issue", "noise" };
        if (maintenanceKeywords.Any(keyword => messageLower.Contains(keyword)))
        {
            return _maintenanceAgent;
        }

        // Default to GeneralMew for everything else
        return _generalAgent;
    }
}