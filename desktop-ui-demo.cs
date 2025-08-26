// Desktop UI Threading Demo - Shows how the multi-agent system is now desktop-ready
using MewAgent.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MewAgent.Demo;

public class DesktopUIDemo
{
    private readonly MewAgentService _agentService;
    private CancellationTokenSource? _currentOperation;
    
    public DesktopUIDemo(MewAgentService agentService)
    {
        _agentService = agentService;
    }
    
    // Simulates how a WPF/WinUI app would handle user requests
    public async Task SimulateDesktopUIAsync()
    {
        Console.WriteLine("🖥️  Desktop UI Threading Demo");
        Console.WriteLine("============================");
        Console.WriteLine();
        
        // Simulate user typing "what can i cook?"
        Console.WriteLine("👤 User: what can i cook?");
        Console.WriteLine("📱 UI: Send button clicked (UI thread stays responsive!)");
        Console.WriteLine();
        
        // Progress reporting (would update UI in real app)
        var progress = new Progress<string>(status =>
            Console.WriteLine($"📊 Progress: {status}"));
            
        _currentOperation = new CancellationTokenSource();
        
        try
        {
            // This won't block UI thread!
            var response = await _agentService.ProcessMessageAsync(
                "what can i cook?", 
                progress, 
                _currentOperation.Token);
                
            Console.WriteLine();
            Console.WriteLine($"🤖 Mew: {response}");
            Console.WriteLine();
            Console.WriteLine("✅ UI thread was never blocked during this operation!");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("❌ Operation was cancelled by user");
        }
        finally
        {
            _currentOperation = null;
        }
    }
    
    // Simulates cancelling a long operation
    public void SimulateCancellation()
    {
        if (_currentOperation != null)
        {
            Console.WriteLine("🛑 User clicked Cancel button");
            _currentOperation.Cancel();
        }
    }
}

// Key benefits for desktop UI:
//
// ✅ Non-blocking: Main UI thread stays responsive
// ✅ Progress updates: Real-time status for users  
// ✅ Cancellable: Users can cancel slow operations
// ✅ Exception handling: Graceful error management
// ✅ Background processing: All LLM calls happen off UI thread
//
// Perfect for WPF, WinUI, or any desktop framework!