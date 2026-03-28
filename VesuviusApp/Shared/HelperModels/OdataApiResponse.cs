using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VesuviusApp.Shared.HelperModels
{
    //https://www.grapecity.com/blogs/connecting-to-odata-services-with-flexgrid-for-blazor
    //https://github.com/EdCharbeneau/csharp-functional-workshop-instructions/blob/gh-pages/files/06-Functional-refactor/answers/refactored/FiveCardPokerScorer.cs
    // Custom serialization: https://www.youtube.com/watch?v=WbfGqXUc3SY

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
