using Core.Audio;
using Cysharp.Threading.Tasks;
using Quantum;
using UnityEngine;
using Zenject;

public class MenuMusic : MonoBehaviour, IInitializable
{
    [SerializeField]
    private AudioSource _mainMenuSource;

    [SerializeField]
    private float _smoothValue;


    public static MenuMusic Instance;
    private IAudioManager _audioManager;

    void Start()
    {
        Debug.Log("ohoa");
        Instance = this;
        //_mainMenuSource.volume = _audioManager.BGMVolume;
        _mainMenuSource.Play();
        SmoothVolume(true).Forget();

        QuantumEvent.Subscribe<EventRoomStart>(this, OnRoomStart);
        QuantumEvent.Subscribe<EventRoomTimerExpired>(this, OnRoomEnd);
    }

    public void Initialize()
    {
        Debug.Log("init music");
    }

    [Inject]
    public void Construct(IAudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    public void StopAll()
    {
        _audioManager.StopAll();
    }

    public async void OnRoomStart(EventRoomStart callback)
    {
        //_mainMenuSource.volume = _audioManager.MusicVolume;
        _mainMenuSource.Play(); //Need to fix 12-14-23
        await SmoothVolume(true);
    }

    private async void OnRoomEnd(EventRoomTimerExpired callback)
    {
        await SmoothVolume(false);
        _mainMenuSource.Stop(); //Need to fix 12-14-23
    }

    private async UniTask SmoothVolume(bool active)
    {
        var endPoint = active ? 0.0f : _audioManager.BGMVolume;
        var value = active ? _smoothValue : -_smoothValue;

        while (!Mathf.Approximately(_mainMenuSource.volume, endPoint))
        {
            _mainMenuSource.volume += value * Time.deltaTime;
            await UniTask.Yield(PlayerLoopTiming.Update);
        }
    }
}