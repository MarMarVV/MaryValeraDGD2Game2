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
    
    public int Index = 0;

    public int FinnIsTrue = 0;
    public int BubbleisTrue = 0;

    public PlayerStateScript PlayerStateScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayableCharacters.Add(Finn);
        PlayableCharacters.Add(Bubblegum);
    }

    // Update is called once per frame
    void Update()
    {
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
        if (Keyboard.current.wKey.isPressed)
        {
            Player.transform.position = new Vector3(Player.transform.position.x + 0.1f, Player.transform.position.y, Player.transform.position.z);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            Player.transform.position = new Vector3(Player.transform.position.x - 0.1f, Player.transform.position.y, Player.transform.position.z);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            Player.transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y, Player.transform.position.z + 0.1f);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            Player.transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y, Player.transform.position.z - 0.1f);
        }

        //Fight Animations
        if(FinnIsTrue == 1){
            if(Mouse.current.leftButton.isPressed){
                Debug.Log("Finnisattacking");
                PlayerStateScript.AnimationCurrent.Play("FinnAttack1");
                PlayerStateScript.AnimationCurrent.SetBool("FisAttack1", true);
                 PlayerStateScript.AnimationCurrent.SetBool("FisRunning", false);
             PlayerStateScript.AnimationCurrent.SetBool("FisJumping", false);
            }
            if(Mouse.current.rightButton.isPressed){
                PlayerStateScript.AnimationCurrent.Play("FinnAttack2");
            }

        }

    //Mouse
       Vector2 TrackingMouse=  Mouse.current.position.ReadValue();

       float MouseX = Mathf.Clamp(TrackingMouse.y,20f,30f);
       float MouseY = Mathf.Clamp(TrackingMouse.x,0f,360f);

       transform.rotation = Quaternion.Euler(MouseX,MouseY,transform.rotation.z);
       Cursor.visible= false;
       //Cursor.lockState = CursorLockMode.Locked;
    //PlayerObject + Camera Position Respective to PlayableCharacter
    PlayerObject.transform.position = new Vector3(Player.transform.position.x -15f,Player.transform.position.y +12.28f, Player.transform.position.z);
    Player.transform.rotation = Quaternion.Euler(0,MouseY,0);

  //  PlayerPOV.transform. = CharactersEyes
//With mouse movement, rotate the player, but also move the position of the camera object so it's always behind the character

      //  Player.BoxCollider = PlayableCharacters[Index].BoxCollider;
    }
}
