using Microsoft.SemanticKernel;

namespace MewAgent.Agents;

public interface ISpecializedAgent
{
    string Name { get; }
    string[] Capabilities { get; }
    string SystemPrompt { get; }
    
    Task<string> ProcessRequestAsync(
        string request, 
        Kernel kernel, 
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default);
}