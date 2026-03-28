using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;

namespace VesuviusApp.Client.Services
{
    public interface IApiClientService
    {
        Task<HashSet<T>> Get<T>();
        Task<U> Query<U>(string query);
        Task<T> GetById<T, Id>(Id id);
        Task<HttpResponseMessage> Post<T>(T value);
        Task<HttpResponseMessage> Put<T, Guid>(T value, Guid id);
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        Task<T> Search<T>(string? actionName, object? parameters);
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        Task<string> UploadImage(MultipartContent content);
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        Task<string> UploadToFolder(MultipartContent content, string? folderName);
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".

        Task<HttpResponseMessage> Inactivate<T, Guid>(T value, Guid id);
    }

    public class ApiClientService : IApiClientService
    {
        private readonly HttpClient _httpClient;
        private static JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = null,
            IgnoreReadOnlyProperties = true,
        };
        public ApiClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<HashSet<T>> Get<T>()
        {
            var response = await _httpClient.GetFromJsonAsync<HashSet<T>>($"api/{typeof(T).Name}");
            return response;
        }

        public async Task<U> Query<U>(string query)
        {
            var response = await _httpClient.GetFromJsonAsync<U>($"odata/{query}");
            return response;
        }

        public async Task<T> GetById<T, Id>(Id id)
        {
            var response = await _httpClient.GetFromJsonAsync<T>($"api/{typeof(T).Name}/{id}");
            return response;
        }

        public async Task<HttpResponseMessage> Post<T>(T value)
        {
            //Bryan 03/03/2021 Inicio - Añadidas opciones para PascalCase en lugar de camelCase
            var jsonSerializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = null
            };
            return await _httpClient.PostAsJsonAsync($"odata/{typeof(T).Name}", value, jsonSerializerOptions);
            //Bryan 03/03/2021 Fin - Añadidas opciones para PascalCase en lugar de camelCase
            //return await _httpClient.PostAsJsonAsync($"odata/{typeof(T).Name}", value);
        }

        public async Task<HttpResponseMessage> Put<T, Guid>(T value, Guid id)
        {
            //Bryan 03/03/2021 Inicio - Añadidas opciones para PascalCase en lugar de camelCase
            var jsonSerializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = null,
                //DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
            };
            var type = typeof(T);
            var name = type.Name;
            return await _httpClient.PutAsJsonAsync($"odata/{name}/{id}", value, jsonSerializerOptions);
            //return await _httpClient.PutAsJsonAsync($"odata/{value.GetType().Name}/{id}", value, jsonSerializerOptions);
            //Bryan 03/03/2021 Fin - Añadidas opciones para PascalCase en lugar de camelCase
            //return await _httpClient.PutAsJsonAsync<T>($"odata/{typeof(T).Name}/{id}", value);
        }

#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public async Task<T> Search<T>(string? actionName, object? parameters)
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        {
            //var product = await _httpClient.GetFromJsonAsync<Part>($"api/part/find?number={action.Number}");
            //var partBoxType = await _httpClient.GetFromJsonAsync<PartBoxType>($"api/partBoxType/find?partId={action.PartId}&boxTypeId={action.BoxTypeId}");
            var obj = ObjToQueryString(parameters);
            return await _httpClient.GetFromJsonAsync<T>($"api/{typeof(T).Name}/{actionName}?{obj}");
        }

        //https://stackoverflow.com/questions/6848296/how-do-i-serialize-an-object-into-query-string-format
        string ObjToQueryString(object obj)
        {
            var jsonString = JsonSerializer.Serialize(obj);
            var map = JsonSerializer.Deserialize<IDictionary<string, string>>(jsonString);
            var step3 = map.Select(x => HttpUtility.UrlEncode(x.Key) + "=" + HttpUtility.UrlEncode(x.Value));
            return string.Join("&", step3);
        }

        //https://code-maze.com/blazor-webassembly-file-upload/#file-upload-blazor
        public async Task<string> UploadImage(MultipartContent content)
        {
            var postResult = await _httpClient.PostAsync($"api/file/upload", content);
            var postContent = await postResult.Content.ReadAsStringAsync();
            if (!postResult.IsSuccessStatusCode)
            {
                //throw new ApplicationException(postContent);
                return "Error";
            }
            else
            {
                var imgUrl = Path.Combine(postContent);
                return imgUrl;
            }
        }

#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public async Task<string> UploadToFolder(MultipartContent content, string? folderName)
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        {
            var postResult = await _httpClient.PostAsync($"api/file/uploadToFolder?folderName={folderName}", content);
            var postContent = await postResult.Content.ReadAsStringAsync();
            if (!postResult.IsSuccessStatusCode)
            {
                //throw new ApplicationException(postContent);
                return "Error";
            }
            else
            {
                var imgUrl = Path.Combine(postContent);
                return imgUrl;
            }
        }

        public async Task<HttpResponseMessage> Inactivate<T, Guid>(T value, Guid id)
        {
            var jsonSerializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = null,
                //IgnoreReadOnlyProperties = true,
                //DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault                
            };
            return await _httpClient.PutAsJsonAsync($"odata/{typeof(T).Name}/{id}", value, jsonSerializerOptions);

        }
    }
}
