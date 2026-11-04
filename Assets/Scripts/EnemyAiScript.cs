using UnityEngine;
using UnityEngine.AI;

public class EnemyAiScript : MonoBehaviour
{
    public NavMeshAgent Enemy; 
    public Transform PlayableCharacter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
            Enemy.SetDestination(PlayableCharacter.position);
    }
}
