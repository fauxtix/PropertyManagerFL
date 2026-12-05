using System.Globalization;
using PropertyManagerFLApplication.Utilities;

namespace PropertyManagerFL.Application.Formatting;

/// <summary>
/// Converte valores monetários em euros para texto por extenso na língua do
/// documento. O português mantém a rotina histórica
/// (<see cref="Utilitarios.ValorPorExtenso(decimal)"/>); espanhol, francês e
/// inglês usam regras próprias (plurais, apócope espanhola, "de"/"d'" antes de
/// milhões, etc.).
/// </summary>
public static class ValorPorExtenso
{
    private static readonly string[] SpanishUnder30 =
    [
        "cero", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve",
        "diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete",
        "dieciocho", "diecinueve", "veinte", "veintiuno", "veintidós", "veintitrés",
        "veinticuatro", "veinticinco", "veintiséis", "veintisiete", "veintiocho", "veintinueve"
    ];

    private static readonly string[] SpanishTens =
    [
        "", "", "", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"
    ];

    private static readonly string[] SpanishHundredsWords =
    [
        "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos",
        "seiscientos", "setecientos", "ochocientos", "novecientos"
    ];

    private static readonly string[] FrenchUnder20 =
    [
        "zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf",
        "dix", "onze", "douze", "treize", "quatorze", "quinze", "seize",
        "dix-sept", "dix-huit", "dix-neuf"
    ];

    private static readonly string[] FrenchTensWords =
    [
        "", "", "vingt", "trente", "quarante", "cinquante", "soixante"
    ];

    private static readonly string[] EnglishUnder20 =
    [
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
        "seventeen", "eighteen", "nineteen"
    ];

