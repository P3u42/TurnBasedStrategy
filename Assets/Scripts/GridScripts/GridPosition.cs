using System.IO.Compression;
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
}
