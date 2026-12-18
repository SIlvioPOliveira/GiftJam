using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MusicVolumeChannel", menuName = "Channels/MusicVolumeChannel")]
public class MusicVolumeChannel : ScriptableObject
{
    public Action<float> OnMusicVolumeChanged;

    public void RaiseMusicVolumeChanged(float volume)
    {
        OnMusicVolumeChanged?.Invoke(volume);
    }
}
