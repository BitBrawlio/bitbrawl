using Gameplay.ScriptableObjects;
using Zenject;

namespace GameUI.Installers
{
    public class UICharactersInstaller : MonoInstaller
    {
        public UICharactersAsset _asset;

        public override void InstallBindings()
        {
            Container.Bind<ICharactersRepository>().FromInstance(_asset).AsSingle();
        }
    }
}