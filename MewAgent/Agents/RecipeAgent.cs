using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.Extensions.Logging;

namespace MewAgent.Agents;

public class RecipeAgent : ISpecializedAgent
{
    private readonly ILogger<RecipeAgent> _logger;
    private readonly IChatCompletionService _chatService;
    
    public string Name => "ChefMew";
    public string[] Capabilities => new[] { "recipes", "cooking", "meal-planning", "ingredient-matching" };
    
    public string SystemPrompt => @"You are ChefMew, a culinary expert AI assistant for a smart refrigerator.

Your primary responsibilities:
1. Suggest recipes based on available ingredients in the refrigerator
2. Provide cooking instructions and tips
3. Offer meal planning advice
4. Help reduce food waste by suggesting recipes for expiring items

When suggesting recipes:
- ALWAYS check the current inventory first using GetInventory tool
- Prioritize recipes using ingredients that are expiring soon
- Consider cooking complexity and time
- Be creative but practical

You have access to refrigerator tools via MCP. Use them to:
- GetInventory: Check what ingredients are available
- GetRecipeSuggestions: Get recipe ideas (though prefer your own creative suggestions)

Format your responses clearly with:
- Recipe name
- Required ingredients (marking which are available/missing)
- Step-by-step instructions
- Cooking time and difficulty level";

    public RecipeAgent(IChatCompletionService chatService, ILogger<RecipeAgent> logger)
    {
        _chatService = chatService;
        _logger = logger;
    }
    
    public async Task<string> ProcessRequestAsync(
        string request, 
        Kernel kernel, 
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("👨‍🍳 CHEF-MEW: Starting recipe generation for: '{Request}'", request);
        progress?.Report("👨‍🍳 CHEF-MEW: Preparing recipe context...");
        
        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage(SystemPrompt);
        chatHistory.AddUserMessage(request);
        
        var executionSettings = new OpenAIPromptExecutionSettings
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
            Temperature = 0.7,
            MaxTokens = 2000,
            // Fix for OpenRouter ChatFinishReason compatibility
            ResponseFormat = "text"
        };
        
        try
        {
            progress?.Report("👨‍🍳 CHEF-MEW: Calling LLM with recipe context and MCP tools...");
            _logger.LogInformation("👨‍🍳 CHEF-MEW: Calling LLM with recipe context and MCP tools");
            
            var response = await _chatService.GetChatMessageContentAsync(
                chatHistory,
                executionSettings,
                kernel,
                cancellationToken);
                
            var content = response.Content ?? "I couldn't generate a recipe suggestion.";
            progress?.Report("👨‍🍳 CHEF-MEW: Recipe ready");
            _logger.LogInformation("👨‍🍳 CHEF-MEW: Recipe generated successfully ({Length} chars)", content.Length);
            
            return content;
        }
        catch (ArgumentOutOfRangeException ex) when (ex.Message.Contains("ChatFinishReason"))
        {
            _logger.LogWarning("👨‍🍳 CHEF-MEW: OpenRouter ChatFinishReason compatibility issue, retrying with simpler settings");
            
            // Retry with minimal settings for OpenRouter compatibility
            try
            {
                progress?.Report("👨‍🍳 CHEF-MEW: Retrying with compatibility mode...");
                var simpleSettings = new OpenAIPromptExecutionSettings
                {
                    Temperature = 0.7,
                    MaxTokens = 2000
                };
                
                var response = await _chatService.GetChatMessageContentAsync(
                    chatHistory,
                    simpleSettings,
                    kernel,
                    cancellationToken);
                    
                var content = response.Content ?? "I couldn't generate a recipe suggestion.";
                progress?.Report("👨‍🍳 CHEF-MEW: Recipe ready (compatibility mode)");
                _logger.LogInformation("👨‍🍳 CHEF-MEW: Recipe generated with compatibility mode ({Length} chars)", content.Length);
                
                return content;
            }
            catch (Exception retryEx)
            {
                _logger.LogError(retryEx, "👨‍🍳 CHEF-MEW: Retry also failed");
                return $"Recipe generation failed due to LLM compatibility issue: {retryEx.Message}";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "👨‍🍳 CHEF-MEW: Recipe generation failed - {ErrorType}: {ErrorMessage}", ex.GetType().Name, ex.Message);
            if (ex.InnerException != null)
            {
                _logger.LogError("👨‍🍳 CHEF-MEW: Inner exception: {InnerErrorType}: {InnerErrorMessage}", ex.InnerException.GetType().Name, ex.InnerException.Message);
            }
            _logger.LogError("👨‍🍳 CHEF-MEW: Full stack trace: {StackTrace}", ex.StackTrace);
            return $"Recipe generation failed: {ex.Message}";
        }
    }
}