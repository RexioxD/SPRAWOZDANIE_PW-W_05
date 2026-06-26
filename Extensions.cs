using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.Extensions
{
    public static class StringExtensions
    {
        public static bool JestPoprawnymIBAN(this string iban)
        {
            string oczyszczony = iban.Replace(" ", "").ToUpperInvariant();
            if (oczyszczony.Length < 5 || oczyszczony.Length > 34) return false;
            if (!char.IsLetter(oczyszczony[0]) || !char.IsLetter(oczyszczony[1])) return false;
            if (!char.IsDigit(oczyszczony[2]) || !char.IsDigit(oczyszczony[3])) return false;
            return oczyszczony[4..].All(char.IsLetterOrDigit);
        }

        public static string FormatujIBAN(this string iban)
        {
            string oczyszczony = iban.Replace(" ", "").ToUpperInvariant();
            return string.Join(" ", Enumerable.Range(0, (oczyszczony.Length + 3) / 4)
                .Select(i => oczyszczony.Substring(i * 4, Math.Min(4, oczyszczony.Length - i * 4))));
        }

        public static string Zamaskuj(this string tekst, int widoczneNaPoczatku = 4)
        {
            if (tekst.Length <= widoczneNaPoczatku) return tekst;
            return tekst[..widoczneNaPoczatku] + new string('*', tekst.Length - widoczneNaPoczatku);
        }
    }

    public record LogZdarzenia(string Opis, DateTime Data, string Kategoria);

    public static class LogExtensions
    {
        public static IEnumerable<LogZdarzenia> ZOkresu(this IEnumerable<LogZdarzenia> logi, DateTime od, DateTime doDate) 
            => logi.Where(l => l.Data >= od && l.Data <= doDate);

        public static IEnumerable<LogZdarzenia> ZKategorii(this IEnumerable<LogZdarzenia> logi, string kategoria) 
            => logi.Where(l => l.Kategoria == kategoria);

        public static IEnumerable<IReadOnlyList<T>> Porcjuj<T>(this IEnumerable<T> zrodlo, int rozmiar)
        {
            var porcja = new List<T>(rozmiar);
            foreach (var element in zrodlo)
            {
                porcja.Add(element);
                if (porcja.Count == rozmiar)
                {
                    yield return porcja;
                    porcja = new List<T>(rozmiar);
                }
            }
            if (porcja.Count > 0) yield return porcja;
        }

        public static string JakoRaport(this IEnumerable<LogZdarzenia> logi)
        {
            var lista = logi.ToList();
            if (lista.Count == 0) return "Brak zdarzen.";
            return $"Zdarzen: {lista.Count}, od: {lista.Min(l => l.Data):dd.MM HH:mm}, do: {lista.Max(l => l.Data):dd.MM HH:mm}";
        }
    }
}
