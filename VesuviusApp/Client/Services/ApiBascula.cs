using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace VesuviusApp.Client.Services
{
    //JEFH281182
    public class ApiBascula
    {
        private HttpClient clienteHttp = new HttpClient();
        //private readonly IConfiguration Configuration;

        private string URL_Servicio;
#pragma warning disable CS0414 // El campo 'ApiBascula.URL_Get' está asignado pero su valor nunca se usa
        private string URL_Get;
#pragma warning restore CS0414 // El campo 'ApiBascula.URL_Get' está asignado pero su valor nunca se usa
#pragma warning disable CS0414 // El campo 'ApiBascula.URL_Get2' está asignado pero su valor nunca se usa
        private string URL_Get2;
#pragma warning restore CS0414 // El campo 'ApiBascula.URL_Get2' está asignado pero su valor nunca se usa
#pragma warning disable CS0414 // El campo 'ApiBascula.URL_Delete' está asignado pero su valor nunca se usa
        private string URL_Delete;
#pragma warning restore CS0414 // El campo 'ApiBascula.URL_Delete' está asignado pero su valor nunca se usa

        public ApiBascula(string url)
        {

            //var builder = new ConfigurationBuilder()
            //                   .SetBasePath(Directory.GetCurrentDirectory())
            //                   .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            //                   .AddJsonFile("archivodos.json", optional: true, reloadOnChange: true);
            //Configuration = builder.Build();

            //URL_Servicio = Configuration["MySetting_ApiBascula:URL_API"];
            //URL_Get = Configuration["MySetting_ApiBascula:URL_GET"];
            //URL_Get2 = Configuration["MySetting_ApiBascula:URL_POST"];
            //URL_Delete = Configuration["MySetting_ApiBascula:URL_DELETE"];

            //URL_Servicio = "http://localhost:82/";
            URL_Servicio = url;
            URL_Get = "api/Bascula";
            URL_Get2 = "api/Bascula?id=";
            URL_Delete = "api/Bascula?id=";

            clienteHttp.BaseAddress = new Uri(URL_Servicio);
        }

#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        public async Task<bool> IniciaBascula()
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        {
            bool nResult = false;
            //String Bascula = "Test";
            ////clienteHttp.DefaultRequestHeaders.Add("access-control-Allow-Origin", URL_Servicio);
            ////clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            ////clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");
            //var request = await clienteHttp.GetAsync(URL_Get2 + Bascula.Trim());



            //if (request.StatusCode == System.Net.HttpStatusCode.OK)
            //{
            //    var resultString = request.Content.ReadAsStringAsync().Result;
            //    var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
            //    nResult = objApiRest;
            //}

            return nResult;
        }

#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        public async Task<bool> FinalizaBascula()
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        {
            bool nResult = false;
            //String Bascula = "Test";
            ////clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            ////clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            ////clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");


            //var request = await clienteHttp.DeleteAsync(URL_Delete + Bascula.Trim());


            //if (request.StatusCode == System.Net.HttpStatusCode.OK)
            //{
            //    var resultString = request.Content.ReadAsStringAsync().Result;
            //    var objApiRest = JsonConvert.DeserializeObject<bool>(resultString);
            //    nResult = objApiRest;
            //}

            return nResult;
        }

#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        public async Task<float> ObtenPeso()
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        {
            float lc_Peso = 0;

            ////clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", URL_Servicio);
            ////clienteHttp.DefaultRequestHeaders.Add("access-control-allow-methods", "GET, POST, PUT, DELETE, OPTIONS");
            ////clienteHttp.DefaultRequestHeaders.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept");
            //var request = await clienteHttp.GetAsync(URL_Get);


            //if (request.StatusCode == System.Net.HttpStatusCode.OK)
            //{
            //    var resultString = request.Content.ReadAsStringAsync().Result;
            //    var objApiRest = JsonConvert.DeserializeObject<float>(resultString);

            //    lc_Peso = objApiRest;

            //}

            return lc_Peso;
        }

    }
}
