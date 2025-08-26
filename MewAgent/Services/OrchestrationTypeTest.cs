#pragma warning disable SKEXP0110, SKEXP0001

using Microsoft.SemanticKernel.Agents.Orchestration;

// Let's test what orchestration types are available
namespace MewAgent.Services;

public class OrchestrationTypeTest
{
    public void TestAvailableTypes()
    {
        // Let's see what types are available in the Orchestration namespace
        
        // Try these (comment out ones that don't compile):
        
        // ✅ Known to work:
        // var handoffOrch = new HandoffOrchestration(handoffs, agent);
        
        // ❓ Test these:
        // var concurrent = new ConcurrentOrchestration(); 
        // var sequential = new SequentialOrchestration();
        // var groupChat = new GroupChatOrchestration();
        
        // The goal is to see what's actually available in v1.63.0-preview
    }
}