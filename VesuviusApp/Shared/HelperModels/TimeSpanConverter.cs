using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VesuviusApp.Shared.HelperModels
{
    public class TimeSpanConverter : JsonConverter<TimeSpan?>
    {
        public override TimeSpan? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options) =>
                TimeSpan.ParseExact(reader.GetString(),
                    "{0:c}", CultureInfo.InvariantCulture);

        public override void Write(
            Utf8JsonWriter writer,
            TimeSpan? timeSpanValue,
            JsonSerializerOptions options) =>
                writer.WriteStringValue(timeSpanValue?
                    .ToString()
                    //"{0:c}", CultureInfo.InvariantCulture)
                    );
    }
}
