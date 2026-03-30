using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameUI.Base
{
    public interface IPrefabLoader<TComponent> where TComponent : MonoBehaviour
    {
        public UniTask<TComponent> Load();
    }
}