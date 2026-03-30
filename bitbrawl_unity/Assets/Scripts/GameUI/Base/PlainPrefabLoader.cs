using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

namespace GameUI.Base
{
    [UsedImplicitly]
    public class PlainPrefabLoader<TComponent> : IPrefabLoader<TComponent> where TComponent : MonoBehaviour
    {
        private readonly TComponent _prefab;

        public PlainPrefabLoader(TComponent prefab)
        {
            _prefab = prefab;
        }

        public UniTask<TComponent> Load()
        {
            return new UniTask<TComponent>(_prefab);
        }
    }
}