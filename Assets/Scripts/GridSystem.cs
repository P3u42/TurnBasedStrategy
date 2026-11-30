using Unity.Collections;
using Unity.Mathematics.Geometry;
using UnityEngine;

public class GridSystem
{
    private int width,height;
    private float cellSize;



    public GridSystem(int _width,int _height,float cellSize)
    {
        this.width = _width;
        this.height =_height;
        this.cellSize = cellSize;

        for(int x = 0; x < _width; x++)
        {
            for(int z = 0; z < _height; z++)
            {
                Debug.DrawLine(GetWorldPosition(x,z),GetWorldPosition(x,z)+Vector3.right*.2f,Color.white,1000);
            }
        }
        
    }

    public Vector3 GetWorldPosition(int x,int z)
    {
        return new Vector3(x,0,z) * cellSize;
    }
    
    public GridPosition GetGridPosition(Vector3 wordlPosition)
    {
        return new GridPosition(Mathf.RoundToInt(wordlPosition.x/cellSize),
           Mathf.RoundToInt(wordlPosition.z/cellSize) 

        );
    }
    


        
    
}
