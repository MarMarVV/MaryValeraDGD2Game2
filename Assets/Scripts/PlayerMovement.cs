using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic; // for lists
public class PlayerMovement : MonoBehaviour
{
    public GameObject Finn;
    public GameObject Bubblegum;
    public GameObject Player;
    public List<GameObject> PlayableCharacters = new List<GameObject>();
    public Camera PlayerPOV;
    public Camera CharactersEyes;
    public GameObject PlayerObject;

    public EnemyAiScript EnemyScr;
    
    public float Spd = 2.0f;
    public int Index = 0;

    public float Timer = 2.5f;

    public bool isJumping = false;
    public bool isHurt = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayableCharacters.Add(Finn);
        PlayableCharacters.Add(Bubblegum);

        Finn.GetComponent<ParticleSystem>();
        Finn.GetComponent<ParticleSystem>().Stop();

        Bubblegum.GetComponent<ParticleSystem>();
        Bubblegum.GetComponent<ParticleSystem>().Stop();
    }

    // Update is called once per frame
    void Update()
    {
        isHurt = EnemyScr.CharacterHurt;
        //CharacterSelection
        if(Keyboard.current.eKey.wasPressedThisFrame){
                Player = PlayableCharacters[Index];
                Debug.Log(PlayableCharacters[Index]);
                Index++;
            if(Index>1){
                Index = 0;
            }
        }
        //Player Movement
        if (Keyboard.current.spaceKey.isPressed){
            isJumping = true; 
        } else {
            isJumping = false;
        }
        if (Keyboard.current.wKey.isPressed)
        {
            Player.transform.position += Player.transform.forward *Spd *10*Time.deltaTime;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            Player.transform.position -= Player.transform.forward *Spd *10*Time.deltaTime;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            Player.transform.position -= Player.transform.right *Spd *10*Time.deltaTime;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            Player.transform.position += Player.transform.right *Spd *10*Time.deltaTime;
        }
        if(isJumping == true) {
           // isJumping == false;
        } 
        if(isHurt == true){
            Player.GetComponent<ParticleSystem>().Play();
            Timer -= Time.deltaTime;
            if(Timer <=0){
                Timer = 1f;
                isHurt = false;
                Player.GetComponent<ParticleSystem>().Stop();
                Finn.GetComponent<ParticleSystem>().Stop();
                Bubblegum.GetComponent<ParticleSystem>().Stop();
            }
        }
    

    //Mouse
       Vector2 TrackingMouse=  Mouse.current.position.ReadValue();

      // float MouseX = Mathf.Clamp(TrackingMouse.y,20f,30f);
      //Need to adjust for when mouse hits the edge of the screen.
       float MouseY = Mathf.Clamp(TrackingMouse.x,Mathf.NegativeInfinity,Mathf.Infinity);
       if(TrackingMouse.x <= 360){
       // TrackingMouse.x = 0;
        
        
       }

       transform.rotation = Quaternion.Euler(transform.rotation.x,MouseY,transform.rotation.z);
       Cursor.visible= false;
       //Cursor.lockState = CursorLockMode.Locked;
    //PlayerObject + Camera Position Respective to PlayableCharacter
    PlayerObject.transform.position = new Vector3(Player.transform.position.x,Player.transform.position.y +12.28f, Player.transform.position.z);
    Player.transform.rotation = Quaternion.Euler(0,MouseY,0);

  //  PlayerPOV.transform. = CharactersEyes
//With mouse movement, rotate the player, but also move the position of the camera object so it's always behind the character

      //  Player.BoxCollider = PlayableCharacters[Index].BoxCollider;
    }
}
