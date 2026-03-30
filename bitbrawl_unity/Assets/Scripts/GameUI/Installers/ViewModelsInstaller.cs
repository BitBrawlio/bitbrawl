using Gameplay.EndGame.Mediator;
using Gameplay.Game.Mediator;
using Gameplay.ScriptableObjects;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Popups;
using Quantum;
using Zenject;

namespace GameUI.Installers
{
    public class ViewModelsInstaller : Installer<ViewModelsInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<RegionsViewModel>().AsSingle();
            Container.Bind<UserViewModel>().AsSingle();
            Container.Bind<MatchmakingViewModel>().AsSingle();
            Container.Bind<MultipleModeMatchmakingViewModel>().AsSingle();
            Container.Bind<PrivateGameCreationViewModel>().AsSingle();
            Container.Bind<MenuPopupViewModel>().AsSingle();
            Container.Bind<RematchPopupViewModel>().AsSingle();
            Container.Bind<SettingsMainMenuViewModel>().AsSingle();

            Container
                .BindFactory<PlayerRef, int, RoomPlayerViewModel,
                    PlaceholderFactory<PlayerRef, int, RoomPlayerViewModel>>();
            Container
                .BindFactory<PlayerGameData,
                    GamePlayerViewModel,
                    PlaceholderFactory<PlayerGameData, GamePlayerViewModel>>();
            Container
                .BindFactory<PlayerEndGameData, PlayerStatsViewModel,
                    PlaceholderFactory<PlayerEndGameData, PlayerStatsViewModel>>();
            Container
                .BindFactory<PlayerEndGameData, CharacterContainer, CharacterDisplayViewModel, PlaceholderFactory<
                    PlayerEndGameData,
                    CharacterContainer, CharacterDisplayViewModel>>();
        }
    }
}