using UnityEngine;
using System.Collections.Generic;

public class levelGrid : MonoBehaviour
{
    public static  levelGrid Instance { get;private set;}
     [SerializeField]private Transform gridDebugObjectPrefab;
    private GridSystem gridSystem;

     private void Awake() 
     {
         if (Instance != null)
        {
            Debug.Log("More than one UnitActionSystem!");
            Destroy(gameObject);
            return;
        }
        Instance = this;


        gridSystem =  new GridSystem(10,10,2f);

        gridSystem.CreateDebugObjects(gridDebugObjectPrefab);
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void AddUnitAtGridPosition(GridPosition gridPosition,Unit unit)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.AddUnit(unit);
    }

    public List<Unit> GetUnitAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetUnitList();
    }

    public void RemoveUnitAtGridPosition(GridPosition gridPosition,Unit unit)
    {

         GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.RemoveUnit(unit);
    }

    public GridPosition GetGridPosition(Vector3 worldPosition)=> gridSystem.GetGridPosition(worldPosition);

    public GridPosition GetClampedGridPosition(Vector3 worldPosition) =>
        gridSystem.GetClampedGridPosition(worldPosition);

    public Vector3 GetWorldPosition(GridPosition gridPosition) =>
        gridSystem.GetWorldPosition(gridPosition.x, gridPosition.z);

    public void UnitMovedGridPosition(Unit unit, GridPosition fromGridPosition,GridPosition toGridPosition)
    {
       RemoveUnitAtGridPosition(fromGridPosition,unit);
       AddUnitAtGridPosition(toGridPosition,unit);
    }
}
