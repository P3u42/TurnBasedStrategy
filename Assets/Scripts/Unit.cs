//using System.Numerics;
using UnityEngine;

public class Unit : MonoBehaviour
{

    private Vector3 targetPosition;

    [SerializeField]private Animator unitAnimator;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        
        float stoppingDistance = .1f;   
        if (Vector3.Distance(transform.position, targetPosition) >stoppingDistance)
        {
             Vector3 moveDir =(targetPosition -transform.position).normalized;
            float moveSpeed =4f;
            transform.position+=moveDir*moveSpeed*Time.deltaTime;
            unitAnimator.SetBool("iswalking",true);
        }
        else
        {
            unitAnimator.SetBool("iswalking",false);
        }
       
        if (Input.GetMouseButtonDown(0))
        {
            MoveUnit(MouseToWorld.GetPosition()); 
        }
    }

    private void MoveUnit(Vector3 targetPosition)
    {
            this.targetPosition = targetPosition;

    }
}
