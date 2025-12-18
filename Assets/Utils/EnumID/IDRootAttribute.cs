using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class IDRootAttribute : PropertyAttribute
{
    public Type RootType { get; }

    public IDRootAttribute(Type rootType)
    {
        RootType = rootType;
    }
}
