using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class MenuPopupRouter
    {
        private readonly ViewBuilder<CasualPlayScreenView, CasualPlayScreenViewModel> _casualPlayMenu;

        public MenuPopupRouter(ViewBuilder<CasualPlayScreenView, CasualPlayScreenViewModel> casualPlayMenu)
        {
            _casualPlayMenu = casualPlayMenu;
        }

        public void GotoMenu()
        {
            _casualPlayMenu.Build().Forget();
        }
    }
}