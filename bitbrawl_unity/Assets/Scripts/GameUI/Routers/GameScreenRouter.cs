using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class GameScreenRouter
    {
        private readonly ViewBuilder<EndGameScreenView, EndGameScreenViewModel> _endGameScreenBuilder;

        public GameScreenRouter(ViewBuilder<EndGameScreenView, EndGameScreenViewModel> endGameScreenBuilder)
        {
            _endGameScreenBuilder = endGameScreenBuilder;
        }

        public void OpenEndScreen()
        {
            _endGameScreenBuilder.Build().Forget();
        }
    }
}