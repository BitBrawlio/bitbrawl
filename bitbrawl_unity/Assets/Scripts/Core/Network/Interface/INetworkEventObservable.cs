namespace Core.Network.Interface
{
    public interface INetworkEventObservable
    {
        public void AddObserver(object obj);
        public void RemoveObserver(object obj);
    }
}