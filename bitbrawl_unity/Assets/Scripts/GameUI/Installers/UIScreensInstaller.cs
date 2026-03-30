using System;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Screens;
using GameUI.Views.Screens;
using UnityEngine;
using Zenject;

namespace GameUI.Installers
{
    [CreateAssetMenu(menuName = "Installers/UIScreensInstaller")]
    public class UIScreensInstaller : ScriptableObjectInstaller
    {
        [SerializeField]
        private MainMenuScreenView _mainMenuPrefab;
        [SerializeField]
        private CasualPlayScreenView _casualPlayScreenPrefab;

        [SerializeField]
        private TournamentScreenView _tournamentScreenPrefab;

        [SerializeField]
        private RoomScreenView _roomPrefab;

        [SerializeField]
        private GameScreenView _gameScreenPrefab;

        [SerializeField]
        private EndGameScreenView _endGameScreenPrefab;

        public override void InstallBindings()
        {
            InstallViewWithPrefab<MainMenuRouter, MainMenuScreenView, MainMenuScreenViewModel>(
               _mainMenuPrefab);
            InstallViewWithPrefab<CasualPlayRouter, CasualPlayScreenView, CasualPlayScreenViewModel>(
                _casualPlayScreenPrefab);
            InstallViewWithPrefab<TournamentScreenRouter, TournamentScreenView, TournamentScreenViewModel>(
                _tournamentScreenPrefab);
            InstallViewWithPrefab<RoomRouter, RoomScreenView, RoomScreenViewModel>(_roomPrefab);
            InstallViewWithPrefab<GameScreenRouter, GameScreenView, GameScreenViewModel>(_gameScreenPrefab);
            InstallViewWithPrefab<EndGameScreenView, EndGameScreenViewModel>(_endGameScreenPrefab);
        }


        private void InstallViewWithPrefab<TView, TViewModel>(TView prefab)
            where TView : MonoView<TViewModel> where TViewModel : IDisposable
        {
            Container.BindFactory<TViewModel, PlaceholderFactory<TViewModel>>().AsSingle();

            Container.BindInterfacesAndSelfTo<ViewBuilder<TView, TViewModel>>().AsSingle();
            Container.BindInterfacesTo<PlainPrefabLoader<TView>>().AsSingle().WithArguments(prefab);
        }

        private void InstallViewWithPrefab<TRouter, TView, TViewModel>(TView prefab)
            where TView : MonoView<TViewModel> where TViewModel : IDisposable
        {
            Container.BindInterfacesAndSelfTo<TRouter>().AsSingle();

            InstallViewWithPrefab<TView, TViewModel>(prefab);
        }
    }
}