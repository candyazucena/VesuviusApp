using VesuviusApp.Client.Grpc;

namespace VesuviusApp.Client.Store.Serial
{
    public class GetSerialStatusAction
    {
        public SerialStatusRequest SerialStatusRequest { get; }
        public GetSerialStatusAction(SerialStatusRequest serialStatusRequest)
        {
            SerialStatusRequest = serialStatusRequest;
        }
    }
}
