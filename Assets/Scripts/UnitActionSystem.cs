using UnityEngine;
using System.Collections;
using System;

public class UnitActionSystem : MonoBehaviour
{
    public event EventHandler OnSelectedUnitChanged;

    public static UnitActionSystem Instance{ get;private set;}
    [SerializeField] private Unit selectedUnit;
    [SerializeField] private LayerMask unitLayerMask;

    private void Awake()
    {

        if (Instance != null)
        {
            Debug.Log("More than one UnitActionSystem!");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        
        if (Input.GetMouseButtonDown(0))
        {
            if(TryManageUnitSelection())return;
           selectedUnit.MoveUnit(MouseToWorld.GetPosition()); 
        }
    }

    private bool TryManageUnitSelection()
    {
        Ray ray= Camera.main.ScreenPointToRay(Input.mousePosition);
       if(Physics.Raycast(ray,out RaycastHit raycastHit, float.MaxValue, unitLayerMask))
        {
           if(raycastHit.transform.TryGetComponent<Unit>(out Unit unit))
            {
                selectedUnit = unit;
                return true;
            } 
        }
        return false;
    }

    private void SetSelectedUnit(Unit unit)
    {
       selectedUnit =unit;
       OnSelectedUnitChanged?.Invoke(this,EventArgs.Empty);
       /*
        if (OnSelectedUnitChanged != null)
        {
            OnSelectedUnitChanged(this,EventArgs.Empty);
        }
        */
    }

    public Unit GetSelectedUnit()
    {
       return selectedUnit; 
    }
}
