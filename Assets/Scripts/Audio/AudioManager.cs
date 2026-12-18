using UnityEngine;
using UnityEngine.Audio;
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource[] _SFXSource;
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private SFXEventChannel _sfxChannel;
    [SerializeField] private MusicEventChannel _musicChannel;
    [SerializeField] private AudioMixer _globalVolumeGroup; // Controls global Music/SFX volumes
    [SerializeField] private SimpleMusicEvent _menuStartMusic; // Music played on menu startup
    [SerializeField] private MusicVolumeChannel _musicVolumeChannel;
    [SerializeField] private SFXVolumeChannel _SFXVolumeChannel;
    public static AudioManager Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        _sfxChannel.OnSFXRequested -= PlaySFX;
        _musicChannel.OnMusicRequested -= PlayMusic;
        _musicVolumeChannel.OnMusicVolumeChanged -= UpdateMusicVolume;
        _SFXVolumeChannel.OnSFXVolumeChanged -= UpdateSFXVolume;
        _sfxChannel.OnSFXStopRequested -= StopSound;
        _sfxChannel.OnSFXRequested += PlaySFX;
        _sfxChannel.OnSFXStopRequested += StopSound;
        _musicChannel.OnMusicRequested += PlayMusic;
        _musicVolumeChannel.OnMusicVolumeChanged += UpdateMusicVolume;
        _SFXVolumeChannel.OnSFXVolumeChanged += UpdateSFXVolume;
    }
    private void OnDisable() 
    {
        _sfxChannel.OnSFXRequested -= PlaySFX;
        _sfxChannel.OnSFXStopRequested -= StopSound;
        _musicChannel.OnMusicRequested -= PlayMusic;
        _musicVolumeChannel.OnMusicVolumeChanged -= UpdateMusicVolume;
        _SFXVolumeChannel.OnSFXVolumeChanged -= UpdateSFXVolume;
    }
    private void Start()
    {
        // Start menu music and apply saved volume preferences
        _musicChannel.RaiseEvent(_menuStartMusic);
        UpdateMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 0.5f));
        UpdateSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 0.5f));
    }

    private void PlaySFX(SimpleSFXEvent sfx)
    {
        if (sfx == null || sfx.clips.Length == 0)
            return;
        AudioSource source = GetAvailableSFXSource();

        if (source == null)
            return;

        sfx.Play(source);
    }
    private void PlayMusic(SimpleMusicEvent sfx)
    {
        sfx.Play(_musicSource);
    }

    private void UpdateMusicVolume(float musicVolume)
    {
        _globalVolumeGroup.SetFloat("MusicVolume", Mathf.Log10(ClampVolume(musicVolume)) * 20f);
    }

    private void UpdateSFXVolume(float SFXVolume) 
    {
        _globalVolumeGroup.SetFloat("SFXVolume", Mathf.Log10(ClampVolume(SFXVolume)) * 20f);
    }

    private float ClampVolume(float originalVolume)
    {
        return Mathf.Clamp(originalVolume, 0.0001f, 1f);
    }

    private AudioSource GetAvailableSFXSource()
    {
        foreach (var source in _SFXSource)
        {
            if (!source.isPlaying)
            {
                return source;
            }
        }
        return null;
    }
    private void StopSound(SimpleSFXEvent sfx)
    {
        foreach (var source in _SFXSource)
        {
            foreach (AudioClip clip in sfx.clips)
            {
                if (source.isPlaying && source.clip == clip)
                {
                    source.Stop();
                    source.clip = null;
                    source.loop = false;
                    return;
                }
            }
        }
    }
}
