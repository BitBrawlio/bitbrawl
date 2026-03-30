using System;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace Core.Manager.Interfaces
{
    public enum ActiveScenes
    {
        Menu,
        Game
    }

    public interface ISceneManager
    {
        public event Action LoadingStarted;
        public event Action LoadingFinished;

        public bool IsLoading { get; }

        public string CurrentScene { get; }

        public UniTask LoadScene(ActiveScenes sceneName);
        public IReadOnlyReactiveProperty<float> LoadingProgress { get; }
    }
}