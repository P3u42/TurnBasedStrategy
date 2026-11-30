using UnityEngine;
using TMPro;

public class GridDebugObject : MonoBehaviour
{
    [SerializeField]private TextMeshPro textMeshPro;
    private GridObject gridObject;

    private void Awake()
    {
        textMeshPro= GetComponentInChildren<TextMeshPro>();
    }

    
 

    public void SetGridObject(GridObject gridObject)
    {
        this.gridObject =gridObject;
    }

    private void Update()
    {
        textMeshPro.text =gridObject.ToString();
    }
}
