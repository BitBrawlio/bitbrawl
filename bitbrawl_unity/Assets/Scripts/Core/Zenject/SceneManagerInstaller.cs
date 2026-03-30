using Core.Manager;
using Core.Observers;
using UnityEngine;
using Zenject;

namespace Core.Zenject
{
    public class SceneManagerInstaller : MonoInstaller
    {
        [SerializeField]
        [Range(0, 1)]
        private float _progressAnimationMultiplier;

        public override void InstallBindings()
        {
            Container.BindInterfacesTo<LoadingObserver>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<BitbrawlSceneManager>().FromNew().AsSingle()
                .WithArguments(_progressAnimationMultiplier);
        }
    }
}