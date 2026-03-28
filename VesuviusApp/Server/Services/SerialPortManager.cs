//using RJCP.IO.Ports;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Scale project 
//https://github.com/iheng/windows_scale_service/blob/c5d2dcba1c583faeed77cc4a7b930642dcf78929/Scale_Service/Shared/Scale_Model.cs

// Important!
//https://johnthiriet.com/cancel-asynchronous-operation-in-csharp/
//https://medium.com/@ricardo.torres89.rt/asynchronous-data-streaming-with-net-core-3-0-grpc-and-iasyncenumerable-d970b53177e
//https://dev.to/noseratio/c-events-as-asynchronous-streams-with-reactivex-or-channels-82k
//https://csharp.christiannagel.com/2019/03/20/asyncstreams/

// Other
//https://docs.microsoft.com/en-us/aspnet/core/signalr/streaming?view=aspnetcore-3.1
//https://medium.com/@sergiis/before-c-8-0-async-streams-come-out-d154f8a20ce9
//https://blog.jetbrains.com/dotnet/2019/09/16/async-streams-look-new-language-features-c-8/
namespace VesuviusApp.Server.Services
{
    public class SerialPortManager : StreamManager
    {
        //private class SerialPortHolder
        //{
        //    public IAsyncEnumerable<string> Source;
        //    public ConcurrentDictionary<long, Channel<string>> Viewers = new ConcurrentDictionary<long, Channel<string>>();
        //}

        //private readonly ConcurrentDictionary<string, StreamHolder> _streams = new ConcurrentDictionary<string, StreamHolder>();
        //private long _globalClientId;

        public async Task OpenSerialPortAsync(string serialPortName)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            var serialPort = new SerialPort()
            {
                PortName = serialPortName,
                BaudRate = 9600,
                Parity = Parity.None,
                StopBits = StopBits.One,
                DataBits = 8,
                Handshake = Handshake.None,

                RtsEnable = true,
                DtrEnable = true,

                //NewLine = (@"&N")
                NewLine = "\n"
            };
            try
            {
                if (!serialPort.IsOpen)
                {
                    serialPort.Open();
                }
                var stream = DataReceivedAsync(serialPort, cancellationTokenSource.Token);
                //var stream = TestGetDataAsync();
                await RunStreamAsync(serialPortName, stream);
            }
            finally
            {
                cancellationTokenSource.Cancel();
                serialPort.Close();
                serialPort.Dispose();
            }
        }
        public async IAsyncEnumerable<string> TestGetDataAsync()
        {
            for (var i = 1; i <= 100; i++)
            {
                // Simulate a delay for show how it works. 
                await Task.Delay(2000);
                yield return i.ToString();
            }
        }

        public List<string> ListSerialPorts()
        {
            return SerialPort.GetPortNames().ToList();
        }

        private async IAsyncEnumerable<string> DataReceivedAsync(SerialPort serialPort, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            try
            {
                while (serialPort.IsOpen && !cancellationToken.IsCancellationRequested)
                {
                    //var buffer = new byte[serialPort.ReadBufferSize];
                    //var numBytesRead = await serialPort.ReadAsync(buffer, 0, serialPort.ReadBufferSize);
                    //var bytesReceived = new byte[numBytesRead];
                    //yield return bytesReceived;
                    await Task.Delay(500);
                    var result = serialPort.ReadExisting();
                    yield return result;
                }
            }
            finally
            {
                serialPort.Close();
                serialPort.Dispose();
            }
        }

#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        public async Task CloseSerialPortAsync(string serialPortName)
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica. Puede usar el operador 'await' para esperar llamadas API que no sean de bloqueo o 'await Task.Run(...)' para hacer tareas enlazadas a la CPU en un subproceso en segundo plano.
        {
            OpenSerialPortAsync(serialPortName).Dispose();
        }

    }
}
