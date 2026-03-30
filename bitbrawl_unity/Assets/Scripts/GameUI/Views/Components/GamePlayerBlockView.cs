using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Components;
using MoreMountains.Tools;
using TMPro;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Components
{
  public class GamePlayerBlockView : MonoView<GamePlayerViewModel>
  {
    [SerializeField]
    private VisibleToggleState _visibleToggle;

    [SerializeField]
    private TMP_Text _usernameLabel;

    [SerializeField]
    private CharacterAvatarView _avatarView;

    [SerializeField]
    private TMP_Text _healthText;
    [SerializeField]
    private TMP_Text _healthShadowText;

    [SerializeField]
    private ValueBar _dashCooldownBar;
    [SerializeField]
    private ValueBar _dashCooldownBase;

    [SerializeField]
    private ValueBar _specialAttackCooldownBar;
    [SerializeField]
    private ValueBar _specialAttackCooldownBase;

    [SerializeField]
    GameObject[] heartList;

    protected override void OnBind(CompositeDisposable disposables)
    {
      ViewModel.CharacterInfo.Subscribe(info => _avatarView.SetIcon(info.IconSmall))
          .AddTo(disposables);
      
      ViewModel.CurrentHealth.CombineLatest(ViewModel.MaxHealth,
                                            (current, max) => current / (float)max)
          .Subscribe(value => {
            //_hpBar.UpdateValue(value);
            if (_healthText != null && _healthShadowText != null)
            {
              string formattedHealth = (value * 100) + "<size=30%>%";
              _healthText.text = formattedHealth;
              _healthShadowText.text = formattedHealth;
              float percentHealth = value * 100;
              if (percentHealth > 70)
              {
                _healthText.color = new Color32(255, 255, 255, 255);
              }
              else if (percentHealth <= 70 && percentHealth >= 30)
              {
                _healthText.color = new Color32(255, 213, 43, 255);
              }
              else
              {
                _healthText.color = new Color32(223, 32, 22, 255);
              }
            }
          })
          .AddTo(disposables);

      ViewModel.IsLoaded
          .Subscribe(_visibleToggle.SetState)
          .AddTo(disposables);

      ViewModel.CurrentCooldown.CombineLatest(ViewModel.CooldownDuration,
                                              (current, max) => Mathf.Approximately(max, current) ? 1f : Mathf.Clamp01(1f - current / max))
          .Subscribe(value => {
            _specialAttackCooldownBar.UpdateValue(value);
            if (_specialAttackCooldownBase != null)
            {
              _specialAttackCooldownBase.UpdateValue(value);
            }
          })
          .AddTo(disposables);

      if (_dashCooldownBar != null)
      {
        ViewModel.CurrentDashCooldown.CombineLatest(ViewModel.DashCooldownDuration,
                                                    (current, max) => Mathf.Approximately(max, current) ? 1f : Mathf.Clamp01(1f - current / max))
            .Subscribe(value => {
              _dashCooldownBar.UpdateValue(value);
              if (_dashCooldownBase != null)
              {
                _dashCooldownBase.UpdateValue(value);
              }
            })
            .AddTo(disposables);
      }

      ViewModel.Lives
          .Subscribe(lives => /*_liveCountText.text = lives.ToString()*/SetLives(lives))
          .AddTo(disposables);

      ViewModel.Name.Subscribe(username => _usernameLabel.SetText(username)).AddTo(disposables);

      _usernameLabel.color = Color.white;
    }

    void SetLives(int lives)
    {
      for (var i = 0; i < heartList.Length; i++)
      {
        heartList[i].SetActive(lives > 0);
        lives--;
      }
    }
  }
}