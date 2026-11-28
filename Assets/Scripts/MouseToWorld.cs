using TreeEditor;
using UnityEngine;

public class MouseToWorld : MonoBehaviour
{

    [SerializeField]private LayerMask mouseplaneLayerMask;

    private static MouseToWorld instance;

    private void Awake()
    {
        instance =this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        MouseRayCast();
    }

    private void MouseRayCast()
    {   /*
        Debug.Log(Input.mousePosition);
        Ray ray= Camera.main.ScreenPointToRay(Input.mousePosition);
        Debug.Log(Physics.Raycast(ray,out RaycastHit raycastHit,float.MaxValue,mouseplaneLayerMask));
        transform.position =raycastHit.point;
        */
        transform.position = MouseToWorld.GetPosition();
    }

    public static Vector3 GetPosition()
    {
        Ray ray= Camera.main.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(ray,out RaycastHit raycastHit,float.MaxValue,instance.mouseplaneLayerMask);
        return raycastHit.point;
        
    }



}