    private static readonly string[] EnglishTensWords =
    [
        "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    ];

    /// <summary>
    /// Devolve o valor em euros por extenso na língua da cultura indicada.
    /// Culturas desconhecidas mantêm o comportamento histórico (português).
    /// </summary>
    public static string ToEuro(decimal valor, CultureInfo? culture)
    {
        var language = GetLanguage(culture);
        if (language == Language.Portuguese)
        {
            // A rotina histórica devolve alguns espaços duplicados ("Dois  Euros");
            // o texto é normalizado para que os quatro idiomas fiquem iguais.
            return NormalizeSpaces(Utilitarios.ValorPorExtenso(valor));
        }

        var rounded = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
        var negative = rounded < 0;
        var absolute = decimal.Abs(rounded);
        var euros = (long)decimal.Truncate(absolute);
        var cents = (int)((absolute - euros) * 100m);
        if (cents >= 100)
        {
            euros++;
            cents -= 100;
        }

        var text = BuildText(euros, cents, language);
        if (!negative)
        {
            return text;
        }

        var prefix = language switch
        {
            Language.Spanish => "Menos ",
            Language.French => "Moins ",
            _ => "Minus "
        };

        return prefix + char.ToLowerInvariant(text[0]) + text[1..];
    }

    /// <summary>
    /// Overload para os pontos onde só existe o nome da cultura
    /// (por exemplo, a pré-visualização de modelos de carta).
    /// </summary>
    public static string ToEuro(decimal valor, string? cultureName)
        => ToEuro(valor, DocumentCulture.GetCultureInfo(cultureName));

    private static string BuildText(long euros, int cents, Language language)
    {
        if (euros == 0 && cents == 0)
        {
            return language switch
            {
                Language.Spanish => "Cero euros",
                Language.French => "Zéro euro",
                _ => "Zero euros"
            };
        }

        if (euros == 0)
        {
            return Capitalize(CentsText(cents, language));
        }

        var eurosText = Capitalize(EurosText(euros, language));
        if (cents == 0)
        {
            return eurosText;
        }

        var connector = language switch
        {
            Language.Spanish => " con ",
            Language.French => " et ",
            _ => " and "
        };

        return eurosText + connector + CentsText(cents, language);
    }

    private static string EurosText(long euros, Language language)
        => language switch
        {
            Language.Spanish => SpanishEuros(euros),
            Language.French => FrenchEuros(euros),
            _ => EnglishEuros(euros)
        };

    private static string SpanishEuros(long euros)
    {
        var words = SpanishApocope(SpanishNumber(euros));
        var requiresDe = euros >= 1_000_000 && euros % 1_000_000 == 0;
        var noun = euros == 1 ? "euro" : "euros";
        return requiresDe ? $"{words} de {noun}" : $"{words} {noun}";
    }

    private static string FrenchEuros(long euros)
    {
        var words = FrenchNumber(euros);
        var requiresDe = euros >= 1_000_000 && euros % 1_000_000 == 0;
        return requiresDe ? $"{words} d'euros" : $"{words} {(euros == 1 ? "euro" : "euros")}";
    }

    private static string EnglishEuros(long euros)
        => $"{EnglishNumber(euros)} {(euros == 1 ? "euro" : "euros")}";

    private static string CentsText(int cents, Language language)
        => language switch
        {
            Language.Spanish => $"{SpanishApocope(SpanishNumber(cents))} {(cents == 1 ? "céntimo" : "céntimos")}",
            Language.French => $"{FrenchNumber(cents)} {(cents == 1 ? "centime" : "centimes")}",
            _ => $"{EnglishNumber(cents)} {(cents == 1 ? "cent" : "cents")}"
        };

    private static string Capitalize(string text)
        => string.IsNullOrEmpty(text)
            ? text
            : char.ToUpper(text[0], CultureInfo.InvariantCulture) + text[1..];

    private static string NormalizeSpaces(string text)
        => string.IsNullOrEmpty(text)
            ? text
            : string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static Language GetLanguage(CultureInfo? culture)
        => culture?.TwoLetterISOLanguageName switch
        {
            "es" => Language.Spanish,
            "fr" => Language.French,
            "en" => Language.English,
            _ => Language.Portuguese
        };

    private static string SpanishNumber(long number)
    {
        if (number == 0)
        {
            return "cero";
        }

        var parts = new List<string>();
        var millions = number / 1_000_000;
        var thousands = (number / 1_000) % 1_000;
        var units = number % 1_000;

        if (millions > 0)
        {
            parts.Add(millions == 1
                ? "un millón"
                : $"{SpanishApocope(SpanishNumber(millions))} millones");
        }

        if (thousands > 0)
        {
            parts.Add(thousands == 1
                ? "mil"
                : $"{SpanishApocope(SpanishNumber(thousands))} mil");
        }

        if (units > 0)
        {
            parts.Add(SpanishGroup((int)units));
        }

        return string.Join(" ", parts);
    }

    private static string SpanishGroup(int number)
        => number < 100 ? SpanishUnder100(number) : SpanishHundreds(number);

    private static string SpanishUnder100(int number)
    {
        if (number < 30)
        {
            return SpanishUnder30[number];
        }

        var tens = SpanishTens[number / 10];
        var units = number % 10;
        return units == 0 ? tens : $"{tens} y {SpanishUnder30[units]}";
    }

    private static string SpanishHundreds(int number)
    {
        if (number == 100)
        {
            return "cien";
        }

        var hundreds = number / 100;
        var rest = number % 100;
        var words = SpanishHundredsWords[hundreds];
        return rest == 0 ? words : $"{words} {SpanishUnder100(rest)}";
    }

    private static string SpanishApocope(string words)
    {
        if (words.EndsWith("veintiuno", StringComparison.Ordinal))
        {
            return words[..^"veintiuno".Length] + "veintiún";
        }

        if (words == "uno")
        {
            return "un";
        }

        if (words.EndsWith(" uno", StringComparison.Ordinal))
        {
            return words[..^4] + " un";
        }

        return words;
    }

    private static string FrenchNumber(long number, bool terminal = true)
    {
        if (number == 0)
        {
            return "zéro";
        }

        var parts = new List<string>();
        var milliards = number / 1_000_000_000;
        var millions = (number / 1_000_000) % 1_000;
        var thousands = (number / 1_000) % 1_000;
        var units = number % 1_000;

        if (milliards > 0)
        {
            parts.Add($"{FrenchNumber(milliards, terminal: true)} {(milliards == 1 ? "milliard" : "milliards")}");
        }

        if (millions > 0)
        {
            parts.Add($"{FrenchNumber(millions, terminal: true)} {(millions == 1 ? "million" : "millions")}");
        }

        if (thousands > 0)
        {
            parts.Add(thousands == 1
                ? "mille"
                : $"{FrenchNumber(thousands, terminal: false)} mille");
        }

        if (units > 0)
        {
            parts.Add(FrenchGroup((int)units, terminal));
        }

        return string.Join(" ", parts);
    }

    private static string FrenchGroup(int number, bool terminal)
    {
        var hundreds = number / 100;
        var rest = number % 100;

        if (hundreds == 0)
        {
            return FrenchUnder100(rest, terminal);
        }

        var words = hundreds == 1 ? "cent" : $"{FrenchUnder20[hundreds]} cent";
        if (rest == 0)
        {
            return hundreds > 1 && terminal ? words + "s" : words;
        }

        return $"{words} {FrenchUnder100(rest, terminal)}";
    }

    private static string FrenchUnder100(int number, bool terminal)
    {
        if (number < 20)
        {
            return FrenchUnder20[number];
        }

        if (number < 70)
        {
            var tens = FrenchTensWords[number / 10];
            var units = number % 10;
            if (units == 0)
            {
                return tens;
            }

            return units == 1 ? $"{tens} et un" : $"{tens}-{FrenchUnder20[units]}";
        }

        if (number < 80)
        {
            return number switch
            {
                70 => "soixante-dix",
                71 => "soixante et onze",
                _ => $"soixante-{FrenchUnder20[number - 60]}"
            };
        }

        if (number == 80)
        {
            return terminal ? "quatre-vingts" : "quatre-vingt";
        }

        return $"quatre-vingt-{FrenchUnder20[number - 80]}";
    }

    private static string EnglishNumber(long number)
    {
        if (number == 0)
        {
            return "zero";
        }

        var parts = new List<string>();
        var billions = number / 1_000_000_000;
        var millions = (number / 1_000_000) % 1_000;
        var thousands = (number / 1_000) % 1_000;
        var units = number % 1_000;

        if (billions > 0)
        {
            parts.Add($"{EnglishNumber(billions)} billion");
        }

        if (millions > 0)
        {
            parts.Add($"{EnglishNumber(millions)} million");
        }

        if (thousands > 0)
        {
            parts.Add($"{EnglishGroup((int)thousands)} thousand");
        }

        if (units > 0)
        {
            var prefix = parts.Count > 0 && units < 100 ? "and " : string.Empty;
            parts.Add(prefix + EnglishGroup((int)units));
        }

        return string.Join(" ", parts);
    }

    private static string EnglishGroup(int number)
    {
        var hundreds = number / 100;
        var rest = number % 100;

        if (hundreds == 0)
        {
            return EnglishUnder100(rest);
        }

        var words = $"{EnglishUnder100(hundreds)} hundred";
        return rest == 0 ? words : $"{words} and {EnglishUnder100(rest)}";
    }

    private static string EnglishUnder100(int number)
    {
        if (number < 20)
        {
            return EnglishUnder20[number];
        }

        var tens = EnglishTensWords[number / 10];
        var units = number % 10;
        return units == 0 ? tens : $"{tens}-{EnglishUnder20[units]}";
    }

    private enum Language
    {
        Portuguese,
        Spanish,
        French,
        English
    }
}
