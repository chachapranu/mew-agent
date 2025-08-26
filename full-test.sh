#!/bin/bash

echo "🎯 Full Multi-Agent Test"
echo "======================="

cd /home/chachapranu/work/git/mew-agent/MewAgent

echo 
echo "TEST 1: Temperature Query (Hardware → DefaultAgent)"
echo "------------------------------------------------"
timeout 25 bash -c 'echo "whats the temperature" | dotnet run 2>&1' | grep -A3 -B3 "Mew:"

echo
echo "TEST 2: Recipe Query (Recipe → ChefMew)" 
echo "-------------------------------------"
timeout 25 bash -c 'echo "what can i cook for dinner" | dotnet run 2>&1' | grep -A5 -B3 "Mew:"

echo
echo "TEST 3: Agents List"
echo "---------------"
timeout 15 bash -c 'echo "/agents" | dotnet run 2>&1' | grep -A10 "Specialist Agents"