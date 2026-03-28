using Fluxor;
using Google.Protobuf.WellKnownTypes;
using System.Threading;
using System.Threading.Tasks;
using VesuviusApp.Client.Grpc;

namespace VesuviusApp.Client.Store.Serial
{
    public class Effect
    {
        private readonly GrpcSerial.GrpcSerialClient SerialClient;
        public Effect(GrpcSerial.GrpcSerialClient serialClient)
        {
            SerialClient = serialClient;
        }

        //[EffectMethod]
        //public async Task HandleFetchDataAction(FetchDataAction action, IDispatcher dispatcher)
        //{
        //	var forecasts = await Http.GetFromJsonAsync<WeatherForecast[]>("WeatherForecast");
        //	dispatcher.Dispatch(new FetchDataResultAction(forecasts));
        //}

        [EffectMethod]
        public async Task HandleGetStatusAction(GetSerialStatusAction action, IDispatcher dispatcher)
        {
            var request = new Empty();
            using (var call = SerialClient.GetStatus(request))
            {
                while (await call.ResponseStream.MoveNext(new CancellationToken()))
                {
                    var response = call.ResponseStream.Current;
                    dispatcher.Dispatch(new GetSerialStatusActionResult(response));
                }
            }
        }

        //      [EffectMethod]
        //public async Task HandleGetSerialValueAction(GetSerialValueAction action, IDispatcher dispatcher)
        //{
        //	Console.WriteLine("Getting customer with Id: 42");
        //	string jsonFromServer = $"{{\"Id\":42,\"RowVersion\":\"AQIDBAUGBwgJCgsMDQ4PEA==\",\"Name\":\"Our first customer\"}}";
        //	var objectFromServer = JsonConvert.DeserializeObject<Customer>(jsonFromServer);
        //	dispatcher.Dispatch(new GetSerialValueResultAction(objectFromServer));
        //}
    }
}
