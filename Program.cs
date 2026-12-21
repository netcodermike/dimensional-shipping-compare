using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    CheckFields(data.RootElement);
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement data)
{
    decimal actual = data.GetProperty("actualKg").GetDecimal();
    decimal divisor = data.GetProperty("volumeDivisor").GetDecimal();
    decimal step = data.GetProperty("stepKg").GetDecimal();
    decimal basePrice = data.GetProperty("basePrice").GetDecimal();
    decimal price = data.GetProperty("pricePerKg").GetDecimal();
    if (actual < 0 || divisor <= 0 || step <= 0 || basePrice < 0 || price < 0)
        throw new ArgumentException("Weight and prices must be nonnegative and steps and divisor positive");
    var estimates = data.GetProperty("boxes").EnumerateArray().Select(box => {
        string? name = box.GetProperty("name").GetString();
        decimal[] sides = box.GetProperty("cm").EnumerateArray().Select(value => value.GetDecimal()).ToArray();
        if (string.IsNullOrWhiteSpace(name) || sides.Length != 3 || sides.Any(value => value <= 0))
            throw new ArgumentException("A box needs a name and three positive sides");
        decimal billableKg = Math.Ceiling(Math.Max(actual, sides[0]*sides[1]*sides[2]/divisor)/step) * step;
        decimal cost = Math.Round(basePrice + billableKg * price, 2, MidpointRounding.AwayFromZero);
        return new {name, billableKg, cost};
    }).ToArray();
    decimal potentialSavings = estimates.Any() ? estimates.Max(e => e.cost) - estimates.Min(e => e.cost) : 0;
    return new { potentialSavings, estimates };
}

static void CheckFields(JsonElement node)
{
    if (node.ValueKind == JsonValueKind.Array)
    {
        foreach (var item in node.EnumerateArray()) CheckFields(item);
    }
    else if (node.ValueKind == JsonValueKind.Object)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in node.EnumerateObject())
        {
            if (!keys.Add(field.Name)) throw new ArgumentException($"Duplicate field: {field.Name}");
            CheckFields(field.Value);
        }
    }
}
