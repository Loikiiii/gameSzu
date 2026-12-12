using System.Collections.Generic;
using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Audio
{
    public enum SugarDefenseSfx
    {
        UiClick,
        TowerBuild,
        TowerUpgrade,
        BitterMelonFire,
        InsulinFire,
        MonitorFire,
        ProjectileHit,
        EnemyDestroyed,
        InsulinStorm,
        FiberNet
    }

    public enum SugarDefenseBgm
    {
        MainTheme
    }

    public sealed class SugarDefenseAudio : MonoBehaviour
    {
        private static readonly Dictionary<SugarDefenseSfx, AudioClip> ClipCache = new Dictionary<SugarDefenseSfx, AudioClip>();
        private static readonly Dictionary<SugarDefenseBgm, AudioClip> MusicCache = new Dictionary<SugarDefenseBgm, AudioClip>();
        private static SugarDefenseAudio instance;
        private static float sfxVolume = 0.7f;
        private static float musicVolume = 0.35f;

        private AudioSource sfxSource;
        private AudioSource musicSource;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Application.isPlaying)
            {
                PlayBackgroundMusic(SugarDefenseBgm.MainTheme);
            }
        }

        public static void Play(SugarDefenseSfx sfx, float volume = 1f)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            AudioClip clip = LoadClip(sfx);
            if (clip == null)
            {
                return;
            }

            SugarDefenseAudio audio = EnsureInstance();
            if (audio == null || audio.sfxSource == null)
            {
                return;
            }

            audio.sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume) * sfxVolume);
        }

        public static void SetSfxVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }

        public static void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (instance != null && instance.musicSource != null)
            {
                instance.musicSource.volume = musicVolume;
            }
        }

        public static void PlayBackgroundMusic(SugarDefenseBgm bgm)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            AudioClip clip = LoadClip(bgm);
            if (clip == null)
            {
                return;
            }

            SugarDefenseAudio audio = EnsureInstance();
            if (audio == null || audio.musicSource == null)
            {
                return;
            }

            if (audio.musicSource.clip == clip && audio.musicSource.isPlaying)
            {
                return;
            }

            audio.musicSource.clip = clip;
            audio.musicSource.volume = musicVolume;
            audio.musicSource.Play();
        }

        public static void StopBackgroundMusic()
        {
            if (instance != null && instance.musicSource != null)
            {
                instance.musicSource.Stop();
            }
        }

        public static void PlayTowerFire(TowerKind kind)
        {
            Play(kind switch
            {
                TowerKind.Insulin => SugarDefenseSfx.InsulinFire,
                TowerKind.Monitor => SugarDefenseSfx.MonitorFire,
                _ => SugarDefenseSfx.BitterMelonFire
            });
        }

        public static string ResourcePathFor(SugarDefenseSfx sfx)
        {
            return sfx switch
            {
                SugarDefenseSfx.UiClick => "SugarDefense/Audio/Sfx/ui-click",
                SugarDefenseSfx.TowerBuild => "SugarDefense/Audio/Sfx/tower-build",
                SugarDefenseSfx.TowerUpgrade => "SugarDefense/Audio/Sfx/tower-upgrade",
                SugarDefenseSfx.BitterMelonFire => "SugarDefense/Audio/Sfx/bittermelon-fire",
                SugarDefenseSfx.InsulinFire => "SugarDefense/Audio/Sfx/insulin-fire",
                SugarDefenseSfx.MonitorFire => "SugarDefense/Audio/Sfx/monitor-fire",
                SugarDefenseSfx.ProjectileHit => "SugarDefense/Audio/Sfx/projectile-hit",
                SugarDefenseSfx.EnemyDestroyed => "SugarDefense/Audio/Sfx/enemy-destroyed",
                SugarDefenseSfx.InsulinStorm => "SugarDefense/Audio/Sfx/insulin-storm",
                SugarDefenseSfx.FiberNet => "SugarDefense/Audio/Sfx/fiber-net",
                _ => string.Empty
            };
        }

        public static string ResourcePathFor(SugarDefenseBgm bgm)
        {
            return bgm switch
            {
                SugarDefenseBgm.MainTheme => "SugarDefense/Audio/Bgm/generated-sound-1",
                _ => string.Empty
            };
        }

        private static SugarDefenseAudio EnsureInstance()
        {
            if (instance != null)
            {
                instance.EnsureSources();
                return instance;
            }

            instance = FindAnyObjectByType<SugarDefenseAudio>();
            if (instance != null)
            {
                instance.EnsureSources();
                return instance;
            }

            GameObject audioObject = new GameObject("Sugar Defense Audio");
            instance = audioObject.AddComponent<SugarDefenseAudio>();
            DontDestroyOnLoad(audioObject);
            instance.EnsureSources();
            return instance;
        }

        private static AudioClip LoadClip(SugarDefenseSfx sfx)
        {
            string path = ResourcePathFor(sfx);
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            if (ClipCache.TryGetValue(sfx, out AudioClip cached))
            {
                return cached;
            }

            AudioClip clip = Resources.Load<AudioClip>(path);
            ClipCache[sfx] = clip;
            return clip;
        }

        private static AudioClip LoadClip(SugarDefenseBgm bgm)
        {
            string path = ResourcePathFor(bgm);
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            if (MusicCache.TryGetValue(bgm, out AudioClip cached))
            {
                return cached;
            }

            AudioClip clip = Resources.Load<AudioClip>(path);
            MusicCache[bgm] = clip;
            return clip;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureSources();
        }

        private void EnsureSources()
        {
            if (sfxSource == null)
            {
                sfxSource = gameObject.GetComponent<AudioSource>();
                if (sfxSource == null)
                {
                    sfxSource = gameObject.AddComponent<AudioSource>();
                }

                sfxSource.playOnAwake = false;
                sfxSource.loop = false;
                sfxSource.spatialBlend = 0f;
            }

            if (musicSource == null)
            {
                foreach (AudioSource source in gameObject.GetComponents<AudioSource>())
                {
                    if (source != sfxSource)
                    {
                        musicSource = source;
                        break;
                    }
                }

                if (musicSource == null)
                {
                    musicSource = gameObject.AddComponent<AudioSource>();
                }

                musicSource.playOnAwake = false;
                musicSource.loop = true;
                musicSource.spatialBlend = 0f;
                musicSource.volume = musicVolume;
            }
        }
    }
}
