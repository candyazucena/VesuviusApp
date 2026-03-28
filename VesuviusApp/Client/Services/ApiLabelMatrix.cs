using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace VesuviusApp.Client.Services
{
    public class ApiLabelMatrix
    {
        private HttpClient clienteHttp = new HttpClient();
        //private readonly IConfiguration Configuration;

        private string URL_Servicio;
        private string URL_Get;
        private string URL_Get2;

        public ApiLabelMatrix()
        {          
            //var builder = new ConfigurationBuilder()
            //                   .SetBasePath(Directory.GetCurrentDirectory())
            //                   .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            //                   .AddJsonFile("archivodos.json", optional: true, reloadOnChange: true);
            //Configuration = builder.Build();

            //URL_Servicio = Configuration["MySetting_ApiBascula:URL_API"];
            //URL_Get = Configuration["MySetting_ApiBascula:URL_GET_LABELMATRIX"];

            //URL_Servicio = "http://localhost/RestBascula/";
            URL_Servicio = "http://localhost:41486/";
            //URL_Servicio = "http://localhost:82/";

            URL_Get = "api/LabelMatrix?id=";
            URL_Get2 = "api/LabelMatrix";            

            clienteHttp.BaseAddress = new Uri(URL_Servicio);
        }

        public async Task<bool> IniciaLabelMatrix()
        {
            bool nResult = false;
            clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");
            var request = await clienteHttp.GetAsync(URL_Get2);

            if (request.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var resultString = request.Content.ReadAsStringAsync().Result;
                var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
                nResult = objApiRest;
            }

            return nResult;
        }

        public async Task<bool> FinalizaLabelMatrix()
        {
            bool nResult = false;
            var request = await clienteHttp.DeleteAsync(URL_Get2);

            if (request.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var resultString = request.Content.ReadAsStringAsync().Result;
                var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
                nResult = objApiRest;
            }

            return nResult;
        }

        public async Task<bool> CreateLabel_LotDiff()
        {
            bool nResult = false;
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            //clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");
            var request = await clienteHttp.GetAsync(URL_Get + "REP_01");

            if (request.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var resultString = request.Content.ReadAsStringAsync().Result;
                var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
                nResult = objApiRest;
            }

            return nResult;
        }

        public async Task<bool> CreateLabel_ReportDiff()
        {
            bool nResult = false;
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            //clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");
            var request = await clienteHttp.GetAsync(URL_Get + "REP_02");

            if (request.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var resultString = request.Content.ReadAsStringAsync().Result;
                var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
                nResult = objApiRest;
            }

            return nResult;
        }


        public async Task<bool> CreateLabel()
        {
            bool nResult = false;
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            //clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");

            var request = await clienteHttp.GetAsync(URL_Get2 + "Station01");            

            if (request.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var resultString = request.Content.ReadAsStringAsync().Result;
                var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
                nResult = objApiRest;
            }

            return nResult;
        }

        //TODO: Falta llamar a imprimir este tipo de etiqueta en RepackOperation
        public async Task<bool> CreateLabel_Production()
        {
            bool nResult = false;
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            //clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            //clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");
            var request = await clienteHttp.GetAsync(URL_Get + "REP_04");

            if (request.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var resultString = request.Content.ReadAsStringAsync().Result;
                var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
                nResult = objApiRest;
            }

            return nResult;
        }


    }
}
