using VesuviusApp.Client.Grpc;

namespace VesuviusApp.Client.Store.Serial
{
    public class GetSerialStatusActionResult
    {
        public SerialStatusResponse SerialStatusResponse { get; }
        public GetSerialStatusActionResult(SerialStatusResponse serialStatusResponse)
        {
            SerialStatusResponse = serialStatusResponse;
        }
    }
}
