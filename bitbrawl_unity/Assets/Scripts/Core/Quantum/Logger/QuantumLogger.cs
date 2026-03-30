using System;
using Quantum;
using UnityEngine;
using Zenject;
using LogType = Quantum.LogType;

namespace Core.Quantum.Logger
{
    public class QuantumLogger : IInitializable, IDisposable
    {
        public void Initialize()
        {
            QuantumEvent.Subscribe(listener: this, handler: (EventLog e) => { Log(e); });
        }

        public void Dispose()
        {
            QuantumEvent.UnsubscribeListener(this);
        }
        
        private void Log(EventLog e)
        {
            switch (e.Type)
            {
                case LogType.Log:
                {
                    Debug.Log(e.Description);
                    break;
                }
                case LogType.Warning:
                {
                    Debug.LogWarning(e.Description);
                    break;
                }
                case LogType.Error:
                {
                    Debug.LogError(e.Description);
                    break;
                }
            }
        }
    }
}