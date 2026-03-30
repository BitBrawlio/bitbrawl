using GameUI.Base;
using Zenject;

namespace GameUI.Installers
{
    public class UIEssentialsInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<UIWorld>().AsSingle();

            ViewModelsInstaller.Install(Container);
        }
    }
}