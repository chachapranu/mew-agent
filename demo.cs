using System;
using System.Threading.Tasks;

namespace MewAgent;

class TestWithoutLLM
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Linus Agent - Demo Mode (No LLM)");
        Console.WriteLine("=================================\n");
        
        var scenarios = new (string, Func<Task>)[]
        {
            ("Check my calendar for today", SimulateCalendarCheck),
            ("What ingredients do I have?", SimulateFridgeCheck),
            ("Plan a recipe for dinner", SimulateRecipePlanning)
        };
        
        foreach (var (scenario, handler) in scenarios)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nUser: {scenario}");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Linus: ");
            Console.ResetColor();
            
            await handler();
            
            await Task.Delay(1000);
        }
        
        Console.WriteLine("\n\nDemo complete. This is what would happen with a working LLM.");
    }
    
    static async Task SimulateCalendarCheck()
    {
        Console.WriteLine("[Calling GetCalendarEvents...]");
        await Task.Delay(500);
        
        Console.WriteLine(@"
Calendar for Dec 29, 2024:
- 10:00 AM: Team standup
- 2:00 PM: Anthony's Birthday 🎂
- 4:00 PM: Code review

I see Anthony has a birthday today at 2 PM. Want me to call him? 
Stop procrastinating and wish him happy birthday already.");
        
        await Task.Delay(1000);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nUser: Yes, call Anthony");
        Console.ResetColor();
        
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Linus: ");
        Console.ResetColor();
        
        Console.WriteLine("[Calling MakePhoneCall('Anthony')...]");
        await Task.Delay(500);
        Console.WriteLine("📞 Dialing Anthony... Connected! [Mock call]");
        Console.WriteLine("Done. Now get back to work.");
    }
    
    static async Task SimulateFridgeCheck()
    {
        Console.WriteLine("[Calling GetFridgeContents...]");
        await Task.Delay(500);
        
        Console.WriteLine(@"
Your fridge has:
- Eggs: 6 units
- Milk: 1 gallon  
- Chicken breast: 2 lbs
- Bell peppers: 3 units
- Onions: 2 units
- Cheese: 8 oz cheddar
- Butter: 1 stick

Basic ingredients. You can make something decent with these.");
    }
    
    static async Task SimulateRecipePlanning()
    {
        Console.WriteLine("[Calling GetRecipeSuggestion with fridge contents...]");
        await Task.Delay(500);
        
        Console.WriteLine(@"
Based on what you have, make a chicken stir-fry:

1. Cut chicken into strips
2. Dice peppers and onions  
3. Heat oil, cook chicken until done
4. Add vegetables, stir-fry 3-4 minutes
5. Season with salt and pepper
6. Optional: Top with cheese

Takes 15 minutes. Stop overthinking dinner and just cook it.");
    }
}