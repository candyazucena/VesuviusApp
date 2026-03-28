using VesuviusApp.Client.Grpc;

namespace VesuviusApp.Client.Helpers
{
    public class SerialClientModel
    {
        public SerialStatusResponse Status { get; set; }
        public SerialDataResponse Read { get; set; }
        public SerialDataRequest Write { get; set; }

#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public SerialClientModel(SerialStatusResponse status, SerialDataResponse? read = default, SerialDataRequest? write = default)
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        {
            Status = status;
            Read = read;
            Write = write ?? new SerialDataRequest { Write = "" };
        }
    }
}
