# Mew Agent - Console AI Assistant for Ubuntu

A **multi-agent** console application built with Microsoft Semantic Kernel and Model Context Protocol (MCP). Features intelligent agent orchestration with specialized domains: cooking (ChefMew) and general control (Mew). Designed for desktop/terminal use on Ubuntu and other Linux systems. No web hosting or browser required.

## Quick Start (Ubuntu/Linux)

### Prerequisites
- .NET 8 SDK
- OpenAI-compatible API key (OpenAI, OpenRouter, LocalAI, etc.)

### Setup
1. Clone and navigate to the project
2. Add your API configuration to `MewAgent/appsettings.json`:
```json
{
  "OpenAI": {
    "ApiKey": "your-api-key-here",
    "ModelId": "gpt-4",
    "Endpoint": "https://api.openai.com/v1"
  }
}
```

### Run
```bash
# Terminal 1: Start MCP Server
cd McpServerRefrigerator
dotnet run --urls http://localhost:5100

# Terminal 2: Start Multi-Agent System  
cd MewAgent
dotnet run
```

The multi-agent system uses the official MCP C# SDK with HTTP transport to connect to your MCP server at `http://localhost:5100`.

### ✅ System Status: OPERATIONAL
- 🚀 Multi-agent orchestration: **Working**
- 🔀 Intelligent routing: **Working** 
- 👨‍🍳 ChefMew (Recipe Agent): **Working**
- 🤖 Mew (Default Agent): **Working**
- 🔧 MCP tool integration: **Working**
- 📊 Rich logging: **Active**

## Architecture Overview

### Multi-Agent System Architecture
```
┌─────────────────┐    ┌────────────────┐    ┌──────────────────┐
│   Console UI    │───▶│ MewAgentService│───▶│ AgentOrchestrator│
└─────────────────┘    └────────────────┘    └──────────────────┘
                                                      │
                       ┌──────────────────────────────┼──────────────────────────────┐
                       │                              ▼                              │
                ┌──────────────┐           ┌─────────────────┐            ┌──────────────┐
                │ RoutingAgent │───────────│      Kernel     │────────────│ DefaultAgent │
                │   (Router)   │           │ (Shared Tools)  │            │    (Mew)     │
                └──────────────┘           └─────────────────┘            └──────────────┘
                       │                           │                              │
                       ▼                           ▼                              ▼
                ┌──────────────┐           ┌─────────────────┐            ┌──────────────┐
                │ RecipeAgent  │           │ McpClientService│            │ TimerService │
                │  (ChefMew)   │           │ (MCP Tools)     │            │   (Timers)   │
                └──────────────┘           └─────────────────┘            └──────────────┘
                                                   │
                                                   ▼
                                           ┌─────────────────┐
                                           │   MCP Server    │
                                           │  (Port 5100)    │
                                           └─────────────────┘
```

### Key Files
| File | Purpose |
|------|---------|
| `Program.cs` | Entry point, dependency injection setup |
| `Services/MewAgentService.cs` | Main orchestration, multi-agent coordination |
| `Services/McpClientService.cs` | MCP client that calls real MCP server tools |
| `Services/TimerService.cs` | Internal timer system for proactive behavior |
| `Agents/AgentOrchestrator.cs` | **Multi-agent coordinator and router** |
| `Agents/RoutingAgent.cs` | **Intent detection and agent selection** |
| `Agents/RecipeAgent.cs` | **Specialized cooking and recipe agent** |
| `Agents/DefaultAgent.cs` | **General purpose agent (legacy wrapper)** |
| `Plugins/TimerPlugin.cs` | Semantic Kernel plugin for timer functionality |
| `Models/TimerModels.cs` | Timer data models and action types |
| `appsettings.json` | Configuration for LLM and agent behavior |

## Multi-Agent System

### Agent Types

#### 🔀 RoutingAgent (Keyword-based Intent Detection)
- Analyzes user requests using keyword matching
- Routes to appropriate specialist agents
- Keywords: `recipe, cook, meal` → RecipeAgent
- Keywords: `temperature, diagnostic, maintenance` → DefaultAgent
- Fallback: Everything else → DefaultAgent

#### 👨‍🍳 RecipeAgent (ChefMew)
- **Specialization**: Cooking, recipes, meal planning
- **Context**: Culinary expert with refrigerator inventory access
- **Tools**: Prioritizes `GetInventory` and `GetRecipeSuggestions`
- **Behavior**: Creative recipe suggestions based on available ingredients

#### 🤖 DefaultAgent (Mew)
- **Specialization**: General queries, hardware control, timers
- **Context**: Original Mew personality and system prompts
- **Tools**: All MCP tools and timer functions
- **Behavior**: Maintains backward compatibility with existing functionality

### Request Flow

