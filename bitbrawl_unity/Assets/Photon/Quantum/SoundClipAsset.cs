using UnityEngine;
using UnityEngine.Audio;

public partial class SoundClipAsset
{
    public AudioClip Clip;
    public AudioMixerGroup Group;
    public bool Loop;
    public bool RepeatTimes;
    public string[] Tags;
    public string[] InterruptGroups;
}