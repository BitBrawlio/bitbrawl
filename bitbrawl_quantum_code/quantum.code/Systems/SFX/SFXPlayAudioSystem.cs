namespace Quantum.Systems.SFX
{
    public class SFXPlayAudioSystem : SystemSignalsOnly, ISignalPlaySFX
    {
        public void PlaySFX(Frame f, EntityRef entity)
        {
            if (f.TryGet(entity, out PlaySoundClip playSoundClip))
            {
                if (playSoundClip.PlaySynced)
                {
                    f.Events.OnPlaybackSoundClipSync(playSoundClip.Asset);
                }
                else
                {
                    f.Events.OnPlaybackSoundClip(playSoundClip.Asset);
                }

                f.Destroy(entity);
            }

            if (f.TryGet(entity, out PlaySoundClipPlayer playSoundClipPlayer))
            {
                f.Events.OnPlaybackSoundClipPlayer(playSoundClipPlayer.Asset, playSoundClipPlayer.Player);

                f.Destroy(entity);
            }
        }
    }
}