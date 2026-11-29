//using System.Numerics;
using UnityEngine;

public class Unit : MonoBehaviour
{

    private Vector3 targetPosition;
    [SerializeField]float rotationSpeed =10f;

    [SerializeField]private Animator unitAnimator;

     private void Awake() 
    {
        targetPosition =transform.position;
    }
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

            
            transform.forward =Vector3.Lerp(transform.forward,moveDir,Time.deltaTime *rotationSpeed);
            unitAnimator.SetBool("Iswalking",true);
        }
        else
        {
            unitAnimator.SetBool("Iswalking",false);
        }
       
        
    }

    public void MoveUnit(Vector3 targetPosition)
    {
            this.targetPosition = targetPosition;

    }
}
