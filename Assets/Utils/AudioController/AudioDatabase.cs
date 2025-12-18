using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioDatabase", menuName = "Scriptable Objects/AudioDatabase")]
public class AudioDatabase : ScriptableObject
{
    [IDRoot(typeof(SFX))]
    public SerializedDictionary<ID, Sounds> m_Sounds;

    [IDRoot(typeof(BGM))]
    public SerializedDictionary<ID, Musics> m_Music;
}

[System.Serializable]
public class Musics
{
    public AudioClip AudioClip;
}
[System.Serializable]
public class Sounds
{
    public AudioClip[] clips;
    public Vector2 pitchRange = new(1, 1);
    public float volumeMultiplier = 1;
}