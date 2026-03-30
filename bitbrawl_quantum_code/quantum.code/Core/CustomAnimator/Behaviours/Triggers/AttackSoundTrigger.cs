using System;
using Photon.Deterministic;
using Quantum.Collections;
using Quantum.Systems.Logger;

namespace Quantum
{
    [Serializable]
    public class AttackSoundTrigger : PlayerAnimatorBehaviour
    {
        public AssetRefSoundClip[] SoundClips;

        public override unsafe void OnEnter(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            frame.Add(fighterRef, new AttackSoundClips
            {
                SoundClips = frame.AllocateList<AssetRefSoundClip>()
            });
        }

        public override unsafe bool OnUpdate(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            if (SoundClips.Length == 0 || SoundClips == null)
            {
                frame.LogWarning($"Check asset for anim {CustomAnimator.GetCurrentState(frame, animator).name}");
            }

            if (!frame.Unsafe.TryGetPointer<AttackSoundClips>(fighterRef, out var soundClips))
            {
                return true;
            }

            var asset = GetAssetByTime(frame, animator->time, soundClips->SoundClips);

            if (asset != null)
            {
                if (IsPlayer(frame, fighterRef))
                {
                    var triggeredList = frame.ResolveList(soundClips->SoundClips);

                    var sfxEntity = frame.Create();

                    frame.Add(sfxEntity, new PlaySoundClipPlayer
                    {
                        Asset = asset,
                        Player = GetFighter(frame, fighterRef)->Player
                    });

                    frame.Signals.PlaySFX(sfxEntity);

                    triggeredList.Add(asset);
                }
            }
            else
            {
                return true;
            }

            return false;
        }

        public override unsafe void OnExit(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            if (frame.TryGet(fighterRef, out AttackSoundClips attackSoundClips))
            {
                frame.Remove<AttackSoundClips>(fighterRef);
            }

            frame.Events.OnStopAllSoundClipsPlayer(GetFighter(frame, fighterRef)->Player);
        }

        private AssetRefSoundClip GetAssetByTime(Frame f, FP time, QListPtr<AssetRefSoundClip> prefabs)
        {
            foreach (var assetRefPrefabContainer in SoundClips)
            {
                var list = f.ResolveList(prefabs);

                if (list.IndexOf(assetRefPrefabContainer) >= 0)
                {
                    continue;
                }

                var asset = f.FindAsset<SoundClip>(assetRefPrefabContainer.Id);

                if (time >= asset.Delay)
                {
                    return assetRefPrefabContainer;
                }
            }

            return null;
        }
    }
}