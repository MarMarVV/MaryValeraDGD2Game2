using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class EnemyAiScript : MonoBehaviour
{
    public PlayerStateScript PlayerStateScript;
    public NavMeshAgent Enemy; 
    public Camera FrogEyes;
    public Transform PlayableCharacter;
    public RaycastHit RayHit;

    public GameObject Wave1;
    public GameObject Wave2;

    public int Dmg = 5;
    public int Health = 15;

    public bool CharacterHurt;

    public class Frogs{
      public int FDmg = 10;
      public int FHealth = 20;
        
    }
    public class Penguins{
      //  Dmg = 10;
      //  Health = 20;
        
    }
    public class ZombieCandy{
      //  Dmg = 10;
      //  Health = 20;
        
    }
    public class HitMan{
      //  Dmg = 10;
      //  Health = 20;
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        CharacterHurt = false;
    }

    // Update is called once per frame
    void Update()
    { 
        if(Health <= 0){
            gameObject.SetActive(false);
        }
         //From Unity Documentation "FindGameObjectsWithTag"
        GameObject[] EnemiesInBattle;
        EnemiesInBattle = GameObject.FindGameObjectsWithTag("Enemy");
        if(EnemiesInBattle.Length == 0){
            Wave2.SetActive(true);
         }
  //  GameObject PlayableCharacter = PCharacters();

        //FindGameObjectWithTag("PlayableCharacter")
        //Raycast(starting point, Direction,)
    //transform.TransformDirection(Vector3.forward)
    transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
    Ray ray = FrogEyes.ScreenPointToRay(transform.position);
        if(Physics.Raycast(ray,out RayHit, 100f)){
            Enemy.isStopped = false;
            Debug.Log("is moving");
             Enemy.SetDestination(PlayableCharacter.position);
        } else {
            Debug.Log("is not moving");
            Enemy.isStopped = true;
        }
    }
    void OnCollisionEnter(Collision collision){
        Debug.Log("Collided with Enemy Object");
        if(collision.gameObject.CompareTag("Finn")){
             PlayerStateScript.FinnsHealth -=Dmg;
            Debug.Log("The Finns health went down by " +Dmg + " and is " +PlayerStateScript.FinnsHealth);

          //  if(PlayerStateScript.PState = PlayerStateFinn)
        }
        if(collision.gameObject.CompareTag("Bubblegum")){
             PlayerStateScript.BubblegumHealth -=Dmg;
            CharacterHurt = true;
            Debug.Log("The BubbleGum health went down by " +Dmg + " and is " +PlayerStateScript.BubblegumHealth);
        }
    }
    void PCharacters(){

    }

    void OnDrawGizmos(){
        //World of Zero Video
        Gizmos.color =Color.red;
        Gizmos.DrawWireSphere(RayHit.point,radius: 10f);
    }
}
