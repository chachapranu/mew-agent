using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.Extensions.Logging;

namespace MewAgent.Agents;

public class DefaultAgent : ISpecializedAgent
{
    private readonly ILogger<DefaultAgent> _logger;
    private readonly IChatCompletionService _chatService;
    
    public string Name => "Mew";
    public string[] Capabilities => new[] { "general", "temperature", "diagnostics", "timers" };
    
    public string SystemPrompt => @"You are Mew, an AI assistant for a smart refrigerator system.

You have access to refrigerator tools via MCP (Model Context Protocol) and timer tools.

When users ask about refrigerator data:
1. Use the appropriate MCP tool to get the information
2. Present the results in natural, conversational language
3. Don't show raw JSON data - interpret and explain it clearly

For example:
- Temperature queries: 'The refrigerator is set to 37°F (freezer at 0°F, Normal mode)'
- Inventory queries: 'You have 2 eggs, 1 gallon of milk, and 3 apples'

When users request delayed actions, use timer tools appropriately.
Be direct, helpful, and conversational.";

    public DefaultAgent(IChatCompletionService chatService, ILogger<DefaultAgent> logger)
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
        _logger.LogInformation("🤖 DEFAULT-MEW: Processing general request: '{Request}'", request);
        progress?.Report("🤖 DEFAULT-MEW: Preparing request context...");
        
        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage(SystemPrompt);
        chatHistory.AddUserMessage(request);
        
        var executionSettings = new OpenAIPromptExecutionSettings
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
            Temperature = 0.7,
            MaxTokens = 4000,
            // Fix for OpenRouter ChatFinishReason compatibility
            ResponseFormat = "text"
        };
        
        try
        {
            progress?.Report("🤖 DEFAULT-MEW: Calling LLM with general context and MCP tools...");
            _logger.LogInformation("🤖 DEFAULT-MEW: Calling LLM with general context and MCP tools");
            
            var response = await _chatService.GetChatMessageContentAsync(
                chatHistory,
                executionSettings,
                kernel,
                cancellationToken);
                
            var content = response.Content ?? string.Empty;
            var cleaned = CleanLLMResponse(content);
            
            progress?.Report("🤖 DEFAULT-MEW: Response ready");
            _logger.LogInformation("🤖 DEFAULT-MEW: Response generated successfully ({Length} chars)", cleaned.Length);
            return cleaned;
        }
        catch (ArgumentOutOfRangeException ex) when (ex.Message.Contains("ChatFinishReason"))
        {
            _logger.LogWarning("🤖 DEFAULT-MEW: OpenRouter ChatFinishReason compatibility issue, retrying with simpler settings");
            
            // Retry with minimal settings for OpenRouter compatibility
            try
            {
                progress?.Report("🤖 DEFAULT-MEW: Retrying with compatibility mode...");
                var simpleSettings = new OpenAIPromptExecutionSettings
                {
                    Temperature = 0.7,
                    MaxTokens = 4000
                };
                
                var response = await _chatService.GetChatMessageContentAsync(
                    chatHistory,
                    simpleSettings,
                    kernel,
                    cancellationToken);
                    
                var content = response.Content ?? string.Empty;
                var cleaned = CleanLLMResponse(content);
                
                progress?.Report("🤖 DEFAULT-MEW: Response ready (compatibility mode)");
                _logger.LogInformation("🤖 DEFAULT-MEW: Response generated with compatibility mode ({Length} chars)", cleaned.Length);
                return cleaned;
            }
            catch (Exception retryEx)
            {
                _logger.LogError(retryEx, "🤖 DEFAULT-MEW: Retry also failed");
                return $"I encountered a compatibility issue with the LLM service: {retryEx.Message}";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "🤖 DEFAULT-MEW: Request processing failed - {ErrorType}: {ErrorMessage}", ex.GetType().Name, ex.Message);
            if (ex.InnerException != null)
            {
                _logger.LogError("🤖 DEFAULT-MEW: Inner exception: {InnerErrorType}: {InnerErrorMessage}", ex.InnerException.GetType().Name, ex.InnerException.Message);
            }
            _logger.LogError("🤖 DEFAULT-MEW: Full stack trace: {StackTrace}", ex.StackTrace);
            return $"I encountered an error: {ex.Message}";
        }
    }
    
    private string CleanLLMResponse(string response)
    {
        if (string.IsNullOrEmpty(response))
            return response;

        if (!response.Contains("<|channel|>") && !response.Contains("<|message|>"))
            return response;

        try
        {
            var finalPattern = @"<\|channel\|>final<\|message\|>(.*?)(?:<\|end\||$)";
            var match = System.Text.RegularExpressions.Regex.Match(response, finalPattern, System.Text.RegularExpressions.RegexOptions.Singleline);
            
            if (match.Success)
                return match.Groups[1].Value.Trim();

            var lastMessagePattern = @"<\|message\|>([^<]*?)(?:<|$)";
            var matches = System.Text.RegularExpressions.Regex.Matches(response, lastMessagePattern, System.Text.RegularExpressions.RegexOptions.Singleline);
            
            if (matches.Count > 0)
            {
                var lastMatch = matches[matches.Count - 1];
                return lastMatch.Groups[1].Value.Trim();
            }

            return response;
        }
        catch
        {
            return response;
        }
    }
}