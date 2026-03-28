using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VesuviusApp.Server.Services;

namespace VesuviusApp.Server.Hubs
{
    public class SerialPortHub : Hub
    {
        private readonly SerialPortManager _serialPortManager;

        public SerialPortHub(SerialPortManager serialPortManager)
        {
            _serialPortManager = serialPortManager;
        }

        public List<string> ListStreams()
        {
            return _serialPortManager.ListStreams();
        }

        public async Task RequestListStreams()
        {
            var list = _serialPortManager.ListStreams();
            await Clients.All.SendAsync("ResponseListStreams", list);
        }

        public async Task RequestListSerialPorts()
        {
            var list = _serialPortManager.ListSerialPorts();
            await Clients.All.SendAsync("ResponseListSerialPorts", list);
        }

        public IAsyncEnumerable<string> WatchStream(string streamName, CancellationToken cancellationToken)
        {
            return _serialPortManager.Subscribe(streamName, cancellationToken);
        }

        public async void OpenSerialPortAsync(string streamName)
        {
            try
            {
                var streamTask = _serialPortManager.OpenSerialPortAsync(streamName);

                // Tell everyone about your stream!
                await Clients.All.SendAsync("AddStream", streamName);

                await streamTask;
            }
            finally
            {
                await Clients.All.SendAsync("RemoveStream", streamName);
            }
        }

        public async void CloseSerialPortAsync(string streamName)
        {
            try
            {
                var streamTask = _serialPortManager.CloseSerialPortAsync(streamName);

                // Tell everyone about your stream!
                await Clients.All.SendAsync("RemoveStream", streamName);

                await streamTask;
            }
            finally
            {

            }
        }
    }
}
