using Fluxor;

namespace VesuviusApp.Client.Store.Serial
{
    public static class Reducer
    {
        [ReducerMethod]
        public static SerialState Reduce(SerialState state, GetSerialStatusAction action) =>
            new SerialState(isLoading: true, serialDictionary: state.SerialDictionary);

        [ReducerMethod]
        public static SerialState Reduce(SerialState state, GetSerialStatusActionResult action) =>
            new SerialState(isLoading: false, serialDictionary: state.SerialDictionary);
    }
}
