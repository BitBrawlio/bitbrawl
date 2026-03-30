using System;
using Core.Manager.Interfaces;
using Core.Network;
using Core.Network.Interface;
using Core.Quantum;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Popups;
using GameUI.Views.Screens;
using Photon.Realtime;
using UniRx;
using UnityEngine;
using Utilities.Extensions;

namespace Core.Observers
{
    public class NetworkConnectionObserver : IDisposable
    {
        private readonly CompositeDisposable _disposable;

        public NetworkConnectionObserver(PopupsFactory popupsFactory,
            IMatchmaker matchmaker, ISceneManager sceneManager,
            ViewBuilder<MainMenuScreenView, MainMenuScreenViewModel> mainMenuBuilder,
            QuantumSessionDestroyCommand destroyCommand)
        {
            _disposable = new CompositeDisposable();
            var disconnectCommand = new ReactiveCommand();

            matchmaker.Client.WhereNotNull().Subscribe(ConnectingToClient).AddTo(_disposable);

            disconnectCommand.Subscribe(Disconnect).AddTo(_disposable);

            void ConnectingToClient(BitbrawlLoadBalancingClient client)
            {
                client.Connecting.Subscribe(CheckConnectingStatus)
                    .AddTo(_disposable);

                client.ConnectionStatus.Subscribe(CheckConnectionStatus).AddTo(_disposable);
            }

            void CheckConnectingStatus(bool connecting)
            {
                if (connecting)
                    popupsFactory.OpenPopup<ConnectionPopupView, string>("Connecting...");
                else
                    popupsFactory.ClosePopup<ConnectionPopupView>();
            }

            void CheckConnectionStatus(ConnectionStatus status)
            {
                if (string.IsNullOrEmpty(status.DisconnectCause))
                {
                    return;
                }

                Debug.Log($"Disconnected {status.DisconnectCause}");

                if (status.DisconnectCause == DisconnectCause.DisconnectByClientLogic.ToString())
                    return;

                popupsFactory
                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>((
                        status.DisconnectCause, "Main Menu", disconnectCommand));
            }

            void Disconnect(Unit obj)
            {
                if (sceneManager.CurrentScene == ActiveScenes.Game.ToString())
                {
                    destroyCommand.Execute().Forget();
                }
                else
                {
                    mainMenuBuilder.Build().Forget();
                }

                popupsFactory.ClosePopup<SimplePopupView>();
            }
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}