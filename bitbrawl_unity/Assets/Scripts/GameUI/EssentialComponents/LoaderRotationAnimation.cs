using DG.Tweening; // Test 6
using UnityEngine;

namespace GameUI.EssentialComponents
{
    public class LoaderRotationAnimation : MonoBehaviour
    {
        [SerializeField]
        private float _duration = 1f;

        [SerializeField]
        private float _angleStep = 360;

        [SerializeField]
        private float _delay;

        [SerializeField]
        private Ease _ease = Ease.Linear;

        private void Awake()
        {
            StartAnimation();
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        [ContextMenu(nameof(StartAnimation))]
        private void StartAnimation()
        {
            StopAnimation();
            transform
                .DOLocalRotate(new Vector3(0, 0, _angleStep), _duration, RotateMode.WorldAxisAdd)
                .SetDelay(_delay)
                .SetEase(_ease)
                .SetLoops(-1, LoopType.Incremental);
        }

        [ContextMenu(nameof(StopAnimation))]
        private void StopAnimation()
        {
            transform.DOKill(true);
        }
    }
}