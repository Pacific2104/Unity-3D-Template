using UnityEngine;
using UnityEngine.Pool;

public class AudioSourcePool
{
    IObjectPool<AudioSource> audioSourcePool; // Object pool for managing Audio source instances
    public IObjectPool<AudioSource> Pool
    {
        get
        {
            if (audioSourcePool == null)
            {
                // Initialize the object pool
                audioSourcePool = new ObjectPool<AudioSource>(
                    CreateAudioSource,    // Factory method to create new instances
                    OnGetFromPool,     // Called when an object is taken from the pool
                    OnReleaseToPool,   // Called when an object is returned to the pool
                    OnDestroyAudioSource, // Called when an object is destroyed
                    true,              // Collection check to avoid memory leaks
                    10,   // Default pool size
                    20 // Max pool size
                );
            }
            return audioSourcePool;
        }
    }
    #region Pool Internals
    // Factory method to create a new Audio Source
    private AudioSource CreateAudioSource()
    {
        GameObject go = new GameObject("AudioSource");
        AudioSource source = go.AddComponent<AudioSource>();
        source.loop = false;
        source.playOnAwake = false;
        return source;
    }

    // When a Audio Source is retrieved from the pool
    private void OnGetFromPool(AudioSource source)
    {
        source.gameObject.SetActive(true);
    }

    // When a Audio Source is returned to the pool
    private void OnReleaseToPool(AudioSource source)
    {
        source.gameObject.SetActive(false);
    }

    // When a Audio Source is destroyed (only if max limit is exceeded)
    private void OnDestroyAudioSource(AudioSource source)
    {
        MonoBehaviour.Destroy(source.gameObject);
    }
    #endregion
}
