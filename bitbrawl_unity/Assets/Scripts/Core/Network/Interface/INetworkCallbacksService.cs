namespace Core.Network.Interface
{
    public interface INetworkCallbacksService
    {
        public void AddCallbacks(object obj);
        public void RemoveCallbacks(object obj);
    }
}