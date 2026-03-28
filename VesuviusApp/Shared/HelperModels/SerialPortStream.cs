using System;
using System.Threading;

namespace VesuviusApp.Shared.HelperModels
{
    public class SerialPortStream
    {
        public string Name { get; set; }
        public bool IsOpen { get; set; }
        public bool IsStreaming { get; set; }
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public CancellationTokenSource? CancellationTokenSource { get; set; }
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
#pragma warning disable CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public string? RawValue { get; set; }
#pragma warning restore CS8632 // La anotación para tipos de referencia que aceptan valores NULL solo debe usarse en el código dentro de un contexto de anotaciones "#nullable".
        public double? Value
        {
            get
            {
                if (!String.IsNullOrWhiteSpace(RawValue))
                {
                    var result = RawValue.Substring(RawValue.Length - 6);
                    return double.Parse(result);
                }
                return 0;
            }
        }
        public double? LastValue { get; set; }
    }

}
