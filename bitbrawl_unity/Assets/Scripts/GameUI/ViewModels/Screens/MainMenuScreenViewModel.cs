using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Popups;
using GameUI.Views.Popups;
using System;
using UniRx;
using UnityEngine;

namespace GameUI.ViewModels.Screens
{
    public class MainMenuScreenViewModel : ScreenViewModel
    {
        public IReactiveCommand<Unit> OpenGamesCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> CasualPlayCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> TournamentCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> OpenControlsCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> OpenSettingsCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> ExitGameCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> OpenRankingCommand { get; } = new ReactiveCommand();
        public IReactiveCommand<Unit> OpenLanguageCommand { get; } = new ReactiveCommand();
        public ReactiveCommand EmptyCommand { get; }

        public RegionsViewModel Regions { get; }
        public UserViewModel User { get; }
        public PopupsFactory PopupsFactory { get; }

        public ReactiveCommand MenuCommand { get; }
        public MainMenuScreenViewModel(
            RegionsViewModel regions,
            UserViewModel user, IMatchmaker matchmaker, MainMenuRouter mainMenuRouter,
            PopupsFactory popupsFactory, SettingsMainMenuViewModel settingPopupViewModel)
        {
            Regions = regions;
            User = user;
            PopupsFactory = popupsFactory;

            ExitGameCommand.Subscribe(unit =>
            {
#if !UNITY_EDITOR && UNITY_WEBGL
                Application.OpenURL("about:blank");
#else
                Application.Quit();
#endif
            }).AddTo(Disposables);

            OpenGamesCommand.Subscribe(_ =>
            {
                string usernameToConnect = "";
#if AI_BUILD
                usernameToConnect = $"Player[{Guid.NewGuid().ToString()[..8]}]";
#else
                usernameToConnect = user.Username.Value;
#endif
                matchmaker.Connect(regions.SelectedRegion.Value.Code, usernameToConnect).ToObservable().Subscribe(
                    status =>
                    {
                        if (status.Connected)
                        {
                            mainMenuRouter.GotoCasualPlay();
                        }
                    });
            }).AddTo(Disposables);

            CasualPlayCommand.Subscribe(_ =>
            {
                string usernameToConnect = "";

                usernameToConnect = user.Username.Value;

                matchmaker.Connect(regions.SelectedRegion.Value.Code, usernameToConnect).ToObservable().Subscribe(
                    status =>
                    {
                        if (status.Connected)
                        {
                            mainMenuRouter.GotoCasualPlay();
                        }
                    });
            }).AddTo(Disposables);

            TournamentCommand.Subscribe(_ =>
            {
                string usernameToConnect = "";
#if AI_BUILD
                usernameToConnect = $"Player[{Guid.NewGuid().ToString()[..8]}]";
#else
                usernameToConnect = user.Username.Value;
#endif
                matchmaker.Connect(regions.SelectedRegion.Value.Code, usernameToConnect).ToObservable().Subscribe(
                    status =>
                    {
                        if (status.Connected)
                        {
                            mainMenuRouter.GotoTournament();
                        }
                    });
            }).AddTo(Disposables);

            MenuCommand = new ReactiveCommand().AddTo(Disposables);
            MenuCommand.Subscribe(_ =>
                    popupsFactory.OpenPopup<SettingsMainMenuView, SettingsMainMenuViewModel>(settingPopupViewModel).AddTo(Disposables))
                .AddTo(Disposables);
        }
    }
}