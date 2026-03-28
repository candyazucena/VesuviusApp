using Blazored.LocalStorage;
using Fluxor;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
//using VesuviusApp.Shared.Validators;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using VesuviusApp.Client.Grpc;
using VesuviusApp.Client.Middleware.Logging;
//using VesuviusApp.Client.Validators;
using VesuviusApp.Client.Pages.Login;
using VesuviusApp.Client.Services;

namespace VesuviusApp.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            var baseAddress = builder.HostEnvironment.BaseAddress;
            Console.WriteLine(baseAddress);

            builder.RootComponents.Add<App>("#app");

            //builder.Services.AddHttpClient("VesuviusApp.ServerAPI", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress))
            //    .AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

            builder.Services.AddHttpClient("VesuviusApp.ServerAPI", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)); ;
            //Inicio - AMDA - 25Feb21 - Se agrega para el control de los Catalogos
            builder.Services.AddScoped<ODataClientService>();
            //Fin - AMDA - 25Feb21 - Se agrega para el control de los Catalogos


            // Supply HttpClient instances that include access tokens when making requests to the server project
            builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("VesuviusApp.ServerAPI"));
            builder.Services.AddScoped<IJsonPlaceholderApiService, JsonPlaceholderApiService>();
            //builder.Services.AddScoped<IValidatePartNumber, ValidatePartNumber>();
            //Inicio - AMDA - 01Mar21 - Se agrega para el control de los Catalogos
            builder.Services.AddScoped<IApiClientService, ApiClientService>();
            //Inicio - AMDA - 01Mar21  - Se agrega para el control de los Catalogos

            //builder.Services.AddApiAuthorization();

            //Bryan - Inicio - Config Grpc Serial (Scale) y LabelMatrix
            builder.Services.AddSingleton(services =>
            {
                // Create a gRPC-Web channel pointing to the backend server
                var httpClient = new HttpClient(new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler()));
                //var baseUri = services.GetRequiredService<NavigationManager>().BaseUri;
                var uri = new Uri("https://localhost:5001");
                var channel = GrpcChannel.ForAddress(uri, new GrpcChannelOptions { HttpClient = httpClient });
                // Now we can instantiate gRPC clients for this channel
                return new GrpcSerial.GrpcSerialClient(channel);
            });

            builder.Services.AddSingleton(services =>
            {
                // Create a gRPC-Web channel pointing to the backend server
                var httpClient = new HttpClient(new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler()));
                //var baseUri = services.GetRequiredService<NavigationManager>().BaseUri;
                var uri = new Uri("https://localhost:5001");
                var channel = GrpcChannel.ForAddress(uri, new GrpcChannelOptions { HttpClient = httpClient });
                // Now we can instantiate gRPC clients for this channel
                return new GrpcLabelMatrix.GrpcLabelMatrixClient(channel);
            });
            //Bryan - Fin - Config Grpc Serial (Scale) y LabelMatrix


            //Inicio - AMDA - 25Feb21 - Se agrega para el control de los Catalogos
            // MudBlazor
            builder.Services.AddMudServices();

            //builder.Services.AddMudBlazorDialog();
            //builder.Services.AddMudBlazorSnackbar();
            //builder.Services.AddMudBlazorResizeListener();

            // Fluxor
            //builder.Services.TryAddTransient<IStateFacade, StateFacade>();
            builder.Services.AddFluxor(o => o
                .ScanAssemblies(typeof(Program).Assembly)
                .UseRouting()
                .AddMiddleware<LoggingMiddleware>()
                .UseReduxDevTools());
            //Fin - AMDA - 25Feb21 - Se agrega para el control de los Catalogos

            //Inicio - Bryan - Se agrega para almacenar la información de la sesión iniciada
            //builder.Services.AddSingleton<SessionContainer>();
            builder.Services.AddScoped<SessionContainer>();
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddScoped<ApiSession>();

            await builder.Build().RunAsync();
        }
    }
}
