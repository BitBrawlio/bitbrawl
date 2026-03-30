using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;

namespace GameUI.Routers
{
    public class SelectGameMenuRouter
    {
        private readonly ViewBuilder<GreetingMenuScreenView, GreetingMenuScreenViewModel> _greetingMenuBuilder;
        private readonly ViewBuilder<RoomScreenView, RoomScreenViewModel> _roomScreenBuilder;

        public SelectGameMenuRouter
        (
            ViewBuilder<GreetingMenuScreenView, GreetingMenuScreenViewModel> greetingMenuBuilder,
            ViewBuilder<RoomScreenView, RoomScreenViewModel> roomScreenBuilder
        )
        {
            _greetingMenuBuilder = greetingMenuBuilder;
            _roomScreenBuilder = roomScreenBuilder;
        }

        public async UniTask GotoRoom()
        {
            await _roomScreenBuilder.Build();
        }

        public async UniTaskVoid Back()
        {
            await _greetingMenuBuilder.Build();
        }
    }
}