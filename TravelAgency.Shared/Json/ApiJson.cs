using System.Text.Json;
using System.Text.Json.Serialization;

namespace TravelAgency.Shared.Json;

/// <summary>
/// The ONE set of JSON options used by the server and by ApiClient, so both sides agree
/// (camelCase names, enums as text such as "Pending").
/// </summary>
public static class ApiJson
{
    public static readonly JsonSerializerOptions Options = Create();

    private static JsonSerializerOptions Create()
    {
        var o = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        o.Converters.Add(new JsonStringEnumConverter());
        return o;
    }
}
