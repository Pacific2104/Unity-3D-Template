using System;
using UnityEngine;

[System.Serializable]
public struct ID
{
    [SerializeField] private uint mID;  // Store ID as a uint for Unity serialization

    public static ID none { get { return new ID(0); } }

    // Constructor that accepts the ID as a uint
    public ID(uint id)
    {
        mID = id;
    }

    // Allows chaining with child IDs (similar to your original code)
    public ID this[int childID]
    {
        get { return new ID((mID << 8) | (uint)childID); }
    }

    // Get the parent ID (superclass in your terms)
    public ID super
    {
        get { return new ID(mID >> 8); }
    }

    // Check if the current ID belongs to a superclass
    public bool isa(ID super)
    {
        return (this != none) && ((this.super == super) || this.super.isa(super));
    }

    // Overload equality operator for comparison
    public static bool operator ==(ID a, ID b)
    {
        return a.mID == b.mID;
    }

    public static bool operator !=(ID a, ID b)
    {
        return a.mID != b.mID;
    }

    public override bool Equals(object obj)
    {
        if (obj is ID)
            return ((ID)obj).mID == mID;
        return false;
    }

    public override int GetHashCode()
    {
        return (int)mID;
    }

    // Implicit conversion from int to ID
    public static implicit operator ID(int id)
    {
        if (id == 0)
        {
            throw new InvalidCastException("top level id cannot be 0");
        }
        return new ID((uint)id);
    }

    // Convert ID to a readable string, like your original ToString implementation
    //public string ToString<T>()
    //{
    //    return ToString(this, typeof(T));
    //}

    // Convert the ID to a string based on the type it's associated with
    //public static string ToString(ID id, Type type)
    //{
    //    foreach (var field in type.GetFields(System.Reflection.BindingFlags.GetField | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
    //    {
    //        if ((field.FieldType == typeof(ID)) && id.Equals(field.GetValue(null)))
    //        {
    //            return string.Format("{0}.{1}", type.ToString().Replace('+', '.'), field.Name);
    //        }
    //    }

    //    foreach (var nestedType in type.GetNestedTypes())
    //    {
    //        string asNestedType = ToString(id, nestedType);
    //        if (asNestedType != null)
    //        {
    //            return asNestedType;
    //        }
    //    }

    //    return null;
    //}

    public uint GetValue() => mID;
}