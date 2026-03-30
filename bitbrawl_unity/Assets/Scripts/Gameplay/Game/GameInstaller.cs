using Core.Manager;
using UnityEngine;
using Zenject;

namespace Gameplay.Game
{
    public class GameInstaller : MonoInstaller
    {
        public static GameInstaller instance;

        [SerializeField] 
        private CameraController _cameraController;

        [SerializeField] 
        private MapSelector _mapSelector;

        private void Awake()
        {
            if (instance == null) instance = this;
        }

        private void OnDestroy()
        {
            instance = null;
        }

        public override void InstallBindings()
        {
            Container.Bind<MapSelector>().FromInstance(_mapSelector).AsSingle();
            Container.BindInterfacesAndSelfTo<CameraController>().FromInstance(_cameraController).AsSingle();
        }

        public void SetPlayerCount(int gameMode)
        {
            int playerCount = 4;
            switch (gameMode)
            {
                case 0:
                    {
                        playerCount = 2;
                        break;
                    }
                case 1:
                case 2:
                    {
                        playerCount = 4;
                        break;
                    }
            }
            _cameraController.SetPlayerCount(playerCount);
        }
    }
}
