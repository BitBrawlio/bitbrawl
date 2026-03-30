using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Components;
using Quantum;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;
using Button = UnityEngine.UI.Button;

namespace GameUI.Views.Components
{
    public class RoomCharacterButton : MonoView<RoomCharacterButtonViewModel>
    {
        [SerializeField]
        private Image _iconImage;

        [SerializeField]
        private Button _button;

        [SerializeField]
        private ButtonHoverToggleBehaviour _hoverState;

        [SerializeField]
        private SelectedCharacterBorderController _selectedCharacterBorderController;

        public Button Button => _button;
        public SelectedCharacterBorderController SelectedCharacterBorderController => _selectedCharacterBorderController;

        public RoomCharacterButtonViewModel ButtonViewModel => ViewModel;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.CharacterContainer.WhereNotNull().Subscribe(value => _iconImage.sprite = value.IconSmall)
                .AddTo(disposables);
            ViewModel.ActivePlayers.ObserveAdd().Subscribe(OnPlayersAdded).AddTo(disposables);
            ViewModel.ActivePlayers.ObserveRemove().Subscribe(OnPlayerRemoved).AddTo(disposables);
            ViewModel.ActivePlayers.ObserveReplace().Subscribe(OnPlayerReplaced).AddTo(disposables);
        }

        private void OnPlayerReplaced(DictionaryReplaceEvent<PlayerRef, Color> obj)
        {
            var indexedDictionary = ViewModel.ActivePlayers.Indexed();
            var index = 0;

            foreach (var valueTuple in indexedDictionary)
            {
                if (valueTuple.item.Key == obj.Key)
                {
                    break;
                }
                index++;
            }
            _selectedCharacterBorderController.SelectCharacter(obj.Key, obj.NewValue);
        }

        private void OnPlayersAdded(DictionaryAddEvent<PlayerRef, Color> obj)
        {
            _selectedCharacterBorderController.SelectCharacter(obj.Key, obj.Value);
            
            if (ViewModel.ActivePlayers.Count == 1)
            {
                _hoverState.SetForceHover(true);
            }
        }

        private void OnPlayerRemoved(DictionaryRemoveEvent<PlayerRef, Color> obj)
        {
            if (ViewModel.ActivePlayers.Count == 0)
            {
                _hoverState.SetForceHover(false);
                _selectedCharacterBorderController.Deselect();
            }
        }
    }
}