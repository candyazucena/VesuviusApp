using Fluxor;
using System.Collections.Generic;

namespace VesuviusApp.Client.Store.Serial
{
    public class Feature : Feature<SerialState>
    {
        public override string GetName() => "Serial";

        protected override SerialState GetInitialState() =>
            new SerialState(
                isLoading: false,
                serialDictionary: new Dictionary<string, Helpers.SerialClientModel>());
    }
}
