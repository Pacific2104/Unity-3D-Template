using UnityEngine;
using UnityEngine.Pool;

public class ParticleWrapper : MonoBehaviour
{
    ParticleSystem _system;
    IObjectPool<ParticleWrapper> _pool;
    bool _isInfinite = false;
    float _duration = -1.0f;
    ParticleSystem.MainModule _main;

    /// <summary>
    /// <b>NOT FOR PUBLIC USE</b><br/>
    /// Particle setup when initialized from pool
    /// </summary>
    /// <param name="pool"></param>
    /// <param name="system"></param>
    /// <param name="isInfinite"></param>
    /// <param name="duration"></param>
    public void Setup(IObjectPool<ParticleWrapper> pool, ParticleSystem system, bool isInfinite, float duration)
    {
        _pool = pool;
        _isInfinite = isInfinite;
        _duration = duration;

        _system = Instantiate(system, transform);
        _system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        _main = _system.main;
        if (_isInfinite && _duration < 0.0f)
        {
            _main.loop = true;
            return;
        }
        if (_duration > 0.0f)
        {
            _main.duration = _duration;
        }
        _main.stopAction = ParticleSystemStopAction.Callback;
    }

    /// <summary>
    /// Sets the duration of the particle system which effects the time for stop action
    /// </summary>
    /// <param name="duration">float</param>
    public void SetParticleDuration(float duration)
    {
        _main.duration = duration;
    }

    /// <summary>
    /// Sets the looping of particle system<br/>
    /// If looping is true, make sure to release the particle when needed as stop action won't be called 
    /// </summary>
    /// <param name="loop">bool</param>
    public void SetLooping(bool loop)
    {
        _main.loop = loop;
    }

    /// <summary>
    /// Use either vector3.one or quaternion.identity if the param is not required
    /// </summary>
    /// <param name="position">Spawn position</param>
    /// <param name="rotation">Spawn rotation</param>
    /// <param name="scale">Spawn size</param>
    public void SetTransform(Vector3 pos = default, Quaternion rot = default, Vector3 scale = default)
    {
        transform.SetPositionAndRotation(pos, rot);
        if (scale == default) scale = Vector3.one;
        transform.localScale = scale;
    }

    /// <summary>
    /// Release the particle from the pool and resets its values
    /// </summary>
    public void Release()
    {
        _pool.Release(this);
        SetTransform(Vector3.zero, Quaternion.identity, Vector3.one);
        if (_isInfinite && _duration < 0.0f)
        {
            _main.loop = true;
            return;
        }
        if (_duration > 0.0f)
        {
            _main.duration = _duration;
        }
        _main.loop = false;
        _main.stopAction = ParticleSystemStopAction.Callback;
    }
    /// <summary>
    /// Plays the particle system, what else did you think?
    /// </summary>
    public void Play()
    {
        _system.Play();
        if (!_isInfinite)
        {
            Invoke(nameof(Release), _main.duration);
        }
    }

    /// <summary>
    /// <b>NOT FOR PUBLIC USE</b><br/>
    /// Called from particle holder when particle is released from pool
    /// </summary>
    public void OnReleaseFromPool()
    {
        _system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    /// <summary>
    /// <b>NOT FOR PUBLIC USE</b><br/>
    /// Called from particle holder when particle is destroyed from pool
    /// </summary>
    public void OnDestroyFromPool()
    {
        Destroy(this.gameObject);
    }
    private void OnParticleSystemStopped()
    {
        Release();
    }
}
