using Gameplay.EndGame.Mediator;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using Spine.Unity;
using UniRx;

namespace GameUI.ViewModels.Components
{
    public class CharacterDisplayViewModel : ScreenViewModel
    {
        public const string WIN_STATE = "win";
        public const string WIN_STATE_LOOP = "win_loop";
        public const string DEFEAT_STATE = "defeat";
        public const string DEFEAT_STATE_LOOP = "defeat_loop";
        public readonly IReadOnlyReactiveProperty<bool> IsPlayerWin;
        public readonly IReadOnlyReactiveProperty<int> teamData;
        public readonly IReadOnlyReactiveProperty<SkeletonDataAsset> SkeletonData;

        public CharacterDisplayViewModel(PlayerEndGameData data, CharacterContainer characterContainer)
        {
            var isPlayerWin = new ReactiveProperty<bool>(data.IsWinner);
            teamData = new ReactiveProperty<int>(data.TeamID);
            IsPlayerWin = isPlayerWin;

            SkeletonData = new ReactiveProperty<SkeletonDataAsset>(characterContainer.SkeletonData);
        }
    }
}