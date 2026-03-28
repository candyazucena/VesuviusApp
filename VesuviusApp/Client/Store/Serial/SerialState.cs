using System.Collections.Generic;
using VesuviusApp.Client.Helpers;

namespace VesuviusApp.Client.Store.Serial
{
    public class SerialState
    {
        public bool IsLoading { get; private set; }

        public Dictionary<string, SerialClientModel> SerialDictionary { get; }

        public SerialState(bool isLoading, Dictionary<string, SerialClientModel> serialDictionary)
        {
            IsLoading = isLoading;
            SerialDictionary = serialDictionary;
        }
    }
}
