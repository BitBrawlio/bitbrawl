using GameUI.Base;
using GameUI.ViewModels.Components;
using Spine;
using Spine.Unity;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Components
{
    public class CharacterDisplayView : MonoView<CharacterDisplayViewModel>
    {
        [SerializeField]
        private SkeletonGraphic _skeletonGraphic;

        [HideInInspector]
        public EndgameCharacterPreview characterPreview;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.SkeletonData.Subscribe(data =>
            {
                if (_skeletonGraphic != null)
                {
                    _skeletonGraphic.skeletonDataAsset = data;
                    _skeletonGraphic.allowMultipleCanvasRenderers = true;

                    if (data.name == "Khamzat_SkeletonData")
                    {
                        _skeletonGraphic.gameObject.transform.localScale = new Vector3(1, 1);
                        //_skeletonGraphic.gameObject.transform.localScale = new Vector3(0.433f, 0.433f);
                    }
                    else
                    {
                        _skeletonGraphic.gameObject.transform.localScale = new Vector3(1,1);
                    }
                }
            });

            if(ViewModel.teamData.Value > 0)
            {
                _skeletonGraphic.gameObject.transform.localScale = new Vector3(-1, 1,1);
            }

            ViewModel.IsPlayerWin.Subscribe(value =>
            {
                var animationState = value ? CharacterDisplayViewModel.WIN_STATE : CharacterDisplayViewModel.DEFEAT_STATE;
                var animationLoopState = value ? CharacterDisplayViewModel.WIN_STATE_LOOP : CharacterDisplayViewModel.DEFEAT_STATE_LOOP;

                if (_skeletonGraphic != null)
                {
                    _skeletonGraphic.AnimationState.AddAnimation(0, animationState, false, 0);
                    try
                    {
                        _skeletonGraphic.AnimationState.AddAnimation(0, animationLoopState, true, 0);
                    }
                    catch
                    {
                        Debug.Log("This animator have no Loop");
                    }
                }
            });

            characterPreview.InstantiateEndGame(ViewModel.IsPlayerWin.Value);
        }
    }
}