using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VesuviusApp.Shared.Helpers
{
    public class ODataApiResponse<T>
    {
        [JsonPropertyName("@odata.metadata")]
        public string Metadata { get; set; }

        [JsonPropertyName("@odata.count")]
        public int Count { get; set; }

        [JsonPropertyName("value")]
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public IEnumerable<T>? Value { get; set; }
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
    }
}
