using UnityEngine;
using System.Collections.Generic;

public class GridObject 
{
  private  GridSystem gridSystem;
 private List<Unit> unitsList;
  private GridPosition gridPosition;

  public GridObject(GridSystem gridSystem,GridPosition gridPosition)
    {
        this.gridSystem =gridSystem;
        this.gridPosition =gridPosition;
        unitsList  = new List<Unit>();
    }

    public override string ToString()
    {
        string unitString ="";
        foreach(Unit unit in unitsList)
        {
            unitString+=unit +"\n";
        }
        return gridPosition.ToString()+ "\n "+ unitString;
    }

    public List<Unit> GetUnitList()
    {
        return unitsList;
    }

    public void AddUnit(Unit unit)
    {
        unitsList.Add(unit);
        //this.unit = unit;
    }
    public void RemoveUnit(Unit unit)
    {
        unitsList.Remove(unit);
    }
}
