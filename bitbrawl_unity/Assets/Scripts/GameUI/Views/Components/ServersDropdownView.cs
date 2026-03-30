using System;
using System.Linq;
using GameUI.Base;
using GameUI.ViewModels.Components;
using TMPro;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace GameUI.Views.Components
{
    public class ServersDropdownView : MonoView<RegionsViewModel>
    {
        [SerializeField]
        private TMP_Dropdown _dropdown;
        
        [SerializeField] 
        private SoundClipAsset _buttonClick;

        public Action OnDropdownClick;
        protected override void OnBind(CompositeDisposable disposables)
        {
            _dropdown.ClearOptions();

            var regions = ViewModel.RegionsList;
            var options = regions.Select(r => r.Name).ToList();

            _dropdown.AddOptions(options);
            _dropdown.value = options.IndexOf(ViewModel.SelectedRegion.Value.Name);
            _dropdown.onValueChanged.AddListener(index =>
            {
                OnDropdownClick?.Invoke();
                var region = regions[index];
                ViewModel.SelectedRegion.Value = region;
            });
            
            _dropdown.OnPointerClickAsObservable().Subscribe((data =>
            {
                AudioManager.Play(_buttonClick);
            })).AddTo(disposables);
        }
    }
}