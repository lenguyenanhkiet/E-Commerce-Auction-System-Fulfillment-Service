using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Messaging
{
    public sealed class CanonicalPayloadHasher : ICanonicalPayloadHasher
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
        {
            WriteIndented = false
        };

        public string Hash<T>(T payload)
        {
            string json = JsonSerializer.Serialize(payload, SerializerOptions);
            return HashJson(json);
        }

        public string HashJson(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = false }))
            {
                WriteCanonical(document.RootElement, writer);
            }

            byte[] hash = SHA256.HashData(stream.ToArray());
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        private static void WriteCanonical(JsonElement element, Utf8JsonWriter writer)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    writer.WriteStartObject();
                    foreach (JsonProperty property in element
                                 .EnumerateObject()
                                 .OrderBy(property => property.Name, StringComparer.Ordinal))
                    {
                        writer.WritePropertyName(property.Name);
                        WriteCanonical(property.Value, writer);
                    }
                    writer.WriteEndObject();
                    break;

                case JsonValueKind.Array:
                    writer.WriteStartArray();
                    foreach (JsonElement item in element.EnumerateArray())
                    {
                        WriteCanonical(item, writer);
                    }
                    writer.WriteEndArray();
                    break;

                case JsonValueKind.String:
                    writer.WriteStringValue(element.GetString());
                    break;

                case JsonValueKind.Number:
                    if (element.TryGetInt64(out long integer))
                        writer.WriteNumberValue(integer);
                    else if (element.TryGetDecimal(out decimal decimalValue))
                        writer.WriteNumberValue(decimalValue);
                    else
                        writer.WriteRawValue(element.GetRawText(), skipInputValidation: true);
                    break;

                case JsonValueKind.True:
                    writer.WriteBooleanValue(true);
                    break;

                case JsonValueKind.False:
                    writer.WriteBooleanValue(false);
                    break;

                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    writer.WriteNullValue();
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported JSON kind: {element.ValueKind}.");
            }
        }
    }

}
