using System;
using Core.Manager.Interfaces;
using GameUI.Base;
using GameUI.ViewModels.Popups;
using GameUI.ViewModels.Screens;
using GameUI.Views.Popups;
using GameUI.Views.Screens;

namespace Core.Observers
{
    public class LoadingObserver : IDisposable
    {
        private readonly ISceneManager _sceneManager;
        private readonly PopupsFactory _popupsFactory;

        public LoadingObserver(ISceneManager sceneManager, PopupsFactory popupsFactory)
        {
            _sceneManager = sceneManager;
            _popupsFactory = popupsFactory;
            _sceneManager.LoadingStarted += OnLoadingStarted;
        }

        private void OnLoadingStarted()
        {
            _popupsFactory.OpenPopup<LoadingScreenView, LoadingScreenViewModel>(
                new LoadingScreenViewModel(_sceneManager));
        }

        public void Dispose()
        {
            _sceneManager.LoadingStarted -= OnLoadingStarted;
        }
    }
}