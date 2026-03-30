using System;
using Quantum;
using UnityEngine;
using Zenject;

namespace Core.Audio
{
    public class PlaybackAudioClipsWrapper : IInitializable, IDisposable
    {
        private IAudioManager _audio;

        [Inject]
        public void Construct(IAudioManager audio)
        {
            _audio = audio;
        }

        public void Initialize()
        {
            QuantumEvent.Subscribe<EventOnPlaybackSoundClip>(this, OnPlaybackEventTriggered);
            QuantumEvent.Subscribe<EventOnStopSoundClip>(this, OnStopEventTriggered);
            QuantumEvent.Subscribe<EventOnPlaybackSoundClipSync>(this, OnPlaybackSyncEventTriggered);
            QuantumEvent.Subscribe<EventOnPlaybackSoundClipPlayer>(this, OnPlayPlayerEventTriggered);
            QuantumEvent.Subscribe<EventOnStopAllSoundClipsPlayer>(this, OnStopAllForPlayerEventTriggered);
        }

        public void Dispose()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        private void OnPlaybackSyncEventTriggered(EventOnPlaybackSoundClipSync callback)
        {
            if (TryLoadAsset(callback.Asset, out var asset))
                _audio.Play(asset);
        }

        private void OnPlaybackEventTriggered(EventOnPlaybackSoundClip callback)
        {
            if (TryLoadAsset(callback.Asset, out var asset))
                _audio.Play(asset);
        }

        private void OnStopEventTriggered(EventOnStopSoundClip callback)
        {
            if (TryLoadAsset(callback.Asset, out var asset))
                _audio.Stop(asset);
        }

        private void OnPlayPlayerEventTriggered(EventOnPlaybackSoundClipPlayer callback)
        {
            if (TryLoadAsset(callback.Asset, out var asset))
            {
                _audio.Play(asset, callback.Player);
            }
        }

        private void OnStopAllForPlayerEventTriggered(EventOnStopAllSoundClipsPlayer callback)
        {
            _audio.StopAllForPlayer(callback.Player);
        }

        private bool TryLoadAsset(AssetRefSoundClip assetRef, out SoundClipAsset outAsset)
        {
            outAsset = default;

            try
            {
                outAsset = UnityDB.FindAsset<SoundClipAsset>(assetRef.Id);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}