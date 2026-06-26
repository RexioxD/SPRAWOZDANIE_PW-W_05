using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel;
using System.IO;

namespace Lab05.SemanticKernel
{
    // Simulation of Semantic Kernel Attributes
    [AttributeUsage(AttributeTargets.Method)]
    public class KernelFunctionAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
    public class DescriptionAttribute : Attribute {
        public string Text { get; }
        public DescriptionAttribute(string text) => Text = text;
    }

    public class FilePlugin
    {
        [KernelFunction, Description("Listuje pliki w podanym katalogu")]
        public string[] ListFiles(string path, string filter = "*.*")
        {
            if (!Directory.Exists(path)) return new[] { $"Błąd: Katalog {path} nie istnieje" };
            return Directory.GetFiles(path, filter).Select(Path.GetFileName).ToArray();
        }

        [KernelFunction, Description("Czyta zawartosc pliku tekstowego")]
        public async Task<string> ReadFile(string filePath)
        {
            if (!File.Exists(filePath)) return $"Błąd: Plik {filePath} nie istnieje";
            return await File.ReadAllTextAsync(filePath);
        }
    }

    public class WeatherPlugin
    {
        [KernelFunction, Description("Pobiera aktualna pogode dla miasta")]
        public string GetWeather(string city) => $"Pogoda w {city}: 22C, Słonecznie";
    }

    public record DocumentChunk(string Id, string Content, string Source);

    public class KnowledgeBase
    {
        private readonly List<DocumentChunk> _chunks = new();

        public void LoadFromDirectory(string path)
        {
            if (!Directory.Exists(path)) return;
            foreach (var file in Directory.GetFiles(path, "*.txt"))
            {
                var content = File.ReadAllText(file);
                var chunks = content.Split('.', StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < chunks.Length; i++)
                    _chunks.Add(new DocumentChunk($"{Path.GetFileName(file)}_{i}", chunks[i].Trim(), Path.GetFileName(file)));
            }
        }

        public DocumentChunk[] Search(string query, int topK = 3)
        {
            var terms = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return _chunks
                .Select(c => (Chunk: c, Score: terms.Count(t => c.Content.Contains(t, StringComparison.OrdinalIgnoreCase))))
                .Where(x => x.Score > 0)
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Chunk)
                .ToArray();
        }
    }

    public class RagPlugin(KnowledgeBase kb)
    {
        [KernelFunction, Description("Wyszukuje informacje w bazie wiedzy firmy")]
        public string SearchKnowledge(string query)
        {
            var results = kb.Search(query);
            if (results.Length == 0) return "Nie znaleziono informacji.";
            return string.Join("\n", results.Select(r => $"[{r.Source}] {r.Content}"));
        }
    }

    // Simulation of Multi-Agent Pipeline
    public record ChatMessage(string Author, string Content);
    public class AgentGroupChat
    {
        public async Task RunPipeline(string topic)
        {
            Console.WriteLine($"Topic: {topic}");
            Console.WriteLine($"--- [Researcher] --- \nZbieram fakty o {topic}...");
            await Task.Delay(100);
            Console.WriteLine($"--- [Writer] --- \nTworzę raport na podstawie faktów...");
            await Task.Delay(100);
            Console.WriteLine($"--- [Reviewer] --- \nRaport jest poprawny. ZATWIERDZAM");
        }
    }
}
