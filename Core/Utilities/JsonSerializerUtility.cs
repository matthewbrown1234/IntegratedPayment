using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace IntegratedPayment.Core.Utilities;

public static class JsonSerializerUtility
{
    public static T? DeserializeEventBody<T>([StringSyntax("Json")] string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
        return JsonSerializer.Deserialize<T>(json, options);
    }
}
