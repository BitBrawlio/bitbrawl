using System;
using GameUI.Base;
using GameUI.ViewModels.Components;
using TMPro;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Components
{
    public class PlayerStatsDisplayView : MonoView<PlayerStatsViewModel>
    {
        [SerializeField]
        private TMP_Text _usernameLabel;

        [SerializeField]
        private TMP_Text _damageDealtLabel;

        [SerializeField]
        private TMP_Text _damageTakenLabel;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Stats.Subscribe(stats =>
            {
                _damageDealtLabel.SetText(stats.DealtDamage.ToString());
                _damageTakenLabel.SetText(stats.ReceivedDamage.ToString());
            }).AddTo(disposables);

            //todo
            try
            {
                ViewModel.PlayerName.Subscribe(value => _usernameLabel.text = value);
            }
            catch (Exception)
            {
                Debug.LogWarning("need to fix ");
            }
        }
    }
}