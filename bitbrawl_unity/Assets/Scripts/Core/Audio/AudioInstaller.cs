using UnityEngine;
using Zenject;

namespace Core.Audio
{
    public class AudioInstaller : MonoInstaller
    {
        [SerializeField]
        private AudioManager _audioManager;
        [SerializeField]
        private AudioHandler _audioHandler;

        public override void InstallBindings()
        {
            Container.BindMemoryPool<AudioHandler, AudioHandler.Pool>().WithInitialSize(10).FromComponentInNewPrefab(_audioHandler);
            Container.BindInterfacesAndSelfTo<IAudioManager>().FromComponentInNewPrefab(_audioManager).AsSingle();
            Container.BindInterfacesTo<PlaybackAudioClipsWrapper>().FromNew().AsSingle();
        }
    }
}