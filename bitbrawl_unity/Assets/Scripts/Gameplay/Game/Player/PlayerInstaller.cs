using UnityEngine;
using Zenject;

namespace Gameplay.Game.Player
{
    public class PlayerInstaller : MonoInstaller
    {
        [SerializeField]
        private EntityView _entityView;

        [SerializeField]
        private PlayerFlipSystem _flipSystem;

        [SerializeField]
        private PlayerBlinkFxSystem _blinkFxSystem;

        [SerializeField]
        private PlayerCameraShakeSystem _cameraShakeSystem;

        [SerializeField]
        private PlayerRunEffect _playerRunEffect;

        [SerializeField]
        private Renderer _renderer;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private SpawnParentedFXSystem _spawnParentedFXSystem;

        [SerializeField]
        private SpawnParentedDirectionFXSystem _spawnParentedDirectionFXSystem;

        [SerializeField]
        private PlayerCreateObservable _observable;


        public override void InstallBindings()
        {
            Container.Bind<EntityView>().FromInstance(_entityView).AsSingle();
            Container.Bind<Renderer>().FromInstance(_renderer).AsSingle();
            Container.Bind<Animator>().FromInstance(_animator).AsSingle();
            Container.BindInterfacesTo<PlayerFlipSystem>().FromInstance(_flipSystem);
            Container.BindInterfacesTo<PlayerBlinkFxSystem>().FromInstance(_blinkFxSystem);
            Container.BindInterfacesTo<PlayerCameraShakeSystem>().FromInstance(_cameraShakeSystem);
            Container.BindInterfacesTo<PlayerRunEffect>().FromInstance(_playerRunEffect);
            Container.BindInterfacesTo<PlayerCreateObservable>().FromInstance(_observable).AsSingle();
            Container.BindInterfacesTo<SpawnParentedFXSystem>().FromInstance(_spawnParentedFXSystem).AsSingle();
            Container.BindInterfacesTo<SpawnParentedDirectionFXSystem>().FromInstance(_spawnParentedDirectionFXSystem).AsSingle();
        }
    }
}