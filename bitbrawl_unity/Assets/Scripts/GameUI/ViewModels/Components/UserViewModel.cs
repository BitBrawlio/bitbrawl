using System;
using UniRx;
using UnityEngine;

namespace GameUI.ViewModels.Components
{
    public class UserViewModel
    {
        private const string USERNAME = "Username";

        private readonly ReactiveProperty<string> _username =
            new(PlayerPrefs.GetString(USERNAME, $"Player[{Guid.NewGuid().ToString()[..8]}]"));

        private readonly ReactiveProperty<int> _score =
            new(PlayerPrefs.GetInt("Score", 0));

        private readonly ReactiveProperty<int> _rankNumber =
            new(PlayerPrefs.GetInt("RankNumber", 7363));
        
        public IReadOnlyReactiveProperty<string> Username => _username;
        public IReadOnlyReactiveProperty<int> Score => _score;
        public IReadOnlyReactiveProperty<int> RankNumber => _rankNumber;
        public IAsyncReactiveCommand<string> UpdateUsernameCommand { get; } = new AsyncReactiveCommand<string>();

        public UserViewModel()
        {
            UpdateUsernameCommand.Subscribe(newUsername =>
            {
                _username.Value = newUsername;

                PlayerPrefs.SetString(USERNAME, newUsername);

                return Observable.Empty<Unit>();
            });
        }
    }
}