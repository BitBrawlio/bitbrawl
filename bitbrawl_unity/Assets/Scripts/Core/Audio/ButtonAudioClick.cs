using Core.Audio;
using UnityEngine;
using UnityEngine.UI;

public class ButtonAudioClick : MonoBehaviour
{
    [SerializeField] 
    private AudioClip _audioClip;

    [SerializeField]
    private Button _button;
    
    void Start()
    {
        // if (_button == null)
        //     _button = GetComponent<Button>();
        //
        // _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        //AudioManager.Instance.PlayClick(_audioClip);
    }
}
