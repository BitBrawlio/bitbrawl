using Photon.Deterministic;
using Quantum;
using UnityEngine;

namespace Core.Audio
{
    public interface IAudioManager
    {
        public float SFXVolume { get; set; }
        public float BGMVolume { get; set; }

        void Play(SoundClipAsset asset);
        void Play(SoundClipAsset asset, PlayerRef entity);
        bool IsAudioPlaying(SoundClipAsset asset);
        
        public void Stop(SoundClipAsset asset);
        public void StopAllForPlayer(PlayerRef entity);
        public void StopAll();
        

        public void SetSFXVolume(float value);
        public void SetBGMVolume(float value);

    }
}