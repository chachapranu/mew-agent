# Multi-Agent System Requirements - Mew Agent
## Based on Latest Semantic Kernel (2025)

## Architecture Overview

Transform the current single-agent refrigerator system into a multi-agent orchestrated system using Semantic Kernel's latest Agent Framework patterns.

## Core Components

### 1. Agent Types

#### RoutingAgent (ChatCompletionAgent)
```csharp
// Analyzes user intent and routes to appropriate specialist
public class RoutingAgent : ChatCompletionAgent
{
    Name = "Router",
    Instructions = @"You are a routing agent. Analyze the user's request and determine 
                    which specialist agent should handle it:
                    - Recipe/Cooking requests → RecipeAgent
                    - Temperature/Hardware → HardwareAgent
                    - General queries → DefaultAgent"
}
```

#### RecipeAgent (ChatCompletionAgent)  
```csharp
// Specialized in recipes and cooking
public class RecipeAgent : ChatCompletionAgent
{
    Name = "ChefMew",
    Instructions = @"You are a culinary expert with access to the refrigerator inventory.
                    Provide personalized recipe suggestions based on available ingredients.
                    Consider dietary preferences and cooking complexity."
}
```

#### HardwareAgent (ChatCompletionAgent)
```csharp
// Handles refrigerator hardware control
public class HardwareAgent : ChatCompletionAgent
{
    Name = "TechMew",
    Instructions = @"You manage refrigerator hardware: temperature, diagnostics, and maintenance.
                    Provide clear technical information and control the appliance safely."
}
```

### 2. Orchestration Pattern

Use **Sequential Orchestration** for this phase:
- User request → RoutingAgent → Specialist Agent → Response

```csharp
// Sequential pattern for request routing
SequentialOrchestration orchestration = new(routingAgent, specialistAgent)
{
    LoggerFactory = loggerFactory
};
```

### 3. Agent Group Chat (Alternative Approach)

For more complex interactions:
```csharp
AgentGroupChat chat = new(routingAgent, recipeAgent, hardwareAgent)
{
    ExecutionSettings = new()
    {
        // Use routing agent to select next speaker
        SelectionStrategy = new KernelFunctionSelectionStrategy(
            routingFunction,
            kernel
        ),
        
        // Terminate after specialist responds
        TerminationStrategy = new KernelFunctionTerminationStrategy(
            terminationFunction,
            kernel
        )
        {
            MaximumIterations = 3  // Router → Specialist → Complete
        }
    }
};
```

## Implementation Plan

### Phase 1: Foundation (Current Sprint)
1. **Setup Agent Framework**
   ```bash
   dotnet add package Microsoft.SemanticKernel.Agents.Core --version 1.45.0
   dotnet add package Microsoft.SemanticKernel.Agents.Orchestration --prerelease
   ```

2. **Create Base Agents**
   - Abstract base: `RefrigeratorAgent` (extends ChatCompletionAgent)
   - Concrete: `RoutingAgent`, `RecipeAgent`, `HardwareAgent`

3. **Simple Routing Logic**
   - Keyword-based initially
   - Upgrade to LLM-based intent detection later

### Phase 2: Integration
1. **Wire into MewAgentService**
   - Keep existing functionality as fallback
   - Add agent orchestration layer

2. **MCP Tool Access**
   - All agents share access to MCP tools via Kernel
   - Recipe agent prioritizes inventory tools
   - Hardware agent prioritizes control tools

3. **Maintain Timer System**
   - Timer integration remains with main service
   - Agents can request timer creation via shared kernel

### File Structure
```
MewAgent/
├── Agents/
│   ├── RefrigeratorAgent.cs          # Base class
│   ├── RoutingAgent.cs               # Intent router
│   ├── RecipeAgent.cs                # Cooking specialist
│   ├── HardwareAgent.cs              # Hardware control
│   └── AgentOrchestrator.cs         # Orchestration logic
├── Services/
│   └── MewAgentService.cs           # Modified for multi-agent
```

## Code Examples

