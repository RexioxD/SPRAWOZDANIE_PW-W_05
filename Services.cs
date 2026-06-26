using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace Lab05.Services
{
    public interface IAgentPlugin
    {
        string Nazwa { get; }
        string OpisFunkcji { get; }
    }

    public class FilePlugin : IAgentPlugin
    {
        public string Nazwa => "FilePlugin";
        public string OpisFunkcji => "Operacje na systemie plikow";
    }

    public class WeatherPlugin : IAgentPlugin
    {
        public string Nazwa => "WeatherPlugin";
        public string OpisFunkcji => "Pobieranie danych pogodowych";
    }

    public class AgentOrchestrator(IEnumerable<IAgentPlugin> plugins)
    {
        public void ListujWtyczki()
        {
            Console.WriteLine("Zarejestrowane wtyczki agenta:");
            foreach (var p in plugins) Console.WriteLine($" [{p.Nazwa}] {p.OpisFunkcji}");
        }
    }

    public record DanePogodowe(string Miasto, double TemperaturaCelsjusz, int WilgotnoscProcent, string Warunki);

    public class KlientPogody(HttpClient http)
    {
        public async Task<DanePogodowe?> PobierzAsync(string miasto)
        {
            var odpowiedz = await http.GetAsync($"/pogoda?miasto={miasto}");
            odpowiedz.EnsureSuccessStatusCode();
            return await odpowiedz.Content.ReadFromJsonAsync<DanePogodowe>();
        }
    }

    public static class ServiceConfig
    {
        public static void Configure(IServiceCollection services)
        {
            services.AddTransient<IAgentPlugin, FilePlugin>();
            services.AddTransient<IAgentPlugin, WeatherPlugin>();
            services.AddSingleton<AgentOrchestrator>();

            services.AddHttpClient<KlientPogody>(http => {
                http.BaseAddress = new Uri("https://api-pogoda.example.com");
            }).AddStandardResilienceHandler();
        }
    }
}
