using Photon.Deterministic;

namespace Quantum.Systems.SFX
{
    public class SFXPerformPlaySystem : SystemSignalsOnly, ISignalPerformSoundClip, ISignalPerformSoundClipPlayer
    {
        public void PerformSoundClip(Frame f, AssetRefSoundClip clipAsset, QBoolean playSynced)
        {
            var asset = f.FindAsset<SoundClip>(clipAsset.Id);

            var soundClip = f.Create();

            f.Add(soundClip, new PlaySoundClip
            {
                PlaySynced = playSynced,
                Asset = clipAsset
            });

            if (clipAsset != null)
            {
                AddPlayDelay(f, soundClip, asset.Delay);
            }
        }

        public void PerformSoundClipPlayer(Frame f, AssetRefSoundClip clipAsset, PlayerRef player)
        {
            var asset = f.FindAsset<SoundClip>(clipAsset.Id);

            var soundClip = f.Create();

            f.Add(soundClip, new PlaySoundClipPlayer
            {
                Asset = clipAsset,
                Player = player
            });

            if (clipAsset != null) {
                AddPlayDelay(f, soundClip, asset.Delay);
            }
        }

        private void AddPlayDelay(Frame f, EntityRef clipEntity, FP delay)
        {
            f.Add(clipEntity, new ClipPlayDelay
            {
                Value = delay
            });
        }
    }
}