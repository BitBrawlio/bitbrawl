using System;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Quantum;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace Core.Audio
{
    public class AudioManager : MonoBehaviour, IAudioManager
    {
        struct Data
        {
            public CancellationTokenSource tokenSource;
            public AudioHandler handler;
        }

        private AudioHandler.Pool _audioPool;

        [SerializeField]
        private AudioMixerGroup _masterGroup;


        private Dictionary<(PlayerRef playerRef, SoundClipAsset soundClipAsset), HashSet<Data>> _playingAudioDict = new();

        private float _sfxVolume = 0.5f;
        private float _bgmVolume = 0.5f;

        private float _maxDecibel = 10f;
        private float _minDecibel = -30f;

        public float SFXVolume
        {
            get { return _sfxVolume; }
            set { SetSFXVolume(value); }
        }

        public float BGMVolume
        {
            get { return _bgmVolume; }
            set { SetBGMVolume(value); }
        }

        [Inject]
        public void Construct(AudioHandler.Pool audioPool)
        {
            Debug.Log("CONSTRUCT AUDIO MANAGER");
            _audioPool = audioPool;

            //_masterGroup.audioMixer.GetFloat("SFXVolume", out float sfxVol);

            //Debug.Log($"SFX : {sfxVol} BGM : {bgmVol} ");
        }

        private void Start()
        {

            _masterGroup.audioMixer.GetFloat("SFXVolume", out float sfxVol);
            SFXVolume = DecibelToFloatValue(sfxVol);
            _masterGroup.audioMixer.GetFloat("BGMVolume", out float bgmVol);
            BGMVolume = DecibelToFloatValue(bgmVol);
        }


        public void StopAll()
        {
            try
            {
                foreach (var handler in _playingAudioDict)
                {
                    foreach (var data in handler.Value.ToList())
                    {
                        data.tokenSource.Cancel();
                        if (!_audioPool.InactiveItems.Contains(data.handler))
                            _audioPool.Despawn(data.handler);
                    }
                }

                _playingAudioDict.Clear();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }

        }


        public void Play(SoundClipAsset assetData, PlayerRef player)
        {
            if (assetData == null)
            {
                Debug.LogWarning("Sound for this event is not set");
                return;
            }

            var source = _audioPool.Spawn();
            var tokenSource = new CancellationTokenSource();
            var data = new Data() { handler = source, tokenSource = tokenSource };

            var key = (player, assetData);

            if (_playingAudioDict.ContainsKey(key))
            {
                _playingAudioDict[key].Add(data);

            }
            else
            {
                _playingAudioDict.Add(key, new HashSet<Data> { data });
            }
            //Debug.Log($"{assetData.name} set count : {_playingAudioDict[key].Count}");
            source.Loop = assetData.Loop;
            source.Group = assetData.Group;
            source.Player = player;
            source.Play(assetData.Clip, data.tokenSource.Token).ContinueWith(() => {
                Stop(key, data);
            });
        }

        public void Play(SoundClipAsset assetData)
        {
            Play(assetData, PlayerRef.None);
        }

        public bool IsAudioPlaying(SoundClipAsset assetData)
        {
            var key = (PlayerRef.None, assetData);

            if (!_playingAudioDict.ContainsKey(key))
                return false;

            var hashSet = _playingAudioDict[key];

            return hashSet.Count > 0;

        }

        private void Stop((PlayerRef, SoundClipAsset) assetKey)
        {

            if (_playingAudioDict.TryGetValue(assetKey, out var hashSet))
            {
                foreach (var data in hashSet.ToList())
                {
                    data.tokenSource.Cancel();

                    //if (!_audioPool.InactiveItems.Contains(data.handler))
                    //{
                    //    _audioPool.Despawn(data.handler);
                    //}
                }

            }
        }

        private void Stop((PlayerRef, SoundClipAsset) assetKey, Data audioData)
        {
            //Debug.Log($" {assetKey.Item2.name} ");

            if (_playingAudioDict.TryGetValue(assetKey, out var hashSet))
            {
                if (hashSet.TryGetValue(audioData, out var data))
                {
                    data.tokenSource.Cancel();                    
                    
                    if (!_audioPool.InactiveItems.Contains(data.handler))
                    {
                        _audioPool.Despawn(data.handler);
                    }

                    hashSet.Remove(data);
                }
            }
        }

        public void StopAllForPlayer(PlayerRef entity)
        {
            var playerAudios = _playingAudioDict.Where(entry => entry.Key.playerRef == entity);

            foreach (var audioDict in playerAudios)
            {
                foreach (var data in audioDict.Value.ToList())
                {
                    data.tokenSource.Cancel();
                    //if (!_audioPool.InactiveItems.Contains(data.handler))
                    //{
                    //    _audioPool.Despawn(data.handler);
                    //}
                }
            }

        }

        private float FloatValueToDecibel(float value)
        {
            return Mathf.Lerp(_minDecibel, _maxDecibel, value);
        }

        private float DecibelToFloatValue(float db)
        {
            return Mathf.InverseLerp(_minDecibel, _maxDecibel, db);
        }


        public void SetSFXVolume(float value)
        {
            _sfxVolume = value;
            Debug.Log($"SFXVolume : {_sfxVolume}");

            _masterGroup.audioMixer.SetFloat("SFXVolume", FloatValueToDecibel(_sfxVolume));
        }

        public void SetBGMVolume(float value)
        {
            _bgmVolume = value;
            _masterGroup.audioMixer.SetFloat("BGMVolume", FloatValueToDecibel(_bgmVolume));
        }

        public void Stop(SoundClipAsset asset)
        {
            Debug.Log($"Stop {asset.name}");
            Stop((PlayerRef.None, asset));
        }
    }
}