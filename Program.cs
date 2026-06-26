using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Lab05.Extensions;
using Lab05.Patterns;
using Lab05.SemanticKernel;
using Lab05.Services;
using Lab05.Challenges;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== TESTY: METODY ROZSZERZEŃ ===");
        string iban = "PL12 3456 7890 1234 5678 9012";
        Console.WriteLine($"IBAN: {iban} -> Poprawny: {iban.JestPoprawnymIBAN()}, Format: {iban.FormatujIBAN()}");
        Console.WriteLine($"Sekret: 123456789 -> Zamaskowany: { "123456789".Zamaskuj() }");

        var logi = new List<LogZdarzenia>
        {
            new("Uruchomiono aplikację", DateTime.Now.AddMinutes(-10), "System"),
            new("Błąd połączenia", DateTime.Now.AddMinutes(-5), "Network"),
            new("Zaktualizowano bazę", DateTime.Now, "Database")
        };
        Console.WriteLine($"Raport: {logi.JakoRaport()}");
        Console.WriteLine();

        Console.WriteLine("=== TESTY: WZORZEC COMMAND (UNDO/REDO) ===");
        var logList = new List<string>();
        var history = new CommandHistory();
        var cmd1 = new LogActionCommand("Logowanie użytkownika", logList);
        var cmd2 = new LogActionCommand("Edycja profilu", logList);
        
        history.ExecuteCommand(cmd1);
        history.ExecuteCommand(cmd2);
        history.Undo();
        history.Redo();
        Console.WriteLine();

        Console.WriteLine("=== TESTY: WZORZEC MEDIATOR & PIPELINE ===");
        var pipelineLog = new List<string>();
        var behavior = new LoggingBehavior<PluginCallRequest, PluginCallResponse>(pipelineLog);
        var handler = new PluginCallHandler();
        var request = new PluginCallRequest("WeatherPlugin", "Pogoda w Bydgoszczy");
        
        var result = await behavior.HandleAsync(request, () => handler.HandleAsync(request));
        Console.WriteLine($"Wynik: {result.Result}");
        Console.WriteLine();

        Console.WriteLine("=== TESTY: SEMANTIC KERNEL & RAG ===");
        var kb = new KnowledgeBase();
        // Tworzenie katalogu wiedzy dla testów
        string kbPath = "Knowledge";
        Directory.CreateDirectory(kbPath);
        File.WriteAllText(Path.Combine(kbPath, "hr.txt"), "Urlopy przysługują pracownikom po 6 miesiącach stażu. Przerwa kawowa trwa 15 minut.");
        File.WriteAllText(Path.Combine(kbPath, "tech.txt"), "Serwery restartowane są w każdą niedzielę o 3:00 rano.");
        
        kb.LoadFromDirectory(kbPath);
        var searchResults = kb.Search("Kiedy są restarty serwerów?");
        foreach(var res in searchResults) Console.WriteLine($"Znaleziono: {res.Content}");
        Console.WriteLine();

        Console.WriteLine("=== TESTY: DI & RESILIENCE ===");
        var services = new ServiceCollection();
        ServiceConfig.Configure(services);
        var provider = services.BuildServiceProvider();
        var orchestrator = provider.GetRequiredService<AgentOrchestrator>();
        orchestrator.ListujWtyczki();
        Console.WriteLine();

        Console.WriteLine("=== WYZWANIE 1: HISTORIA LOGÓW Z UNDO ===");
        var logHistory = new LogCommandHistory();
        logHistory.Log("Start procesu", "Info");
        logHistory.Log("Błąd krytyczny", "Error");
        Console.WriteLine($"Logi: {string.Join(", ", logHistory.GetLog().Select(l => l.Content))}");
        logHistory.Undo();
        Console.WriteLine($"Po Undo: {string.Join(", ", logHistory.GetLog().Select(l => l.Content))}");
        Console.WriteLine();

        Console.WriteLine("=== WYZWANIE 2: ASYSTENT HR Z RAG ===");
        var hrPlugin = new HrAssistantPlugin(kb);
        var hrHandler = new HrQueryHandler(hrPlugin);
        var hrLog = new List<string>();
        var hrBehavior = new QueryLoggingBehavior(hrLog);
        
        var hrQuery = new HrQuery("Ile trwa przerwa kawowa?");
        var hrRes = await hrBehavior.HandleAsync(hrQuery, () => hrHandler.HandleAsync(hrQuery));
        Console.WriteLine($"Odpowiedź HR: {hrRes.Answer}");
        Console.WriteLine($"Logi z zachowania: {string.Join(" | ", hrLog)}");
    }
}
