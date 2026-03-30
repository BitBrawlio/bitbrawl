using System.Collections.Generic;
using Core.Network.Interface;

namespace Core.Network
{
    public sealed class NetworkEventObservable<T> : INetworkEventObservable
    {
        private List<T> _observers = new List<T>();

        public void AddObserver(object obj)
        {
            if (obj.GetType().GetInterface(typeof(T).Name) == null)
                return;

            _observers.Add((T) obj);
        }

        public void RemoveObserver(object obj)
        {
            if (obj is T castedObject)
            {
                if (!_observers.Contains(castedObject))
                    return;

                _observers.Remove(castedObject);
            }
        }

        public IList<T> GetObservers()
        {
            return _observers;
        }
    }
}