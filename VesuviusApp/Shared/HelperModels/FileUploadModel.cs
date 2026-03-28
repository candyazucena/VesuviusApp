//using Microsoft.AspNetCore.Http;

namespace VesuviusApp.Shared.HelperModels
{
    public class FileUploadModel
    {
        public string Path { get; set; }
        public string Name { get; set; }
        public byte[] Content { get; set; }
    }

    public class FileUpload
    {
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public string? RelativePath { get; set; }
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        //public IFormFile? FormFile { get; set; }
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public string? ChunkMetadata { get; set; }
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
    }
}
