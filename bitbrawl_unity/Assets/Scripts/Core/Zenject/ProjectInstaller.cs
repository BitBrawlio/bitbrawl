using Core.Manager;
using Core.Quantum;
using Core.Quantum.Logger;
using Gameplay.EndGame.Mediator;
using Gameplay.Game.Mediator;
using Gameplay.Game.Player;
using Gameplay.Room.Mediator;
using Gameplay.ScriptableObjects;
using Gameplay.StateMachine;
using Quantum;
using UnityEngine;
using Zenject;

namespace Core.Zenject
{
    public class ProjectInstaller : MonoInstaller
    {
        [SerializeField]
        private RuntimeConfigAsset _config;

        [SerializeField]
        private FXManager _fxManager;

        public override void InstallBindings()
        {
            Container.Bind<RuntimeConfig>().FromInstance(_config.Config).AsSingle();
            Container.Bind<FXManager>().FromInstance(_fxManager).AsSingle();
            Container.BindInterfacesAndSelfTo<QuantumSessionLaunchCommand>().FromNew().AsSingle();
            Container.Bind<QuantumSessionDestroyCommand>().FromNew().AsSingle();

            Container.BindInterfacesAndSelfTo<RoomStateQuantumMediator>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<GameStateQuantumMediator>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<EndGameQuantumMediator>().FromNew().AsSingle();

            Container.BindInterfacesTo<QuantumGameCallbackHandler>().FromNew().AsSingle();
            Container.BindInterfacesTo<PlayerInputService>().FromNew().AsSingle();
            Container.BindInterfacesTo<QuantumLogger>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<GameStateMachine>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<PrefabQuantumSpawnerManager>().FromNew().AsSingle();
        }
    }
}