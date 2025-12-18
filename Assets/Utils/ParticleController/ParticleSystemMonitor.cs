using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ParticleSystemMonitor : MonoBehaviour
{
    private class Entry
    {
        public ParticleSystem particleSystem;
        public IObjectPool<ParticleSystem> pool;
    }

    private static ParticleSystemMonitor _instance;
    private static List<Entry> _activeParticles = new List<Entry>();

    public static void Register(ParticleSystem ps, IObjectPool<ParticleSystem> pool)
    {
        if (_instance == null)
        {
            var go = new GameObject("ParticleSystemMonitor");
            go.hideFlags = HideFlags.HideAndDontSave;
            _instance = go.AddComponent<ParticleSystemMonitor>();
        }

        _activeParticles.Add(new Entry { particleSystem = ps, pool = pool });
        
    }

    private void Update()
    {
        for (int i = _activeParticles.Count - 1; i >= 0; i--)
        {
            var entry = _activeParticles[i];
            if (!entry.particleSystem.IsAlive(true))
            {
                entry.pool.Release(entry.particleSystem);
                _activeParticles.RemoveAt(i);
            }
        }
    }
}
