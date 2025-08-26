using Microsoft.SemanticKernel;
using Microsoft.Extensions.Logging;

namespace MewAgent.Agents;

public class RoutingAgent : ISpecializedAgent
{
    private readonly ILogger<RoutingAgent> _logger;
    private readonly Dictionary<string, string[]> _routingKeywords;
    
    public string Name => "Router";
    public string[] Capabilities => new[] { "routing", "intent-detection" };
    public string SystemPrompt => "Route user requests to appropriate specialist agents.";
    
    public RoutingAgent(ILogger<RoutingAgent> logger)
    {
        _logger = logger;
        
        _routingKeywords = new Dictionary<string, string[]>
        {
            ["recipe"] = new[] { "recipe", "cook", "meal", "dish", "ingredient", "food", "eat", "dinner", "lunch", "breakfast", "snack", "cuisine", "prepare" },
            ["hardware"] = new[] { "temperature", "temp", "cold", "warm", "freeze", "diagnostic", "maintenance", "power", "energy", "setting" },
            ["inventory"] = new[] { "inventory", "stock", "have", "what's in", "contents", "items", "available" }
        };
    }
    
    public Task<string> ProcessRequestAsync(
        string request, 
        Kernel kernel, 
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var intent = DetectIntent(request);
        _logger.LogInformation($"Detected intent: {intent} for request: {request}");
        return Task.FromResult(intent);
    }
    
    public string DetectIntent(string request)
    {
        if (string.IsNullOrWhiteSpace(request))
        {
            _logger.LogDebug("🔀 ROUTING: Empty request → default");
            return "default";
        }
            
        var lowerRequest = request.ToLowerInvariant();
        
        foreach (var (intent, keywords) in _routingKeywords)
        {
            var matchedKeywords = keywords.Where(keyword => lowerRequest.Contains(keyword)).ToArray();
            if (matchedKeywords.Any())
            {
                _logger.LogInformation("🔀 ROUTING: '{Request}' → {Intent} (matched: {Keywords})", 
                    request, intent, string.Join(", ", matchedKeywords));
                return intent;
            }
        }
        
        _logger.LogInformation("🔀 ROUTING: '{Request}' → default (no keywords matched)", request);
        return "default";
    }
}