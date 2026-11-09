using UnityEngine;
using UnityEngine.AI;

public class NPCAiScript : MonoBehaviour
{
    //List of characters 
    public NavMeshAgent Enemy;
    public Transform PlayableCharacters;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    //Run to neastest enemy + play run animation -> at a certain distance, swing basic, basic, then large, on repeat.
    Enemy.SetDestination(PlayableCharacters.position);    
    }
}
