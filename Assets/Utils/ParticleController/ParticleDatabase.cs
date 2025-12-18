using UnityEngine;
using NaughtyAttributes;
using AYellowpaper.SerializedCollections;

[CreateAssetMenu(fileName = "ParticleDatabase", menuName = "Scriptable Objects/ParticleDatabase")]
public class ParticleDatabase : ScriptableObject
{
    [IDRoot(typeof(ParticleEnums))]
    public SerializedDictionary<ID, ParticleHolder> particlesSerialized;
}