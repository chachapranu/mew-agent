#pragma warning disable SKEXP0110, SKEXP0001 // Experimental SK features

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Agents.Orchestration;
using Microsoft.SemanticKernel.Agents.Orchestration.Handoff;
using Microsoft.SemanticKernel.Agents.Runtime.InProcess;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace MewAgent.Services;

/// <summary>
/// Comprehensive examples of IAgentRuntime implementations and usage patterns
/// for Microsoft.SemanticKernel.Agents v1.63.0-preview
/// </summary>
public class IAgentRuntimeExamples
{
    private readonly Kernel _kernel;

    public IAgentRuntimeExamples(Kernel kernel)
    {
        _kernel = kernel;
    }

    /// <summary>
    /// Example 1: InProcessRuntime - The primary IAgentRuntime implementation
    /// </summary>
    public async Task<string> ExampleInProcessRuntime()
    {
        // ✅ InProcessRuntime is the main implementation of IAgentRuntime in SK 1.63.0-preview
        InProcessRuntime runtime = new InProcessRuntime();
        await runtime.StartAsync();

        try
        {
            // Create sample agents
            var generalAgent = CreateSampleAgent("GeneralAssistant");

            // Configure handoff orchestration - using the pattern that works
            var handoffs = OrchestrationHandoffs.StartWith(generalAgent);
            var orchestration = new HandoffOrchestration(handoffs, generalAgent);

            // ✅ Correct HandoffOrchestration.InvokeAsync signature
            var result = await orchestration.InvokeAsync(
                "Hello, I need help with a technical question", 
                runtime,  // IAgentRuntime parameter
                CancellationToken.None
            );

            return result.ToString() ?? "No result";
        }
        finally
        {
            // Ensure runtime completes processing
            await runtime.RunUntilIdleAsync();
        }
    }

    /// <summary>
    /// Example 2: Runtime lifecycle management
    /// Note: InProcessRuntime is the primary runtime implementation
    /// Custom runtime implementations are not currently exposed in the public API
    /// </summary>
    public async Task ExampleRuntimeLifecycle()
    {
        InProcessRuntime runtime = new InProcessRuntime();
        
        // Start the runtime
        await runtime.StartAsync();
        
        // Check if runtime is running (if property is available)
        // Note: API may vary - check actual InProcessRuntime properties
        
        // Use runtime for orchestration
        var agent = CreateSampleAgent("LifecycleExample");
        var handoffs = OrchestrationHandoffs.StartWith(agent);
        var orchestration = new HandoffOrchestration(handoffs, agent);
        
        var result = await orchestration.InvokeAsync(
            "Test runtime lifecycle",
            runtime,
            CancellationToken.None
        );
        
        // Clean up: run until idle
        await runtime.RunUntilIdleAsync();
        
        // Note: InProcessRuntime may implement IDisposable - check documentation
        // If so, consider using 'using' statement for automatic disposal
    }

    /// <summary>
    /// Example 3: Multiple HandoffOrchestration patterns with InProcessRuntime
    /// Note: In v1.63.0-preview, only HandoffOrchestration is available
    /// Other orchestration types like ConcurrentOrchestration may be in different packages
    /// </summary>
    public async Task ExampleMultipleHandoffOrchestrations()
    {
        InProcessRuntime runtime = new InProcessRuntime();
        await runtime.StartAsync();

        try
        {
            // Create different agents for different handoff scenarios
            var primaryAgent = CreateSampleAgent("PrimaryAgent");
            var backupAgent = CreateSampleAgent("BackupAgent");

            // Scenario 1: Basic handoff orchestration
            var handoffs1 = OrchestrationHandoffs.StartWith(primaryAgent);
            var orchestration1 = new HandoffOrchestration(handoffs1, primaryAgent);
            
            var result1 = await orchestration1.InvokeAsync(
                "Handle primary task", 
                runtime, 
                CancellationToken.None
            );

            // Scenario 2: Alternative handoff orchestration
            var handoffs2 = OrchestrationHandoffs.StartWith(backupAgent);
            var orchestration2 = new HandoffOrchestration(handoffs2, backupAgent);
            
            var result2 = await orchestration2.InvokeAsync(
                "Handle backup task",
                runtime,
                CancellationToken.None
            );

            Console.WriteLine($"Primary result: {result1}");
            Console.WriteLine($"Backup result: {result2}");
        }
        finally
        {
            await runtime.RunUntilIdleAsync();
        }
    }

    /// <summary>
    /// Example 4: Best practices for InProcessRuntime usage
    /// </summary>
    public async Task BestPracticesExample()
    {
        // Best Practice: Check if InProcessRuntime implements IDisposable
        // For now, use standard pattern without using statement
        var runtime = new InProcessRuntime();
        
        try
        {
            await runtime.StartAsync();

            // Your orchestration logic here
            var agent = CreateSampleAgent("BestPracticeAgent");
            var handoffs = OrchestrationHandoffs.StartWith(agent);
            var orchestration = new HandoffOrchestration(handoffs, agent);

            // Best Practice: Always use CancellationToken
            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            
            var result = await orchestration.InvokeAsync(
                "Test message",
                runtime,
                cts.Token
            );

            Console.WriteLine($"Result: {result}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation was cancelled due to timeout");
        }
        finally
        {
            // Best Practice: Always run until idle before cleanup
            await runtime.RunUntilIdleAsync();
        }
    }

    /// <summary>
    /// Helper method to create sample agents
    /// </summary>
    private ChatCompletionAgent CreateSampleAgent(string name)
    {
        return new ChatCompletionAgent
        {
            Name = name,
            Instructions = $"You are {name}, a helpful AI assistant.",
            Kernel = _kernel
        };
    }
}

/// <summary>
/// Summary of Agent Runtime implementations in Microsoft.SemanticKernel.Agents v1.63.0-preview:
/// 
/// 1. ✅ InProcessRuntime - Primary runtime implementation
///    - Package: Microsoft.SemanticKernel.Agents.Runtime.InProcess v1.63.0-preview
///    - Import: using Microsoft.SemanticKernel.Agents.Runtime.InProcess;
///    - Usage: InProcessRuntime runtime = new InProcessRuntime();
///    - Required for HandoffOrchestration.InvokeAsync(string, runtime, CancellationToken)
/// 
/// 2. ❓ Alternative runtime implementations
///    - Currently only InProcessRuntime is available in v1.63.0-preview
///    - Custom runtime implementations are not exposed in public API
///    - InProcessRuntime handles all current orchestration scenarios
/// 
/// 3. 🔄 Future enhancements (planned for 2025):
///    - Enterprise-ready runtime implementations
///    - AutoGen framework integration improvements
///    - General availability release (Q1 2025)
///    - Enhanced multi-agent orchestration capabilities
/// 
/// Required packages for HandoffOrchestration:
/// - Microsoft.SemanticKernel.Agents.Core (1.63.0)
/// - Microsoft.SemanticKernel.Agents.Orchestration (1.63.0-preview)  
/// - Microsoft.SemanticKernel.Agents.Runtime.InProcess (1.63.0-preview)
/// 
/// Key Methods:
/// - await runtime.StartAsync() - Initialize the runtime
/// - await orchestration.InvokeAsync(input, runtime, cancellationToken) - Execute orchestration
/// - await runtime.RunUntilIdleAsync() - Cleanup before disposal
/// </summary>