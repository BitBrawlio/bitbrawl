using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class CasualPlayRouter
    {
        private readonly ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel> _mainMenuBuilder;
        private readonly ViewBuilder<RoomScreenView, RoomScreenViewModel> _roomScreenBuilder;

        public CasualPlayRouter
        (
            ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel> menuMenuBuilder,
            ViewBuilder<RoomScreenView, RoomScreenViewModel> roomScreenBuilder
        )
        {
            _mainMenuBuilder = menuMenuBuilder;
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