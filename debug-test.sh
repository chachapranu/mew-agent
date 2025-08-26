#!/bin/bash

echo "🔍 Debug Test: Capturing LLM Failure Details"
echo "==========================================="

# Start MCP server if needed
if ! curl -s http://localhost:5100/api/mcp/health > /dev/null 2>&1; then
    echo "🚀 Starting MCP Server..."
    cd /home/chachapranu/work/git/mew-agent/McpServerRefrigerator
    dotnet run --urls http://localhost:5100 > /dev/null 2>&1 &
    MCP_PID=$!
    sleep 3
    cd ..
else
    MCP_PID=""
fi

echo
echo "Testing with detailed error logging:"
echo "-----------------------------------"

cd /home/chachapranu/work/git/mew-agent/MewAgent

# Run with timeout and capture ALL output 
timeout 20 bash -c 'echo "whats the temperature" | dotnet run 2>&1' | grep -E "(DEFAULT-MEW|ERROR|Exception|Failed|Error)"

# Cleanup
if [ ! -z "$MCP_PID" ]; then
    kill $MCP_PID 2>/dev/null
fi