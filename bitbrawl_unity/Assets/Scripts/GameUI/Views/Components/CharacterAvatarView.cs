using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Components
{
    public class CharacterAvatarView : MonoBehaviour
    {
        [SerializeField]
        private Image _iconImage;

        [SerializeField]
        private GameObject _withIconBlock;

        [SerializeField] private TMPro.TextMeshProUGUI characterNameText;

        public void SetIcon([CanBeNull] Sprite icon)
        {
            _iconImage.sprite = icon;
            if(characterNameText)
                characterNameText.text = icon.name;
            
            var hasIcon = icon != null;

            _withIconBlock.SetActive(hasIcon);
            _iconImage.gameObject.SetActive(hasIcon);
        }

        public void FlipIcon(bool isLeft)
        {
            _iconImage.transform.eulerAngles = new Vector3(
                _iconImage.transform.eulerAngles.x,
                (isLeft)? 180 : 0,
                _iconImage.transform.eulerAngles.z
            );
            foreach (Transform child in _iconImage.transform)
            {
                child.eulerAngles = new Vector3(
                    child.eulerAngles.x,
                    (isLeft) ? 0 : 180,
                    child.eulerAngles.z
                );
            }
            
        }
    }
}