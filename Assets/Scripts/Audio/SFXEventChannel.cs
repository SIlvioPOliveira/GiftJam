using UnityEngine;
using System;

[CreateAssetMenu(menuName = "Channels/SFXChannel")]
public class SFXEventChannel : ScriptableObject
{
    public event Action<SimpleSFXEvent> OnSFXRequested;
    public event Action<SimpleSFXEvent> OnSFXStopRequested;
    public void RaiseEvent(SimpleSFXEvent sfxEvent)
    {
        OnSFXRequested?.Invoke(sfxEvent);
    }
    public void StopSound(SimpleSFXEvent sfx)
    {
        OnSFXStopRequested?.Invoke(sfx);
    }
}
