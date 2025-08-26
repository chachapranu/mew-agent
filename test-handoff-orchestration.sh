#!/bin/bash
# Comprehensive HandoffOrchestration Test Script for Qwen3

echo "🔄 HANDOFF ORCHESTRATION TESTING WITH QWEN3"
echo "============================================="

# Start MCP server if not running
echo "🔌 Starting MCP Server..."
dotnet run --project McpServerRefrigerator --urls="http://localhost:5101" &
SERVER_PID=$!
sleep 5

echo "🧪 TESTING HANDOFF ORCHESTRATION SCENARIOS"
echo ""

echo "📋 TEST 1: Recipe Request (GeneralMew → ChefMew handoff expected)"
echo "================================================================"
echo "Question: What recipes can I make with chicken and rice?"
echo ""

echo "what recipes can I make with chicken and rice?" | timeout 60 dotnet run --project MewAgent | head -50

echo ""
echo "📋 TEST 1 COMPLETED"
echo ""

sleep 3

echo "📋 TEST 2: Hardware Issue (GeneralMew → MaintenanceMew handoff expected)"  
echo "========================================================================"
echo "Question: My refrigerator is making strange noises"
echo ""

echo "my refrigerator is making strange noises" | timeout 60 dotnet run --project MewAgent | head -50

echo ""
echo "📋 TEST 2 COMPLETED"
echo ""

sleep 3

echo "📋 TEST 3: Basic Query (GeneralMew handles directly - no handoff)"
echo "================================================================="
echo "Question: What's the current temperature?"
echo ""

echo "what's the current temperature?" | timeout 60 dotnet run --project MewAgent | head -50

echo ""
echo "📋 TEST 3 COMPLETED"
echo ""

sleep 3

echo "📋 TEST 4: Check Available Agents"
echo "================================="
echo "Command: /agents"
echo ""

echo "/agents" | timeout 30 dotnet run --project MewAgent | head -20

echo ""
echo "📋 TEST 4 COMPLETED"

# Clean up
echo ""
echo "🧹 Cleaning up..."
kill $SERVER_PID 2>/dev/null

echo ""
echo "✅ ALL HANDOFF ORCHESTRATION TESTS COMPLETED!"
echo "Check the output above to see agent handoff decisions."