using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lab05.Patterns;
using Lab05.SemanticKernel;

namespace Lab05.Challenges
{
    public record LogEntry(string Content, string Category, DateTime Timestamp);

    public static class LogEntryExtensions
    {
        public static IEnumerable<LogEntry> ZKategorii(this IEnumerable<LogEntry> logi, string kategoria) 
            => logi.Where(l => l.Category == kategoria);

        public static string JakoRaport(this IEnumerable<LogEntry> logi)
        {
            var lista = logi.ToList();
            if (lista.Count == 0) return "Brak wpisow.";
            return $"Liczba wpisów: {lista.Count}, Kategorie: {string.Join(", ", lista.Select(l => l.Category).Distinct())}";
        }
    }

    public class AddLogCommand(string content, string category, List<LogEntry> log) : IAgentCommand
    {
        public string Description => $"Dodaj log: {content}";
        public void Execute() => log.Add(new LogEntry(content, category, DateTime.Now));
        public void Undo() {
            var last = log.LastOrDefault(l => l.Content == content && l.Category == category);
            if (last != null) log.Remove(last);
        }
    }

    public class LogCommandHistory
    {
        private readonly List<LogEntry> _log = [];
        private readonly Stack<IAgentCommand> _history = new();

        public void Log(string content, string category)
        {
            var cmd = new AddLogCommand(content, category, _log);
            cmd.Execute();
            _history.Push(cmd);
        }

        public void Undo() {
            if (_history.Count == 0) return;
            var cmd = _history.Pop();
            cmd.Undo();
        }

        public IEnumerable<LogEntry> GetLog() => _log;
    }

    public record HrQuery(string Question) : IRequest<HrResponse>;
    public record HrResponse(string Answer, bool FoundInKnowledgeBase);

    public class HrAssistantPlugin(KnowledgeBase kb)
    {
        public string AnswerHrQuestion(string question)
        {
            var results = kb.Search(question);
            if (results.Length == 0) return "Przepraszam, nie znalazłem informacji na ten temat w bazie wiedzy HR.";
            return $"Na podstawie bazy wiedzy: {string.Join(" ", results.Select(r => r.Content))}";
        }
    }

    public class HrQueryHandler(HrAssistantPlugin plugin) : IRequestHandler<HrQuery, HrResponse>
    {
        public async Task<HrResponse> HandleAsync(HrQuery request, System.Threading.CancellationToken ct = default)
        {
            var ans = plugin.AnswerHrQuestion(request.Question);
            bool found = !ans.Contains("Przepraszam");
            return await Task.FromResult(new HrResponse(ans, found));
        }
    }

    public class QueryLoggingBehavior(List<string> log) : IPipelineBehavior<HrQuery, HrResponse>
    {
        public async Task<HrResponse> HandleAsync(HrQuery request, Func<Task<HrResponse>> next, System.Threading.CancellationToken ct = default)
        {
            log.Add($"Query: {request.Question}");
            var res = await next();
            log.Add($"Result: {res.Answer} (Found: {res.FoundInKnowledgeBase})");
            return res;
        }
    }
}
