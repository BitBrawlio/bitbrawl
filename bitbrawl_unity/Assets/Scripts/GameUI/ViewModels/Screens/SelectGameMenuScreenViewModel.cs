using Core.Network.Interface;
using Core.Quantum;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Components;
using UniRx;
using Utilities.Extensions;

namespace GameUI.ViewModels.Screens
{
    public class SelectGameMenuScreenViewModel : ScreenViewModel
    {
        private readonly QuantumSessionLaunchCommand _launchCommand;
        private readonly SelectGameMenuRouter _router;

        public ReactiveCommand BackCommand { get; } = new();
        public MatchmakingViewModel Matchmaking { get; }
        public PrivateGameCreationViewModel PrivateGame { get; }
        public PopupsFactory PopupsFactory { get; }
        public IReactiveProperty<bool> Spinner { get; }

        public IMatchmaker localMatchmaker;

        public SelectGameMenuScreenViewModel
        (
            SelectGameMenuRouter router,
            MatchmakingViewModel matchmakingViewModel,
            PrivateGameCreationViewModel privateGameCreationViewModel,
            IMatchmaker matchmaker,
            QuantumSessionLaunchCommand launchCommand, PopupsFactory popupsFactory
        )
        {
            Matchmaking = matchmakingViewModel;
            PrivateGame = privateGameCreationViewModel;
            PopupsFactory = popupsFactory;
            Spinner = new ReactiveProperty<bool>(false);
            localMatchmaker = matchmaker;

            _launchCommand = launchCommand;
            _router = router;

            BackCommand.Subscribe(_ =>
            {
                matchmaker.Disconnect();
                router.Back().Forget();
            }).AddTo(Disposables);

            matchmaker.IsRoomReady.WhenTrue().Subscribe(b => { LaunchGame().Forget(); }).AddTo(Disposables);
        }

        private async UniTask LaunchGame()
        {
            Spinner.Value = true;
            await _launchCommand.Execute();
            await _router.GotoRoom();
            Spinner.Value = false;
        }
    }
}