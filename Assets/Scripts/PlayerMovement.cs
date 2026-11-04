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
    public int Index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayableCharacters.Add(Finn);
        PlayableCharacters.Add(Bubblegum);
       // Player = Finn;
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.eKey.isPressed){
                Player = PlayableCharacters[Index];
                Debug.Log(PlayableCharacters[Index]);
                Index++;
            if(Index>1){
                Index = 0;
            }
        }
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
       // Mouse.current.ReadValue<Vector2>() 
      //  Player.transform.rotation =  Mouse.current.ReadValue<Vector2>() ;
        transform.rotation = Player.transform.rotation;
        transform.position = new Vector3(Player.transform.position.x -15f,Player.transform.position.y +12.28f, Player.transform.position.z);

      //  Player.BoxCollider = PlayableCharacters[Index].BoxCollider;
        Cursor.visible= false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