```
User Input: "What can I cook for dinner?"
    │
    ▼
🚀 MewAgentService (Multi-Agent Mode)
    │
    ▼  
🎯 AgentOrchestrator
    │
    ▼
🔀 RoutingAgent.DetectIntent()
    │ (matches: "cook")
    ▼
🔀 ROUTING: 'What can I cook for dinner?' → recipe (matched: cook)
    │
    ▼
🤖 ORCHESTRATOR: Delegating to agent: ChefMew (recipe)
    │
    ▼
👨‍🍳 CHEF-MEW: Starting recipe generation
    │
    ▼
👨‍🍳 CHEF-MEW: Calling LLM with recipe context and MCP tools
    │ (Auto-invokes GetInventory tool)
    ▼
✅ ORCHESTRATOR: Response generated by ChefMew
```

### Configuration

Multi-agent mode can be controlled via `appsettings.json`:
```json
{
  "Agent": {
    "UseMultiAgent": true,    // Enable/disable multi-agent system
    "Temperature": 0.7,
    "MaxTokens": 4000
  }
}
```

## Design Principles

### 1. **Proper MCP Integration**
- Real MCP client that discovers tools from MCP server
- HTTP transport communication with MCP server
- Dynamic tool registration via `KernelFunctionFactory`
- Semantic Kernel integration with `ToolCallBehavior.AutoInvokeKernelFunctions`

### 2. **Custom LLM Support**
- Works with any OpenAI-compatible API
- Configurable endpoints for local/cloud LLMs
- Easy switching between models

### 3. **Clean Architecture**
- Dependency injection throughout
- Separation of concerns (UI, orchestration, tools)
- Minimal, focused services

### 4. **MCP Tool System**
The agent discovers and calls these refrigerator tools from MCP server:
- **GetTemperature** - Check current fridge/freezer temps
- **SetTemperature** - Adjust temperature settings  
- **GetDiagnostics** - System health and maintenance info
- **GetInventory** - Food inventory tracking
- **GetRecipeSuggestions** - AI-powered recipe ideas

All tools are provided by the MCP server running on port 5100.

### 5. **Proactive Timer System**
The agent includes an intelligent timer system for proactive behavior:
- **Smart Task Execution** - Stores original user requests and replays them to LLM when timers expire for natural language responses
- **Tool Call Integration** - Timer actions automatically trigger MCP tool calls through the LLM for properly formatted results
- **Delayed Responses** - "Give me a recipe in 2 minutes" automatically provides recipes later
- **Entertainment Mode** - "Entertain me for 2 hours" provides periodic jokes, facts, and games
- **Cooking Guidance** - Step-by-step cooking timers with automatic prompts
- **Flexible Reminders** - Any task can be scheduled with intelligent LLM execution
- **Response Filtering** - Automatically cleans reasoning tokens from LLM responses for clean output

## Usage Examples

### Multi-Agent Interactions

#### Recipe Requests (→ ChefMew)
```
You: What can I cook for dinner?
🔀 ROUTING: 'What can I cook for dinner?' → recipe (matched: cook)
👨‍🍳 CHEF-MEW: Starting recipe generation...
Mew: Based on your available ingredients (Milk, Eggs, Cheese, Lettuce, Chicken), 
     here are some personalized recipes:
     
     🍳 Chicken Caesar Salad - Uses your lettuce, chicken, and cheese...
     🥚 Cheese Omelette - Perfect for your eggs and cheese...
```

#### Hardware Control (→ DefaultAgent) 
```
You: What's the current temperature?
🔀 ROUTING: 'What's the current temperature?' → hardware (matched: temperature)
🤖 DEFAULT-MEW: Processing general request...
Mew: The refrigerator is set to 37°F (freezer at 0°F, Normal mode)

You: What food do I have?
🔀 ROUTING: 'What food do I have?' → inventory (matched: have)  
🤖 DEFAULT-MEW: Processing general request...
Mew: You have 1 gallon of milk, 12 eggs, 2 pounds of cheese, 1 head of lettuce, and 3 pounds of chicken.
```

### Timer & Proactive Features
```
You: Give me a coffee recipe in 5 minutes
Mew: I'll provide a coffee recipe in 5 minutes at 14:25:30. Timer ID: a1b2c3d4

[5 minutes later]
Timer Alert: Here's a delicious coffee recipe for you: French Press Coffee...

You: Check refrigerator temp in 1 min
Mew: Got it! I'll check the fridge temperature for you in exactly one minute.

[1 minute later]  
Timer Alert: Your fridge is set to 37°F (the freezer is at 0°F) and it's in Normal mode.

You: Remind me to check the oven in 10 minutes
Mew: Reminder set for 10 minutes: 'check the oven' at 14:30:15. ID: e5f6g7h8

You: Entertain me for the next hour  
Mew: Entertainment mode activated for 1 hour! I've set 4 proactive interactions...
```

