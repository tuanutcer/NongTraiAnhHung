using UnityEngine;

namespace NongTraiAnhHung.Core
{
    public enum Sfx { Hit, EnemyDie, Coin, Upgrade, Unlock, Heal, Retreat, AreaClear, Click, FarmHit }
    public enum Music { None, Farm, Battle }

    /// <summary>Âm thanh toàn game. Gắn vào GameObject Managers, kéo các clip vào Inspector.</summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Nhạc nền")]
        [SerializeField] private AudioClip bgmFarm;
        [SerializeField] private AudioClip bgmBattle;
        [Header("Hiệu ứng")]
        [SerializeField] private AudioClip sfxHit;
        [SerializeField] private AudioClip sfxEnemyDie;
        [SerializeField] private AudioClip sfxCoin;
        [SerializeField] private AudioClip sfxUpgrade;
        [SerializeField] private AudioClip sfxUnlock;
        [SerializeField] private AudioClip sfxHeal;
        [SerializeField] private AudioClip sfxRetreat;
        [SerializeField] private AudioClip sfxAreaClear;
        [SerializeField] private AudioClip sfxClick;
        [SerializeField] private AudioClip sfxFarmHit;
        [Header("Âm lượng")]
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.35f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.7f;
        [SerializeField] private float minInterval = 0.06f;   // chống chồng tiếng khi nhiều đòn cùng lúc

        private AudioSource _music, _sfx;
        private readonly float[] _lastPlay = new float[16];
        private Music _current = Music.None;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true; _music.playOnAwake = false; _music.volume = musicVolume;
            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.playOnAwake = false; _sfx.volume = sfxVolume;
        }

        public static void Play(Sfx s)
        {
            if (Instance == null) return;
            Instance.PlaySfx(s);
        }

        public static void PlayMusic(Music m)
        {
            if (Instance == null) return;
            Instance.SetMusic(m);
        }

        private void PlaySfx(Sfx s)
        {
            int i = (int)s;
            if (Time.unscaledTime - _lastPlay[i] < minInterval) return;
            _lastPlay[i] = Time.unscaledTime;
            AudioClip c = Clip(s);
            if (c != null) _sfx.PlayOneShot(c, sfxVolume);
        }

        private void SetMusic(Music m)
        {
            if (m == _current) return;
            _current = m;
            AudioClip c = m == Music.Farm ? bgmFarm : m == Music.Battle ? bgmBattle : null;
            _music.Stop();
            _music.clip = c;
            _music.volume = musicVolume;
            if (c != null) _music.Play();
        }

        private AudioClip Clip(Sfx s)
        {
            switch (s)
            {
                case Sfx.Hit: return sfxHit;
                case Sfx.EnemyDie: return sfxEnemyDie;
                case Sfx.Coin: return sfxCoin;
                case Sfx.Upgrade: return sfxUpgrade;
                case Sfx.Unlock: return sfxUnlock;
                case Sfx.Heal: return sfxHeal;
                case Sfx.Retreat: return sfxRetreat;
                case Sfx.AreaClear: return sfxAreaClear;
                case Sfx.Click: return sfxClick;
                case Sfx.FarmHit: return sfxFarmHit;
            }
            return null;
        }
    }
}
