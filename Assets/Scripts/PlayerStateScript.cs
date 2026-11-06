using UnityEngine;
using UnityEngine.InputSystem;
//This script is meant to control finns movement and animation states and in game abilities. It likely will reference a Input Swap script which swtiches input states.
public class PlayerStateScript : MonoBehaviour
{
    //Stats

    public int Atk = 0;
    public int Def = 0;
    public int Spd = 0;
    public int Health = 0;
    //Need a defult that update running setstate can refer to 
    PlayerState s = PlayerState.Idle;
    //Goal: Have state machine swap animations which reference not only finn but the other characters as well
    //Reference different inputs from a state machine , oncollision swaps characters.

    public Animator AnimationCurrent;
    public PlayerState State;

    public PlayerMovement PlayerMoveScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AnimationCurrent = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        State = PlayerState.Idle;

        if (Keyboard.current.spaceKey.isPressed)
        {
            State = PlayerState.Jumping;
            Debug.Log("SpaceBar was pressed!");
        }
        if(Keyboard.current.wKey.isPressed){
             State = PlayerState.Walking;
        }
        if(Keyboard.current.sKey.isPressed){
             State = PlayerState.Walking;
        }
        if(Keyboard.current.aKey.isPressed){
             State = PlayerState.Walking;
        }
        if(Keyboard.current.dKey.isPressed){
             State = PlayerState.Walking;
        }
        SetState(s);

        if(PlayerMoveScript.PlayableCharacters[0]){
            FinnsControls();
            Debug.Log("Finns Controls");
        }
        if(PlayerMoveScript.PlayableCharacters[1]){
            BubbleGumsControls();
            Debug.Log("BubbleGum Controls");
        }
        
    }
    //Referencing Mishas Code
    public void SetState(PlayerState s)
    {
        Debug.Log("SetState is running");
        if(State == PlayerState.Idle)
        {
            AnimationCurrent.Play("Idle");
        }
        if (State == PlayerState.Walking)
        {
            AnimationCurrent.Play("Walking");
        }
        if (State == PlayerState.Jumping)
        {
            AnimationCurrent.Play("Jumping");
        }
        if (State == PlayerState.SwordSwipe)
        {
            AnimationCurrent.Play("SwordSwipe");
        }

    }
    /*
    public void SetState(CharacterState s)
    {
        if (State == CharacterState.Finn)
        {
            AnimationCurrent.Play("Idle");
        }
        if (State == CharacterState.Jake)
        {
            AnimationCurrent.Play("Walking");
        }
        if (State == CharacterState.Jumping)
        {
            AnimationCurrent.Play("Jumping");
        }
        if (State == CharacterState.SwordSwipe)
        {
            AnimationCurrent.Play("SwordSwipe");
        }
    }
    */

    //Append a state for each different character?
    //Basic Player State
    public enum PlayerState
    {
        None = 0,
        Idle = 1,
        Walking = 2,
        Jumping = 3,
        //Stunned = 4,
       SwordSwipe = 4,

    }
    //Specialized PlayerState
    public enum CharacterState
    {
        None = 0,
        Finn = 1,
        Jake = 2,
        Bubblegum = 3,
        IceKing = 4,

    }

    public void FinnsControls()
    {
        Atk = 10;
        Def = 10;
        Spd = 10;
        Health = 100;

        //set variables spd = etc etc
        //append a state
    }
    public void JakesControls()
    {
        Atk = 10;
        Def = 100;
        Spd = 7;
        Health = 250;
    }
    public void BubbleGumsControls()
    {
        Atk = 7;
        Def = 1000;
        Spd = 10;
        Health = 550;
    }
    public void IceKingControls()
    {
        Atk = 7;
        Def = 10;
        Spd = 5;
        Health = 50;
    }
 //
// Form
// if player state == finn and hes Jumping ()-> do this play xyz controlls
 
}
