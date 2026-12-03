using UnityEngine;
using UnityEngine.AI;

public class JamesRatController : MonoBehaviour 
{
    public GameObject target;
    public GameObject returntarget;
    public NavMeshAgent agent;
    private GameObject currenttarget;

    void Start()
    {
        currenttarget = target;
    }


    void Update() 
    {

            agent.SetDestination(currenttarget.transform.position);

    }

 private void OnTriggerEnter(Collider BoxCheck)
    {
        currenttarget = returntarget;
    }
}