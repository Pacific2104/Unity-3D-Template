using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Pool;

[System.Serializable]
public class ParticleHolder
{
    [SerializeField] ParticleSystem particleSystem; // The particle system prefab
    [SerializeField] int poolCount = 1; // Initial pool size
    [SerializeField] bool isInfinite;
    [HideIf("isInfinite"), AllowNesting]
    [Tooltip("less than 0 to use default duration")]
    [SerializeField] float duration = -1.0f;

    IObjectPool<ParticleSystem> particlePool; // Object pool for managing particle system instances
    public IObjectPool<ParticleSystem> Pool
    {
        get
        {
            if (particlePool == null)
            {
                // Initialize the object pool
                particlePool = new ObjectPool<ParticleSystem>(
                    CreateParticle,    // Factory method to create new instances
                    OnGetFromPool,     // Called when an object is taken from the pool
                    OnReleaseToPool,   // Called when an object is returned to the pool
                    OnDestroyParticle, // Called when an object is destroyed
                    true,              // Collection check to avoid memory leaks
                    poolCount,   // Default pool size
                    poolCount * 2 // Max pool size
                );
            }
            return particlePool;
        }
    }
    public ParticleSystem GetParticle()
    {
        return Pool.Get();
    }
    public ParticleSystem Play(Vector3 pos = default, Quaternion rot = default, Vector3 scale = default)
    {
        ParticleSystem ps = Pool.Get();
        //ParticleSystemMonitor.Register(ps, Pool);
        //ps.SetTransform(pos, rot, scale);
        ps.transform.SetPositionAndRotation(pos, rot);
        if(scale != default)
        {
            ps.transform.localScale = scale;
        }
        ps.Play();
        return ps;
    }
    #region Pool Internals
    // Factory method to create a new Particle System
    private ParticleSystem CreateParticle()
    {
        ParticleSystem newParticle = MonoBehaviour.Instantiate(particleSystem);
        newParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = newParticle.main;
        main.stopAction = ParticleSystemStopAction.Callback;
        if(isInfinite)
        {
            main.loop = true;
        }
        else if (duration > 0.0f)
        {
            main.duration = duration;
        }
        return newParticle;
    }

    // When a particle system is retrieved from the pool
    private void OnGetFromPool(ParticleSystem particle)
    {
        particle.gameObject.SetActive(true);
    }

    // When a particle system is returned to the pool
    private void OnReleaseToPool(ParticleSystem particle)
    {
        //particle.OnReleaseFromPool();
        particle.gameObject.SetActive(false);
    }

    // When a particle system is destroyed (only if max limit is exceeded)
    private void OnDestroyParticle(ParticleSystem particle)
    {
        if(particle != null)
        {
            MonoBehaviour.Destroy(particle.gameObject);
        }
        //particle.OnDestroyFromPool();
    }
    #endregion
}