### Debug Commands
- `/help` - Show available commands
- `/agents` - **List available specialist agents and their capabilities**
- `/tools` - List all available tools  
- `/timers` - List active timers with details
- `/memory` - Show conversation history count
- `/clear` - Reset conversation context
- `/quit` - Exit the application

Example `/agents` output:
```
Available Specialist Agents:
  • ChefMew - recipes, cooking, meal-planning, ingredient-matching
  • Mew - general, temperature, diagnostics, timers
```

## Configuration

### LLM Settings
```json
{
  "OpenAI": {
    "ApiKey": "your-key",           // Required
    "ModelId": "gpt-4",             // Model to use
    "Endpoint": "https://..."       // Optional: custom endpoint
  },
  "Agent": {
    "MaxTokens": 4000,              // Response length limit
    "Temperature": 0.7,             // Creativity (0-1)
    "SessionTimeoutMinutes": 120    // Unused currently
  }
}
```

### Supported LLM Providers
- **OpenAI**: GPT-3.5, GPT-4, GPT-4 Turbo
- **OpenRouter**: Any model on their platform
- **LocalAI**: Self-hosted OpenAI-compatible server
- **Ollama**: Local LLM server
- **Any**: OpenAI-compatible API endpoint

## Extending the Agent

### Adding New Tools
1. Add tool definition to `McpServerRefrigerator/Services/ToolExecutionService.cs`
2. Implement tool logic in `RefrigeratorService.cs`
3. Tools are automatically discovered by MCP client on startup

```csharp
// In ToolExecutionService.GetAvailableTools()
new ToolDefinition {
    Name = "NewTool",
    Description = "Description of what this tool does",
    Category = "Tool Category"
}

// In ToolExecutionService.ExecuteToolAsync()
"NewTool" => await _refrigeratorService.NewToolAsync()
```

### Changing LLM Provider
Just update `appsettings.json`:
```json
{
  "OpenAI": {
    "ApiKey": "local-key-or-none",
    "ModelId": "llama-3.1-8b",
    "Endpoint": "http://localhost:11434/v1"  // Ollama
  }
}
```

## Performance & Memory

- **Conversation History**: Each agent maintains separate context
- **Token Management**: Configurable max tokens per response
- **HTTP Client**: Reused via dependency injection
- **Tool Execution**: Mock delays for realistic simulation
- **Agent Orchestration**: Minimal overhead, efficient routing

## Troubleshooting

### Common Issues

#### "Request processing failed"
- **Cause**: Usually LLM API timeout or network issues
- **Solution**: Check your API key and network connection
- **Logs**: Look for detailed error messages with stack traces

#### "ArgumentOutOfRangeException: Unknown ChatFinishReason"
- **Cause**: OpenRouter API returns finish reasons not recognized by Semantic Kernel
- **Solution**: System automatically retries with compatibility mode
- **Fix**: Updated agents include OpenRouter-specific error handling
- **Logs**: Look for "ChatFinishReason compatibility issue, retrying"

#### "Multi-agent orchestrator initialization failed"
- **Cause**: Service provider injection issues
- **Solution**: System automatically falls back to single-agent mode
- **Check**: Verify all dependencies are registered in Program.cs

#### MCP Server Connection Issues
- **Cause**: MCP server not running on localhost:5100
- **Solution**: Start MCP server first: `cd McpServerRefrigerator && dotnet run`
- **Check**: Test health endpoint: `curl http://localhost:5100/api/mcp/health`

#### Agent Not Routing Correctly
- **Cause**: Keywords not matching expected patterns
- **Solution**: Check routing logs for `🔀 ROUTING` messages
- **Debug**: Use specific keywords like "cook", "recipe", "temperature"

### Logging Levels
Set in `appsettings.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "MewAgent.Agents": "Debug"  // For detailed agent flow
    }
  }
}
```

### Multi-Agent Disable
To revert to single-agent mode:
```json
{
  "Agent": {
    "UseMultiAgent": false
  }
}
```

## Security Notes

- Store API keys in environment variables, not source code
- Semantic Kernel provides built-in prompt injection protection
- Use HTTPS endpoints for production deployments
- Each agent has isolated context - no cross-agent data leakage

## Learning Resources

- [Semantic Kernel Documentation](https://learn.microsoft.com/semantic-kernel/)
- [OpenAI API Reference](https://platform.openai.com/docs/)
- [Dependency Injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

## What This Demonstrates

This project showcases:
- **Modern AI Orchestration** with Semantic Kernel
- **Custom LLM Integration** beyond just OpenAI
- **Plugin Architecture** for extensible tool systems
- **Proactive AI Behavior** with intelligent timer system
- **Model Context Protocol** for dynamic tool discovery
- **Clean Code Practices** with minimal, focused classes
- **Async/Await Patterns** throughout the application
- **Dependency Injection** for testable, modular design

Perfect for learning AI agent development with .NET on Linux desktop environments!