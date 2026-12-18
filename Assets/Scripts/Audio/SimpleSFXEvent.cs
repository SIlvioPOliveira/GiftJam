using UnityEngine;

[CreateAssetMenu(fileName = "NewSFXEvent", menuName = "Audio/Simple SFX Event")] 
public class SimpleSFXEvent : ScriptableObject 
{ 
    public AudioClip[] clips; 
    public Vector2 pitchRange = new Vector2(0.8f, 1.2f); 
    [Range(0, 1)] public float volume = 1f;
    public bool loop = false;
    public void Play(AudioSource source) 
    {
        source.loop = loop;
        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.clip = clips[Random.Range(0, clips.Length)];
        source.volume = volume;
        source.Play();
    }
}