### Agent Creation
```csharp
public class AgentOrchestrator
{
    private readonly Kernel _kernel;
    private readonly ChatCompletionAgent _routingAgent;
    private readonly Dictionary<string, ChatCompletionAgent> _specialists;
    
    public AgentOrchestrator(Kernel kernel, IChatCompletionService chatService)
    {
        _kernel = kernel;
        
        // Create routing agent
        _routingAgent = new ChatCompletionAgent
        {
            Name = "Router",
            Instructions = ROUTING_PROMPT,
            Kernel = kernel,
            Arguments = new KernelArguments { ["service"] = chatService }
        };
        
        // Create specialist agents
        _specialists = new Dictionary<string, ChatCompletionAgent>
        {
            ["recipe"] = new ChatCompletionAgent
            {
                Name = "ChefMew",
                Instructions = RECIPE_PROMPT,
                Kernel = kernel,
                Arguments = new KernelArguments { ["service"] = chatService }
            },
            ["hardware"] = new ChatCompletionAgent
            {
                Name = "TechMew",
                Instructions = HARDWARE_PROMPT,
                Kernel = kernel,
                Arguments = new KernelArguments { ["service"] = chatService }
            }
        };
    }
    
    public async Task<string> ProcessRequestAsync(string userMessage)
    {
        // Route to appropriate specialist
        var intent = await DetermineIntentAsync(userMessage);
        var specialist = _specialists[intent];
        
        // Execute with specialist
        var chat = new AgentGroupChat(_routingAgent, specialist);
        await foreach (var message in chat.InvokeAsync(userMessage))
        {
            // Process response
        }
    }
}
```

### Selection Strategy
```csharp
public class IntentSelectionStrategy : SelectionStrategy
{
    public override async Task<Agent> NextAsync(
        IReadOnlyList<Agent> agents,
        IReadOnlyList<ChatMessageContent> history,
        CancellationToken cancellationToken = default)
    {
        // Analyze last message for intent
        var lastMessage = history.LastOrDefault();
        
        if (lastMessage?.Content.Contains("recipe", StringComparison.OrdinalIgnoreCase) == true)
            return agents.First(a => a.Name == "ChefMew");
            
        if (lastMessage?.Content.Contains("temperature", StringComparison.OrdinalIgnoreCase) == true)
            return agents.First(a => a.Name == "TechMew");
            
        return agents.First(a => a.Name == "Router");
    }
}
```

## Success Metrics

1. **Functional Requirements**
   - ✓ Recipe requests route to RecipeAgent
   - ✓ Hardware control routes to HardwareAgent  
   - ✓ Existing commands continue working
   - ✓ MCP tools accessible to all agents

2. **Non-Functional Requirements**
   - Response time < 3 seconds
   - Clean agent separation
   - Extensible for new agents
   - Maintainable routing logic

## Migration Strategy

1. **Preserve Existing Behavior**
   - Current MewAgentService becomes DefaultAgent
   - Gradual migration of capabilities

2. **Incremental Rollout**
   - Start with recipe routing only
   - Add hardware agent after validation
   - Expand agent types based on usage

3. **Fallback Mechanism**
   - Unrecognized intents → DefaultAgent
   - Error in routing → DefaultAgent
   - Agent failure → Graceful degradation

## Future Enhancements

### Phase 3: Advanced Orchestration
- Concurrent pattern for parallel agent execution
- Group chat for multi-agent collaboration
- Handoff pattern for complex workflows

### Phase 4: Intelligence
- LLM-based intent classification in router
- Agent memory and context persistence
- Inter-agent communication for complex tasks

### Phase 5: Extensibility
- Plugin architecture for new agents
- Dynamic agent registration
- Agent marketplace concept

## Dependencies

### NuGet Packages
```xml
<PackageReference Include="Microsoft.SemanticKernel" Version="1.45.0" />
<PackageReference Include="Microsoft.SemanticKernel.Agents.Core" Version="1.45.0" />
<PackageReference Include="Microsoft.SemanticKernel.Agents.Orchestration" Version="1.45.0-preview" />
```

### Existing Dependencies
- MCP SDK (ModelContextProtocol.Client)
- Timer Service
- Console UI

## Risk Mitigation

1. **Complexity Risk**: Start simple with keyword routing
2. **Performance Risk**: Cache agent instances, reuse kernels
3. **Breaking Changes**: Extensive testing of existing features
4. **Agent Coordination**: Clear boundaries and responsibilities

## Conclusion

This design leverages Semantic Kernel's latest agent framework while maintaining simplicity and pragmatism. The phased approach ensures we deliver value quickly while building toward a robust multi-agent system.