using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Json
{
    public class BooleanYNConverter: JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                string? value = reader.GetString();
                if (value == null)
                    return false;
                else if (value == "Y")
                    return true;
                else if (value == "N")
                    return false;
            }

            throw new JsonException($"Invalid value for boolean conversion: {reader.GetString()}");
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value ? "Y" : "N");
        }
    }
}
