using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using Quantum;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace Core.Audio
{
    public class AudioHandler : MonoBehaviour
    {
        private AudioSource _source;
        private CancellationToken _token;

        public bool Loop
        {
            get { return _source.loop; }
            set { _source.loop = value; }
        }

        public int Repeat { get; set; }

        public AudioSource Source
        {
            get { return _source; }
        }

        public AudioMixerGroup Group { get; set; }

        public PlayerRef Player;

        [Inject]
        public void Construct()
        {
            _source = GetComponent<AudioSource>();
        }

        public async UniTask Play(AudioClip clip, CancellationToken cancellationToken)
        {
            _source.clip = clip;
            _token = cancellationToken;
            _source.outputAudioMixerGroup = Group;

            var tasks = new List<UniTask>();

            if (!Loop)
            {
                tasks.Add(StartPlay());
            }
            else
            {
                tasks.Add(StartPlayLoop());
            }

            try
            {
                await UniTask.WhenAll(tasks).AttachExternalCancellation(cancellationToken);
            }
            catch (OperationCanceledException e)
            {
                Clear();
            }
        }

        private async UniTask StartPlay()
        {
            _source.Play();
            var fullDelay = (_source.clip != null ? _source.clip.length : 0.0f);
            await UniTask.Delay(TimeSpan.FromSeconds(fullDelay), cancellationToken: _token);
            Clear();
        }

        private async UniTask StartPlayLoop()
        {
            _source.Play();
            await UniTask.Delay(TimeSpan.FromSeconds(999), cancellationToken: _token);
            Clear();
        }

        private void Clear()
        {
            _source.Stop();
            Repeat = 0;
            Group = default;
            _source.loop = false;
            _source.clip = null;
            _source.outputAudioMixerGroup = default;
        }

        public class Pool : MemoryPool<AudioHandler>
        {
        }
    }
}