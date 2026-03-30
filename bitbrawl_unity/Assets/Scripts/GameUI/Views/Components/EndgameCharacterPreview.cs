using GameUI.Base;
using GameUI.ViewModels.Components;
using Spine.Unity;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Components
{
    public class EndgameCharacterPreview : MonoBehaviour
    {
        public RectTransform objectParent;
        public CharacterDisplayView characterDisplay;
        [SerializeField] private PlayerStatsBlockView _playerStatsBlockView;
        public PlayerStatsBlockView PlayerStatsBlockView { get { return _playerStatsBlockView; } set { _playerStatsBlockView = value; } }

        private void Awake()
        {
            characterDisplay.characterPreview = this;
        }

        public void InstantiateEndGame( bool isWin)
        {
            objectParent.anchoredPosition = new Vector3(objectParent.localPosition.x, (isWin) ? 30 : 0, objectParent.localPosition.z);
        }
    }
}
