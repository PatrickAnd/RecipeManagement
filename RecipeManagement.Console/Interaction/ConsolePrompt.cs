using System.Globalization;
using System.Text;

namespace RecipeManagement.Console.Interaction;

/// <summary>Liest Eingaben und schreibt Ausgaben. Nur diese Klasse greift direkt auf die Konsole zu.</summary>
internal sealed class ConsolePrompt
{
    public void WriteLine(string text = "") => System.Console.WriteLine(text);

    public string? ReadLine(string label)
    {
        System.Console.Write(label);
        return System.Console.ReadLine();
    }

    public string ReadText(string label) => ReadLine(label) ?? string.Empty;

    /// <summary>
    /// Liest ein Passwort, ohne es anzuzeigen; jedes Zeichen erscheint als <c>*</c>. Bei umgeleiteter Eingabe wird die
    /// Zeile unverändert gelesen, weil dann keine einzelnen Tasten verfügbar sind.
    /// </summary>
    public string ReadPassword(string label)
    {
        System.Console.Write(label);
        if (System.Console.IsInputRedirected)
            return System.Console.ReadLine() ?? string.Empty;

        var password = new StringBuilder();
        while (true)
        {
            var key = System.Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                System.Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    System.Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                System.Console.Write('*');
            }
        }
    }

    /// <summary>Liest eine Zahl im Format der aktuellen Kultur, auf deutschen Systemen also <c>2,5</c>.</summary>
    public decimal? ReadDecimal(string label) =>
        decimal.TryParse(ReadLine(label), NumberStyles.Number, CultureInfo.CurrentCulture, out var value) ? value : null;

    public List<string> ReadLines(string label)
    {
        var lines = new List<string>();
        while (true)
        {
            var line = ReadLine($"{label} {lines.Count + 1} (leer lassen, um abzuschließen): ");
            if (string.IsNullOrWhiteSpace(line))
                return lines;

            lines.Add(line);
        }
    }

    public T? Choose<T>(IReadOnlyList<T> items, string label, Func<T, string> describe) where T : class =>
        ChooseIndex(items, label, describe) is { } index ? items[index] : null;

    public int? ChooseIndex<T>(IReadOnlyList<T> items, string label, Func<T, string> describe)
    {
        if (items.Count == 0)
        {
            WriteLine($"Keine Auswahl möglich: Es ist kein Eintrag für '{label}' vorhanden.");
            return null;
        }

        WriteNumbered(items, describe);
        if (TryParseIndex(ReadLine($"{label} auswählen (Nummer): "), items.Count, out var index))
            return index;

        WriteLine("Bitte eine angezeigte Nummer eingeben.");
        return null;
    }

    /// <summary>
    /// Liest mehrere Nummern. Eine leere Eingabe ergibt eine leere Liste, eine ungültige Nummer <see langword="null"/>.
    /// Ob genug ausgewählt wurde, prüft die Bibliothek.
    /// </summary>
    public List<T>? ChooseMany<T>(IReadOnlyList<T> items, string label, Func<T, string> describe)
    {
        WriteLine($"{label}:");
        WriteNumbered(items, describe);
        var parts = ReadText($"{label} auswählen (Nummern durch Komma getrennt): ")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var chosen = new List<T>();
        foreach (var part in parts)
        {
            if (!TryParseIndex(part, items.Count, out var index))
            {
                WriteLine($"'{part}' ist keine angezeigte Nummer.");
                return null;
            }

            chosen.Add(items[index]);
        }

        return chosen;
    }

    public void WriteNumbered<T>(IReadOnlyList<T> items, Func<T, string> describe)
    {
        for (var index = 0; index < items.Count; index++)
            WriteLine($"  {index + 1}) {describe(items[index])}");
    }

    public void WriteList<T>(IReadOnlyList<T> items, string emptyMessage, Func<T, string> describe)
    {
        if (items.Count == 0)
            WriteLine(emptyMessage);

        foreach (var item in items)
            WriteLine($"- {describe(item)}");
    }

    public bool TryParseIndex(string? input, int count, out int index)
    {
        index = -1;
        if (!int.TryParse(input, out var number) || number < 1 || number > count)
            return false;

        index = number - 1;
        return true;
    }
}
