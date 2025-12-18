using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    [SerializeField]
    AudioDatabase m_AudioDatabase;
    AudioSourcePool m_AudioPool;
    List<AudioSource> m_activeSources = new List<AudioSource>();
    bool m_isReleasing;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
        m_AudioPool ??= new AudioSourcePool();
    }
    private void OnEnable()
    {
        //SceneChangeCleanup += ClearPool;

        for (int i = 0; i < m_musicSource.Length; i++)
        {
            m_AudioPool.Pool.Get(out m_musicSource[i]);
            m_musicSource[i].transform.parent = this.transform;
            m_musicSource[i].transform.name = "Music " + i;
            m_musicSource[i].loop = true;
            m_musicSource[i].gameObject.SetActive(false);
        }
    }
    private void OnDisable()
    {
        //SceneChangeCleanup -= ClearPool;

        for (int i = 0; i < m_musicSource.Length; i++)
        {
            if(m_musicSource[i] != null)
                m_AudioPool.Pool.Release(m_musicSource[i]);
        }
    }
    #region Mute
    [Header("Mute")]
    [SerializeField]
    private bool muted;
    public bool IsMuted { get { return muted; } }
    public bool SetMute { set { muted = value; ToggleAudio(muted); } }
    void ToggleAudio(bool mute)
    {
        if (!m_musicSource[m_currentSourceIndex]) return;
        if (mute)
        {
            m_musicSource[m_currentSourceIndex].Pause();
        }
        else
        {
            m_musicSource[m_currentSourceIndex].Play();
        }
    }
    #endregion

    #region BGM
    [Header("BGM")]
    [SerializeField, Range(0f, 1f)]
    private float bgmVolume;
    [SerializeField]
    private Ease trasitionEase = Ease.OutCirc;
    [SerializeField]
    private float trasitionTime = 1f;
    private AudioSource[] m_musicSource = new AudioSource[2];
    private int m_currentSourceIndex = 0;
    private ID currentBgmID;

    public void ChangeMusicVolume(float value)
    {
        bgmVolume = value;
        bgmVolume = Mathf.Clamp(bgmVolume, 0f, 1f);
        m_musicSource[m_currentSourceIndex].volume = bgmVolume;
    }
    public float GetMusicVolume()
    {
        return bgmVolume;
    }
    public void PlayMusic(ID bGMusic)
    {
        if (currentBgmID == bGMusic) return;

        currentBgmID = bGMusic;
        // ^ is XOR operator and ^1 converts 0 -> 1 and 1 -> 0
        int l_sourceIndex = m_currentSourceIndex ^ 1;

        m_musicSource[l_sourceIndex].gameObject.SetActive(true);
        m_musicSource[l_sourceIndex].clip = m_AudioDatabase.m_Music[bGMusic].AudioClip;
        m_musicSource[l_sourceIndex].volume = 0;
        m_musicSource[l_sourceIndex].Play();

        TransitionMusic(l_sourceIndex);
    }
    void TransitionMusic(int l_sourceIndex)
    {
        float v_0 = 0;
        DOTween.To(() => v_0, x => v_0 = x, bgmVolume, trasitionTime/2f)
        .OnUpdate(() =>
        {
            m_musicSource[l_sourceIndex].volume = v_0;
        })
        .SetEase(trasitionEase);

        float v_1 = bgmVolume;
        DOTween.To(() => v_1, x => v_1 = x, 0, trasitionTime/2f)
        .OnUpdate(() =>
        {
            m_musicSource[m_currentSourceIndex].volume = v_1;
        })
        .SetEase(trasitionEase)
        .OnComplete(() =>
        {
            m_musicSource[m_currentSourceIndex].gameObject.SetActive(false);
            m_currentSourceIndex = l_sourceIndex;
        });

    }
    #endregion

    #region SFX
    [Header("SFX")]
    [SerializeField, Range(0f, 1f)]
    private float sfxVolume = 1;

    public void ChangeEffectsVolume(float value)
    {
        sfxVolume = value;
        sfxVolume = Mathf.Clamp(sfxVolume, 0f, 1f);
    }
    public float GetEffectsVolume()
    {
        return sfxVolume;
    }
    public void PlaySoundEffect(ID sfx)
    {
        if (!m_AudioDatabase.m_Sounds.ContainsKey(sfx))
        {
            Debug.LogError(sfx.GetValue() + " Doesn't exist in SFX database");
            sfx = SFX.nullSFX;
        }

        Sounds sound = m_AudioDatabase.m_Sounds[sfx];
        int r = Random.Range(0, sound.clips.Length);
        m_AudioPool.Pool.Get(out AudioSource source);
        source.playOnAwake = false;
        source.clip = sound.clips[r];
        source.pitch = Eerp(sound.pitchRange.x, sound.pitchRange.y);
        source.volume = sfxVolume * sound.volumeMultiplier;
        source.Play();
        m_activeSources.Add(source);
    }
    #endregion

    // interpolates in log scale (multiplicatively linear)
    static float Eerp(float a, float b)
    {
        float t = Random.Range(0f, 1f);
        return a * System.MathF.Exp(t * System.MathF.Log(b / a));
    }

    private void ClearPool()
    {
        if (m_isReleasing) return;

        m_isReleasing = true;
        for (int i = m_activeSources.Count - 1; i >= 0; i--)
        {
            m_AudioPool.Pool.Release(m_activeSources[i]);
            m_activeSources.RemoveAt(i);
        }
        m_AudioPool.Pool.Clear();
        m_isReleasing = false;
    }
    private void Update()
    {
        for(int i = m_activeSources.Count - 1; i >= 0; i--)
        {
            if (!m_activeSources[i].isPlaying)
            {
                m_AudioPool.Pool.Release(m_activeSources[i]);
                m_activeSources.RemoveAt(i);
            }
        }
    }
}