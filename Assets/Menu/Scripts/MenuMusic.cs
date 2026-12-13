using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    [SerializeField] private AudioClip firstTheme;
    [SerializeField] private AudioClip secondTheme;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource musicSource;
    private AudioClip[] themes;
    private int currentTheme;
    private bool started;

    private void Start()
    {
        if (firstTheme == null || secondTheme == null)
        {
            Debug.LogError("MenuMusic: configure as duas músicas do menu.", this);
            return;
        }

        themes = new[] { firstTheme, secondTheme };
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = false;
        musicSource.spatialBlend = 0f;
        musicSource.volume = volume;
        currentTheme = Random.Range(0, themes.Length);
        PlayCurrentTheme();
        started = true;
    }

    private void Update()
    {
        if (!started || musicSource.isPlaying || AudioListener.pause) return;
        currentTheme = 1 - currentTheme;
        PlayCurrentTheme();
    }

    private void PlayCurrentTheme()
    {
        musicSource.clip = themes[currentTheme];
        musicSource.Play();
    }
}
