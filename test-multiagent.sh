#!/bin/bash

echo "Testing Multi-Agent System"
echo "=========================="
echo

cd /home/chachapranu/work/git/mew-agent/MewAgent

# Test recipe routing
echo "Test 1: Recipe request (should route to ChefMew)"
echo "What can I cook for dinner?" | timeout 10 dotnet run 2>/dev/null | grep -A5 "ChefMew"
echo

# Test hardware routing  
echo "Test 2: Temperature request (should route to default)"
echo "What's the current temperature?" | timeout 10 dotnet run 2>/dev/null | grep -A3 "temperature"
echo

# Test agents command
echo "Test 3: List available agents"
echo "/agents" | timeout 10 dotnet run 2>/dev/null | grep -A10 "Specialist Agents"
echo

echo "All tests complete"