using System;
using GameUI.Base;
using GameUI.Views.Components;
using JoshH.UI;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.ViewModels.Components
{
    public class SelectedCharacterBorderController : MonoBehaviour
    {
        [SerializeField]
        private float _fillAlpha;

        [SerializeField]
        private Image _selectedByPlayerFill;

        [SerializeField]
        private UIGradient _fillGradient;

        [SerializeField]
        private Gradient[] _multipleSelectedColor;

        [SerializeField]
        private Image _borderImage;

        [SerializeField]
        private ToggleBase _borderAnimation;

        [SerializeField]
        private UIGradient _borderGradient;

        [SerializeField] private Image maskImage;
        [SerializeField] private Image iconImage;


        [SerializeField] private GameObject playerOneSelectedLeft;
        [SerializeField] private GameObject playerOneSelectedRight;
        [SerializeField] private GameObject playerTwoSelectedLeft;
        [SerializeField] private GameObject playerTwoSelectedRight;


        private Color _darkShade;

        private int _selectionIndex;

        private void Start()
        {
            _darkShade = maskImage.color;
        }

        public void TurnOffSelectionFill()
        {
            if(_selectionIndex == 0)
            {
                    playerTwoSelectedLeft.SetActive(false);
                    playerTwoSelectedRight.SetActive(false);
            }
            else
            {
                    playerOneSelectedLeft.SetActive(false);
                    playerOneSelectedRight.SetActive(false);
            }
        }

        public void SelectCharacter(int selectedAmount, Color color)
        {
            maskImage.color = Color.white;
            iconImage.color = Color.white;

            var buttons = transform.parent.parent.parent;

            foreach (Transform item in buttons)
            {
                item.GetComponent<RoomCharacterButton>().SelectedCharacterBorderController.TurnOffSelectionFill();
            }
            
            // _selectedByPlayerFill.enabled = true;

            // _selectedByPlayerFill.color = new Color(color.r, color.g, color.b, _fillAlpha / 255f);

            // _borderAnimation.gameObject.SetActive(true);
            //
            // _borderImage.color = color;
            //
            // _borderAnimation.SetState(true);
            _selectionIndex = selectedAmount;

            if (selectedAmount == 1)
            {
                // _fillGradient.enabled = true;
                // _borderGradient.enabled = true;

                if (selectedAmount - 2 >= _multipleSelectedColor.Length)
                {
                    return;
                }

                // var linearGradient = _multipleSelectedColor[selectedAmount - 2];
                //
                // _fillGradient.LinearGradient = linearGradient;
                // _borderGradient.LinearGradient = linearGradient;
                
                 if(transform.parent.parent.GetSiblingIndex() < 3)
                 {
                     playerTwoSelectedLeft.SetActive(true);
                 }
                 else
                 {
                     playerTwoSelectedRight.SetActive(true);
                 }
            }
            else
            {
                // _fillGradient.enabled = false;
                // _borderGradient.enabled = false;
                
                if(transform.parent.parent.GetSiblingIndex() < 3)
                {
                    playerOneSelectedLeft.SetActive(true);
                }
                else
                {
                    playerOneSelectedRight.SetActive(true);
                }
            }
        }

        public void Deselect()
        {
            maskImage.color = _darkShade;
            iconImage.color = _darkShade;
            
            // _selectedByPlayerFill.enabled = false;
            // _borderAnimation.SetState(false);
            // _borderAnimation.gameObject.SetActive(false);

            playerOneSelectedLeft.SetActive(false);
            playerOneSelectedRight.SetActive(false);
            playerTwoSelectedLeft.SetActive(false);
            playerTwoSelectedRight.SetActive(false);
        }
    }
}