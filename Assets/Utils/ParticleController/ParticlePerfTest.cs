using NaughtyAttributes;
using Unity.Profiling.Memory;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

public class ParticlePerfTest : MonoBehaviour
{
    [IDRoot(typeof(ParticleEnums))]
    public ID[] paricleIds;

    ParticleController particleController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        particleController = ParticleController.Instance;

        Invoke(nameof(PlayControl_1), 1.5f);
        //Invoke(nameof(PlayControl_1), 3.5f);
        Invoke(nameof(PauseThisThing), 4f);
    }

    public void PlayControl_1()
    {
#if UNITY_EDITOR
        Profiler.BeginSample("ParticlePerfTest");
#endif
        PlayParticle(paricleIds[0], 1000);
        //PlayParticle(paricleIds[1], 100);
        //PlayParticle(paricleIds[2], 100);

#if UNITY_EDITOR
        Profiler.EndSample();
#endif
    }

    [Button]
    public void PlayTest1()
    {
        PlayParticle(paricleIds[0], 3);
    }

    public void PlayParticle(ID particle, int count)
    {

        for (int i = 0; i < count; i++)
        {
            //particleController.PlayParticleNew(particle);
            //particleController.PlayParticle(particle);
        }

    }

    public void PauseThisThing()
    {
#if UNITY_EDITOR
        EditorApplication.isPaused = true;
#endif
    }
}
