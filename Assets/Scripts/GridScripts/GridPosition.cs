using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
//using System.Reflection.Metadata;
using UnityEngine;

public struct GridPosition
{

    //Struct is a value type that passes values
    public int x;
    public int z;

    public GridPosition(int x,int z)

    {
        this.x= x;
        this.z=z;
    }

    public override string ToString()
    {
        return "x: "+x + ";z: " +z;
    }

    public static bool operator ==(GridPosition a,GridPosition b)
    {
        return a.x==b.x && a.z==b.z;
    }
    public static bool operator !=(GridPosition a,GridPosition b)
    {
        return !(a==b);
    }

    public override bool Equals( object obj)
    {
        return obj is GridPosition position &&
        x==position.x &&
        z==position.z;

    }
    public override int GetHashCode()
    {
        unchecked
        {
            return (x * 397) ^ z;
        }
    }
    
}
