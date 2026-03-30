using UnityEngine;

namespace Spine.Unity
{
    [RequireComponent(typeof(Animator))]
    [HelpURL("http://esotericsoftware.com/spine-unity#SkeletonMecanim-Component")]
    public class QuantumSkeletonMecanim : SkeletonRenderer, ISkeletonAnimation
    {
        [SerializeField] protected QuantumTranslatorPlayables translator;
        public QuantumTranslatorPlayables Translator => translator;
        private bool wasUpdatedAfterInit = true;

        #region Bone Callbacks (ISkeletonAnimation)

        protected event UpdateBonesDelegate _BeforeApply;
        protected event UpdateBonesDelegate _UpdateLocal;
        protected event UpdateBonesDelegate _UpdateWorld;
        protected event UpdateBonesDelegate _UpdateComplete;

        public event UpdateBonesDelegate UpdateLocal
        {
            add => _UpdateLocal += value;
            remove => _UpdateLocal -= value;
        }

        public event UpdateBonesDelegate UpdateWorld
        {
            add => _UpdateWorld += value;
            remove => _UpdateWorld -= value;
        }

        public event UpdateBonesDelegate UpdateComplete
        {
            add => _UpdateComplete += value;
            remove => _UpdateComplete -= value;
        }

        #endregion

        public override void Initialize(bool overwrite, bool quiet = false)
        {
            if (valid && !overwrite)
                return;
#if UNITY_EDITOR
            if (BuildUtilities.IsInSkeletonAssetBuildPreProcessing)
                return;
#endif
            base.Initialize(overwrite, quiet);

            if (!valid)
                return;

            if (translator == null) translator = new QuantumTranslatorPlayables();
            translator.Initialize(GetComponent<Animator>(), skeletonDataAsset);
            wasUpdatedAfterInit = false;
        }

        public void Update()
        {
            if (!valid) return;

            wasUpdatedAfterInit = true;
            // animation status is kept by Mecanim Animator component
            if (updateMode <= UpdateMode.OnlyAnimationStatus)
                return;

            ApplyAnimation();
        }

        public bool ResetAnimation(AnimationClip clip)
        {
            return translator.ResetAnimation(skeleton, clip);
        }

        public bool ApplyAnimation(AnimationClip clip, float normalizedTime, float weight,
            MixBlend layerBlendMode)
        {
            return translator.ApplyAnimation(skeleton, clip, normalizedTime, weight, layerBlendMode);
        }

        protected void ApplyAnimation()
        {
            _BeforeApply?.Invoke(this);

#if UNITY_EDITOR
            var translatorAnimator = translator.Animator;
            if (translatorAnimator != null && !translatorAnimator.isInitialized)
                translatorAnimator.Rebind();

            if (!Application.isPlaying)
                if (translatorAnimator != null && translatorAnimator.isInitialized &&
                    translatorAnimator.isActiveAndEnabled && translatorAnimator.runtimeAnimatorController != null)
                    translatorAnimator.Rebind();
#endif
            {
                _UpdateLocal?.Invoke(this);
                skeleton.UpdateWorldTransform();

                if (_UpdateWorld != null)
                {
                    _UpdateWorld(this);
                    skeleton.UpdateWorldTransform();
                }

                _UpdateComplete?.Invoke(this);
            }
        }

        public override void LateUpdate()
        {
            if (!wasUpdatedAfterInit)
                Update();

            base.LateUpdate();
        }

        public override void OnBecameVisible()
        {
            var previousUpdateMode = updateMode;
            updateMode = UpdateMode.FullUpdate;

            // OnBecameVisible is called after LateUpdate()
            if (previousUpdateMode != UpdateMode.FullUpdate &&
                previousUpdateMode != UpdateMode.EverythingExceptMesh)
                Update();
            if (previousUpdateMode != UpdateMode.FullUpdate)
                LateUpdate();
        }
    }
}