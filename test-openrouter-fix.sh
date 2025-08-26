#!/bin/bash

echo "🔧 Testing OpenRouter ChatFinishReason Fix"
echo "========================================="
echo

# Start MCP server if not running
if ! curl -s http://localhost:5100/api/mcp/health > /dev/null 2>&1; then
    echo "🚀 Starting MCP Server..."
    cd /home/chachapranu/work/git/mew-agent/McpServerRefrigerator
    dotnet run --urls http://localhost:5100 > /dev/null 2>&1 &
    MCP_PID=$!
    sleep 3
    cd ..
else
    echo "✅ MCP Server already running"
    MCP_PID=""
fi

echo
echo "🧪 Testing the specific query that caused the crash:"
echo "Query: 'what fridge temp?'"
echo

cd /home/chachapranu/work/git/mew-agent/MewAgent

# Test the exact query that failed
timeout 30 bash -c 'echo "what fridge temp?" | dotnet run 2>&1' | grep -E "(DEFAULT-MEW|compatibility|ChatFinishReason|Mew:|Error|Exception)"

echo
echo "🔍 Look for:"
echo "  ✅ 'DEFAULT-MEW: Response generated' = Success"
echo "  ⚠️  'ChatFinishReason compatibility issue' = Fixed with retry"  
echo "  ❌ 'ArgumentOutOfRangeException' = Still broken"

# Cleanup
if [ ! -z "$MCP_PID" ]; then
    kill $MCP_PID 2>/dev/null
fi