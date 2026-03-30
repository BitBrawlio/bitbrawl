using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class GreetingMenuRouter
    {
        private readonly ViewBuilder<SelectGameMenuScreenView, SelectGameMenuScreenViewModel>
            _selectGameMenuScreenBuilder;

        public GreetingMenuRouter(
            ViewBuilder<SelectGameMenuScreenView, SelectGameMenuScreenViewModel> selectGameMenuScreenBuilder)
        {
            _selectGameMenuScreenBuilder = selectGameMenuScreenBuilder;
        }

        public void GotoGames()
        {
            _selectGameMenuScreenBuilder.Build().Forget();
        }
    }
}