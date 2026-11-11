using UnityEngine;
using UnityEngine.AI;

public class EnemyAiScript : MonoBehaviour
{
    public NavMeshAgent Enemy; 
    public Transform PlayableCharacter;

    public RaycastHit RayHit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { //Raycast(starting point, Direction,)
    //transform.TransformDirection(Vector3.forward)
        if(Physics.Raycast(transform.position, transform.forward,out RayHit, 300)){
            Enemy.isStopped = false;
            Debug.Log("is moving");
             Enemy.SetDestination(PlayableCharacter.position);
        } else {
            Debug.Log("is not moving");
            Enemy.isStopped = true;
        }
    }

    void OnDrawGizmos(){
        //World of Zero Video
        Gizmos.color =Color.red;
        Gizmos.DrawWireSphere(RayHit.point,radius: 10f);
    }
}
