using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class MainMenuRouter
    {
        private readonly ViewBuilder<CasualPlayScreenView, CasualPlayScreenViewModel>
            _casualPlayScreenBuilder;
        private readonly ViewBuilder<TournamentScreenView, TournamentScreenViewModel>
            _tournamentScreenBuilder;

        public MainMenuRouter(
            ViewBuilder<CasualPlayScreenView, CasualPlayScreenViewModel> casualPlayScreenBuilder,
            ViewBuilder<TournamentScreenView, TournamentScreenViewModel> tournamentScreenBuilder)
        {
            _casualPlayScreenBuilder = casualPlayScreenBuilder;
            _tournamentScreenBuilder = tournamentScreenBuilder;
        }

        public void GotoCasualPlay()
        {
            _casualPlayScreenBuilder.Build().Forget();
        }

        public void GotoTournament()
        {
            _tournamentScreenBuilder.Build().Forget();
        }
    }
}