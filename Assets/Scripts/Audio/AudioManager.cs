using UnityEngine;
using UnityEngine.Audio;
using DSM.Core;

namespace DSM.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Mixer")]
        [SerializeField] private AudioMixer mainMixer;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource uiSource;

        [Header("Mixer Groups")]
        [SerializeField] private AudioMixerGroup masterGroup;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup uiGroup;

        [Header("Settings")]
        [SerializeField] private float musicDuckVolume = -10f;
        [SerializeField] private float musicNormalVolume = 0f;
        [SerializeField] private float duckTransitionTime = 0.3f;

        private bool isMusicDucked;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            GameEvents.OnMatchStarted += OnMatchStarted;
            GameEvents.OnRoundEnded += OnRoundEnded;
        }

        private void OnDestroy()
        {
            GameEvents.OnMatchStarted -= OnMatchStarted;
            GameEvents.OnRoundEnded -= OnRoundEnded;
        }

        public void PlayUISound(AudioClip clip)
        {
            if (uiSource != null && clip != null)
            {
                uiSource.PlayOneShot(clip);
            }
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSource == null || clip == null) return;

            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }

        public void PlayAmbient(AudioClip clip)
        {
            if (ambientSource == null || clip == null) return;

            ambientSource.clip = clip;
            ambientSource.loop = true;
            ambientSource.Play();
        }

        public void DuckMusic()
        {
            if (isMusicDucked || mainMixer == null) return;

            isMusicDucked = true;
            StartCoroutine(TransitionMixerParameter("MusicVolume", musicDuckVolume, duckTransitionTime));
        }

        public void UnDuckMusic()
        {
            if (!isMusicDucked || mainMixer == null) return;

            isMusicDucked = false;
            StartCoroutine(TransitionMixerParameter("MusicVolume", musicNormalVolume, duckTransitionTime));
        }

        private System.Collections.IEnumerator TransitionMixerParameter(string parameter, float targetValue, float duration)
        {
            if (mainMixer == null) yield break;

            float currentValue;
            mainMixer.GetFloat(parameter, out currentValue);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float newValue = Mathf.Lerp(currentValue, targetValue, elapsed / duration);
                mainMixer.SetFloat(parameter, newValue);
                yield return null;
            }

            mainMixer.SetFloat(parameter, targetValue);
        }

        public void SetMasterVolume(float volume)
        {
            if (mainMixer != null)
            {
                float dbVolume = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
                mainMixer.SetFloat("MasterVolume", dbVolume);
            }
        }

        public void SetMusicVolume(float volume)
        {
            if (mainMixer != null)
            {
                float dbVolume = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
                mainMixer.SetFloat("MusicVolume", dbVolume);
            }
        }

        public void SetSFXVolume(float volume)
        {
            if (mainMixer != null)
            {
                float dbVolume = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
                mainMixer.SetFloat("SFXVolume", dbVolume);
            }
        }

        private void OnMatchStarted()
        {
            // Play match music
            Debug.Log("[AudioManager] Match started - playing game music");
        }

        private void OnRoundEnded(WinCondition condition)
        {
            // Play end music
            Debug.Log($"[AudioManager] Round ended - {condition}");
        }

        public AudioMixerGroup GetSFXGroup()
        {
            return sfxGroup;
        }
    }
}
