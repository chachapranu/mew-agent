#!/bin/bash
# Simple test script for the agent system

echo "Starting Agent Group Chat Test..."

# Test 1: Recipe question (should route to ChefMew)
echo ""
echo "TEST 1: Recipe Question"
echo "======================="
echo "Question: What recipes can I make with chicken and rice?"

echo "what recipes can I make with chicken and rice?" | timeout 45 dotnet run --project MewAgent | head -20

echo ""
echo "TEST 1 COMPLETED"

# Test 2: Temperature question (should route to GeneralMew)
echo ""
echo "TEST 2: Temperature Question"
echo "==========================="
echo "Question: What's the current refrigerator temperature?"

echo "what's the current refrigerator temperature?" | timeout 45 dotnet run --project MewAgent | head -20

echo ""
echo "TEST 2 COMPLETED"

echo ""
echo "All tests completed!"