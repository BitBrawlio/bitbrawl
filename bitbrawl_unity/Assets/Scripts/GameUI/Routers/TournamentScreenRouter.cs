using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class TournamentScreenRouter
    {
        private readonly ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel> _mainMenuBuilder;
        private readonly ViewBuilder<RoomScreenView, RoomScreenViewModel> _roomScreenBuilder;

        public TournamentScreenRouter
        (
            ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel> greetingMenuBuilder,
            ViewBuilder<RoomScreenView, RoomScreenViewModel> roomScreenBuilder
        )
        {
            _mainMenuBuilder = greetingMenuBuilder;
            _roomScreenBuilder = roomScreenBuilder;
        }

        public async UniTask GotoRoom()
        {
            await _roomScreenBuilder.Build();
        }

        public async UniTaskVoid Back()
        {
            await _mainMenuBuilder.Build();
        }

    }
}
