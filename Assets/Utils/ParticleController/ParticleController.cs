
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ParticleController : MonoBehaviour
{
    public static ParticleController Instance;
    private struct Entry
    {
        public ParticleSystem particleSystem;
        public IObjectPool<ParticleSystem> pool;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnEnable()
    {
        //SceneChangeCleanup += ClearPool;
    }
    private void OnDisable()
    {
        //SceneChangeCleanup -= ClearPool;
    }

    [SerializeField] ParticleDatabase particleDatabase;
    [SerializeField] int updateInterval = 3;

    List<Entry> activeParticles = new List<Entry>();
    bool isReleasing;

    /// <summary>
    /// Plays and Returns the particle system for the name provided    
    /// <b>Particle auto releases after ending</b>
    /// <br></br>
    /// <b>Make sure to release the looping particles using ReleaseParticle function</b>
    /// </summary>
    /// <param name="name">Name of the particle</param>
    /// <param name="position">Spawn position</param>
    /// <param name="rotation">Spawn rotation</param>
    /// <param name="scale">Spawn size</param>
    /// <returns>Returns particle system</returns>
    public ParticleSystem PlayParticle(ID name, Vector3 position = default, Quaternion rotation = default, Vector3 scale = default)
    {

        if (!particleDatabase.particlesSerialized.ContainsKey(name))
        {
            Debug.LogError(name.GetValue() + " Doesn't exist in particle database");
            name = ParticleEnums.nullParticle;
        }

        ParticleHolder holder = particleDatabase.particlesSerialized[name];
        ParticleSystem ps = holder.Play(position, rotation, scale);
        Register(ps, holder.Pool);

        return ps;
    }
    /// <summary>
    /// Returns the particle system for the name provided
    /// <br></br>
    /// <b>Make sure to release and clear the particle</b>
    /// </summary>
    /// <param name="name">Name of the particle</param>
    /// <returns>Returns particle system pool holder</returns>
    public ParticleHolder GetParticlePoolHolder(ID name)
    {

        if (!particleDatabase.particlesSerialized.ContainsKey(name))
        {
            Debug.LogError(name.GetValue() + " Doesn't exist in particle database");
            return particleDatabase.particlesSerialized[ParticleEnums.nullParticle];
        }
        return particleDatabase.particlesSerialized[name];
    }

    public void ReleaseParticle(ParticleSystem particleSystem)
    {
        particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void Register(ParticleSystem ps, IObjectPool<ParticleSystem> pool)
    {
        activeParticles.Add(new Entry {
            particleSystem = ps,
            pool = pool
        });
    }
    private void ClearPool()
    {
        if (isReleasing) return;

        isReleasing = true;
        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            var entry = activeParticles[i];
            ReleaseParticle(entry.particleSystem);
            entry.pool.Release(entry.particleSystem);
            activeParticles.RemoveAt(i);            
        }
        foreach (var entry in particleDatabase.particlesSerialized.Values)
        {
            // do something with entry.Value or entry.Key
            entry.Pool.Clear();
        }
        isReleasing = false;
    }
    private void Update()
    {
        if (isReleasing) return;
        if (Time.frameCount % updateInterval == 0)
        {
            for (int i = activeParticles.Count - 1; i >= 0; i--)
            {
                var entry = activeParticles[i];
                if (!entry.particleSystem.IsAlive(true))
                {
                    entry.pool.Release(entry.particleSystem);
                    activeParticles.RemoveAt(i);
                }
            }
        }
    }
}