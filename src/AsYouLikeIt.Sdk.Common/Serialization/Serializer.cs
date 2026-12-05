
namespace AsYouLikeIt.Sdk.Common.Serialization
{
    using System;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class Serializer
    {
        //private static JsonSerializerOptions _serializerOptions;

        public static bool ErrorOnMissingMember { get; set; } = false;

        public static JsonSerializerOptions GetDefaultSerializerOptions()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new JsonStringEnumConverter() }
            };
            return options;
        }

        public static string SerializeToJson(object obj)
        {
            return SerializeToJson(obj, false);
        }

        public static string SerializeToJson(object obj, bool indented)
        {
            var options = GetDefaultSerializerOptions();
            options.WriteIndented = indented;
            return JsonSerializer.Serialize(obj, options);
        }

        public static string SerializeToJson(object obj, JsonSerializerOptions jsonSerializerOptions)
        {
            return JsonSerializer.Serialize(obj, jsonSerializerOptions);
        }

        public static string SerializeToJson(object obj, bool indented, JsonSerializerOptions jsonSerializerOptions)
        {
            var options = new JsonSerializerOptions(jsonSerializerOptions);
            options.WriteIndented = indented;
            return JsonSerializer.Serialize(obj, options);
        }

        public static object DeserializeFromJson(string jsonText, Type type)
        {
            return JsonSerializer.Deserialize(jsonText, type, GetDefaultSerializerOptions());
        }

        public static object DeserializeFromJson(string jsonText, Type type, JsonSerializerOptions options)
        {
            return JsonSerializer.Deserialize(jsonText, type, options);
        }

        public static T DeserializeFromJson<T>(string jsonText) where T : class
        {
            return JsonSerializer.Deserialize<T>(jsonText, GetDefaultSerializerOptions());
        }

        public static T DeserializeFromJson<T>(string jsonText, JsonSerializerOptions options) where T : class
        {
            return JsonSerializer.Deserialize<T>(jsonText, options);
        }
    }
}
