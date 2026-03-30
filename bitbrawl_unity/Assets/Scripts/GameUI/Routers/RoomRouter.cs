using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class RoomRouter
    {
        private readonly ViewBuilder<GameScreenView, GameScreenViewModel> _gameScreenBuilder;

        private readonly ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel>
            _mainMenuScreenBuilder;

        public RoomRouter
        (
            ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel> mainMenuScreenBuilder,
            ViewBuilder<GameScreenView, GameScreenViewModel> gameScreenBuilder
        )
        {
            _mainMenuScreenBuilder = mainMenuScreenBuilder;
            _gameScreenBuilder = gameScreenBuilder;
        }

        public async UniTask GotoGame()
        {
            await _gameScreenBuilder.Build();
        }

        public async UniTaskVoid Back()
        {
            await _mainMenuScreenBuilder.Build();
        }
    }
}