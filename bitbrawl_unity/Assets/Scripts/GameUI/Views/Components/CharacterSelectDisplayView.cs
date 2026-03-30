using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using UniRx;
using GameUI.ViewModels.Components;

namespace GameUI.Views.Components
{
    public class CharacterSelectDisplayView : MonoBehaviour
    {
        /*[SerializeField]
        private GameObject _withIconBlock;

        [SerializeField]
        private GameObject _withOutIconBlock;

        [SerializeField] private TMPro.TextMeshProUGUI characterNameText;*/

        [SerializeField]
        private SkeletonGraphic _skeletonGraphic;


        public void SetSkeleton([CanBeNull] SkeletonDataAsset skeletonData)
        {
            /*if (characterNameText)
                characterNameText.text = skeletonData.name;*/

            var hasSkeleton = skeletonData != null;
            _skeletonGraphic.gameObject.SetActive(hasSkeleton);
            //Debug.Log("Set Skeleton " + hasSkeleton);
            if (hasSkeleton)
            {
                _skeletonGraphic.skeletonDataAsset = skeletonData;
                _skeletonGraphic.allowMultipleCanvasRenderers = true;
                _skeletonGraphic.AnimationState.SetAnimation(0, "idle", true);
                _skeletonGraphic.Initialize(true);
                //Spine.Unity.Editor.SpineEditorUtilities.ReloadSkeletonDataAssetAndComponent(_skeletonGraphic);
                _skeletonGraphic.AnimationState.SetAnimation(0, "idle", true);
                //Debug.Log("Skeleton name " + skeletonData.name);
            }

            /*_withIconBlock.SetActive(hasSkeleton);
            _withOutIconBlock.SetActive(!hasSkeleton);*/
            _skeletonGraphic.gameObject.SetActive(hasSkeleton);

            if (hasSkeleton)
            {
                if(skeletonData.name == "Khamzat_SkeletonData")
                {
                    this.transform.localScale = new Vector3(1, 1);
                    //this.transform.localScale = new Vector3(0.433f, 0.433f);
                }
                else
                {
                    this.transform.localScale = new Vector3(1, 1);
                }
            }
        }

        public void FlipIcon(bool isLeft)
        {
            var skeletonTranform = _skeletonGraphic.gameObject.GetComponent<RectTransform>().localScale.x;// -1; transform.eulerAngles = new Vector3(
            skeletonTranform = (isLeft) ? 1f : -1f;
            var rectTransform = GetComponent<RectTransform>();
            //Debug.Log("skel" + _skeletonGraphic.SkeletonData.Name);

            rectTransform.localScale = new Vector3((isLeft) ? rectTransform.localScale.x : -rectTransform.localScale.x, rectTransform.localScale.y);
           

            //rectTransform.localScale = new Vector3((isLeft) ? 1f : -1f, rectTransform.localScale.y);

            //_skeletonGraphic.transform.eulerAngles.x,
            //(isLeft) ? 180 : 0,
            // _skeletonGraphic.transform.eulerAngles.z
            //);
            //foreach (Transform child in _skeletonGraphic.transform)
            //{
            //    child.eulerAngles = new Vector3(
            //        child.eulerAngles.x,
            //        (isLeft) ? 0 : 180,
            //        child.eulerAngles.z
            //    );
            //}
        }
    }
}