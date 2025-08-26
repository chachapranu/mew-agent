#!/bin/bash

echo "🧪 Testing Multi-Agent Flow with Detailed Logging"
echo "=================================================="
echo

# Start MCP server in background if not running
if ! curl -s http://localhost:5100/api/mcp/health > /dev/null 2>&1; then
    echo "🚀 Starting MCP Server..."
    cd /home/chachapranu/work/git/mew-agent/McpServerRefrigerator
    dotnet run --urls http://localhost:5100 > /dev/null 2>&1 &
    MCP_PID=$!
    sleep 3
    echo "✅ MCP Server started (PID: $MCP_PID)"
    cd ..
else
    echo "✅ MCP Server already running"
    MCP_PID=""
fi

echo
echo "🔍 Running Multi-Agent Tests with Logging..."
echo "=============================================="

cd /home/chachapranu/work/git/mew-agent/MewAgent

# Test 1: Recipe request (should route to ChefMew)
echo
echo "TEST 1: Recipe Request → ChefMew"
echo "--------------------------------"
echo "Command: echo 'what can i cook for dinner' | dotnet run 2>&1 | grep -E '(🚀|🎯|🔀|👨‍🍳|✅)'"
echo

timeout 15 bash -c 'echo "what can i cook for dinner" | dotnet run 2>&1 | grep -E "(🚀|🎯|🔀|👨‍🍳|✅|ROUTING|ORCHESTRATOR|CHEF-MEW)"' || echo "⏰ Test timed out"

echo
echo "TEST 2: Temperature Request → DefaultAgent"  
echo "-------------------------------------------"
echo "Command: echo 'whats the temperature' | dotnet run 2>&1 | grep -E '(🚀|🎯|🔀|🤖|✅)'"
echo

timeout 15 bash -c 'echo "whats the temperature" | dotnet run 2>&1 | grep -E "(🚀|🎯|🔀|🤖|✅|ROUTING|ORCHESTRATOR|DEFAULT-MEW)"' || echo "⏰ Test timed out"

echo
echo "TEST 3: List Available Agents"
echo "------------------------------"
timeout 10 bash -c 'echo "/agents" | dotnet run 2>&1 | grep -A10 "Specialist Agents"' || echo "⏰ Test timed out"

# Cleanup
if [ ! -z "$MCP_PID" ]; then
    echo
    echo "🧹 Cleaning up MCP Server (PID: $MCP_PID)..."
    kill $MCP_PID 2>/dev/null
fi

echo
echo "🎉 Multi-Agent Flow Test Complete!"
echo "📖 Check docs/MULTI-AGENT-SYSTEM.md for detailed architecture documentation"