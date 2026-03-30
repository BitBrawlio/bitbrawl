using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;
using Zenject;

namespace GameUI.Installers
{
    public class UIEntryPointInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
           /* Container
                .BindInterfacesAndSelfTo<
                    UIEntryPoint<ViewBuilder<GreetingMenuScreenView, GreetingMenuScreenViewModel>>>()
                .AsSingle()
                .NonLazy();*/
            Container
                .BindInterfacesAndSelfTo<
                    UIEntryPoint<ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel>>>()
                .AsSingle()
                .NonLazy();
        }
    }
}