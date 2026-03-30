using System;
using Core.Network.Interface;
using Gameplay.Game.Mediator;
using Gameplay.ScriptableObjects;
using Photon.Deterministic;
using Quantum;
using UniRx;
using UnityEngine;

namespace GameUI.ViewModels.Components
{
    public class GamePlayerViewModel : IDisposable
    {
        public IReadOnlyReactiveProperty<PlayerRef> PlayerRef { get; }
        public IReadOnlyReactiveProperty<bool> IsBot { get; }
        public IReadOnlyReactiveProperty<bool> IsLoaded { get; }
        public IReadOnlyReactiveProperty<string> Name { get; }
        public IReadOnlyReactiveProperty<int> Lives { get; }
        public IReadOnlyReactiveProperty<int> CurrentHealth { get; }
        public IReadOnlyReactiveProperty<int> MaxHealth { get; }
        public IReadOnlyReactiveProperty<float> CooldownDuration { get; }
        public IReadOnlyReactiveProperty<float> CurrentCooldown { get; }
        public IReadOnlyReactiveProperty<float> DashCooldownDuration { get; }
        public IReadOnlyReactiveProperty<float> CurrentDashCooldown { get; }
        public IReadOnlyReactiveProperty<int> playerTeam { get; }

        public IReadOnlyReactiveProperty<Vector2> PositionInViewport { get; }
        public IReadOnlyReactiveProperty<CharacterContainer> CharacterInfo { get; }
        
        private readonly CompositeDisposable _disposables = new();

        public GamePlayerViewModel
        (
            PlayerGameData playerData,
            IMatchmaker matchmaker, ICharactersRepository charactersRepository
        )
        {
            Camera camera = null;

            var isLoaded = new ReactiveProperty<bool>(true).AddTo(_disposables);
            var maxSpecialAttackCooldown = new ReactiveProperty<float>().AddTo(_disposables);
            var currentSpecialAttackCooldown = new ReactiveProperty<float>().AddTo(_disposables);
            var maxDashCooldown = new ReactiveProperty<float>().AddTo(_disposables);
            var currentDashCooldown = new ReactiveProperty<float>().AddTo(_disposables);
            var characterInfo = new ReactiveProperty<CharacterContainer>().AddTo(_disposables);

            if (playerData.IsBot.Value)
            {
                Name = new ReactiveProperty<string>(BotNameData.instance.GetRandomName(playerData.PlayerRef.Value));
            }
            else
            {
                Name = new ReactiveProperty<string>(matchmaker.GetHashedPlayer(playerData.PlayerRef.Value).NickName);
            }

            PlayerRef = playerData.PlayerRef;
            IsBot = playerData.IsBot;
            IsLoaded = isLoaded;
            Lives = playerData.CurLives;
            CurrentHealth = playerData.CurHealth;
            MaxHealth = playerData.MaxHealth;
            playerTeam = playerData.playerTeam;
            CooldownDuration = maxSpecialAttackCooldown;
            CurrentCooldown = currentSpecialAttackCooldown;
            DashCooldownDuration = maxDashCooldown;
            CurrentDashCooldown = currentDashCooldown;
            CharacterInfo = characterInfo;

            PositionInViewport = playerData.CurPosition
                .Select(position =>
                {
                    if (camera == null)
                    {
                        camera = Camera.main;
                    }

                    var viewportPosition = camera!.WorldToViewportPoint(position.ToUnityVector2());

                    return
                        (Vector2) viewportPosition;
                })
                .ToReadOnlyReactiveProperty();

            playerData.MaxSpecialAtkCooldown.Subscribe(GetMaxCd);
            playerData.CurSpecialAtkCooldown.Subscribe(GetCurCd);

            characterInfo.Value =
                charactersRepository.GetCharacterByName(playerData.SelectedCharacterType.Value.ToString());

            void GetMaxCd(FP value)
            {
                maxSpecialAttackCooldown.Value = value.AsFloat;
            }

            void GetCurCd(FP value)
            {
                currentSpecialAttackCooldown.Value = value.AsFloat;
            }

            playerData.MaxDashCooldown.Subscribe(GetMaxDashCd);
            playerData.CurDashCooldown.Subscribe(GetCurDashCd);

            void GetMaxDashCd(FP value)
            {
                maxDashCooldown.Value = value.AsFloat;
            }

            void GetCurDashCd(FP value)
            {
                currentDashCooldown.Value = value.AsFloat;
            }
        }

        public void Dispose()
        {
            _disposables?.Dispose();
        }
    }
}