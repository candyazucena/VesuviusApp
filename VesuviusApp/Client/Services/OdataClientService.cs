using Simple.OData.Client;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using VesuviusApp.Shared.Helpers;

namespace VesuviusApp.Client.Services
{
    public partial class SimpleODataServiceContext
    {
        private readonly IODataClient _simpleODataClient;
        public SimpleODataServiceContext(Uri serviceRoot, HttpClient httpClient)
        {
            var settings = new ODataClientSettings(httpClient, serviceRoot)
            {
                IncludeAnnotationsInResults = true
            };
            _simpleODataClient = new ODataClient(settings);
        }

        public IBoundClient<T> Builder<T>() where T : class
        {
            return _simpleODataClient.For<T>();
        }
    }
    public class ODataClientService
    {
        private readonly IODataClient _oDataClient;
        private readonly Uri relativeUri = new("/odata", UriKind.Relative);
        public ODataClientService(HttpClient httpClient)
        {
            var settings = new ODataClientSettings(httpClient, relativeUri)
            {
                IncludeAnnotationsInResults = true
            };
            _oDataClient = new ODataClient(settings);
        }

        public IBoundClient<T> Builder<T>() where T : class
        {
            return _oDataClient.For<T>();
        }

        public async Task<ODataApiResponse<T>> Get<T>(IBoundClient<T> builder) where T : class
        {
            try
            {
                var annotations = new ODataFeedAnnotations();
                var request = await builder.BuildRequestFor().FindEntriesAsync(annotations);
                var response = await request.RunAsync();
                HttpResponseMessage responseMessage = response.ResponseMessage;
                string json = await responseMessage.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ODataApiResponse<T>>(json);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }

        public async Task<ODataApiResponse<T>> Post<T>(IBoundClient<T> builder) where T : class
        {
            try
            {
                var annotations = new ODataFeedAnnotations();
                var request = await builder.BuildRequestFor().InsertEntryAsync();
                var response = await request.RunAsync();
                HttpResponseMessage responseMessage = response.ResponseMessage;
                string json = await responseMessage.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ODataApiResponse<T>>(json);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }
    }
}
