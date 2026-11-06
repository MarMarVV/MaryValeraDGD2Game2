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
    CharacterState c = CharacterState.None;
    //Goal: Have state machine swap animations which reference not only finn but the other characters as well
    //Reference different inputs from a state machine , oncollision swaps characters.

    public Animator AnimationCurrent;
    public PlayerState PState;
    public CharacterState CState;

    public PlayerMovement PlayerMoveScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AnimationCurrent = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        PState = PlayerState.Idle;
        CState = CharacterState.None;

        if (Keyboard.current.spaceKey.isPressed)
        {
            PState = PlayerState.Jumping;
            Debug.Log("SpaceBar was pressed!");
        }
        if(Keyboard.current.wKey.isPressed){
             PState = PlayerState.Walking;
        }
        if(Keyboard.current.sKey.isPressed){
             PState = PlayerState.Walking;
        }
        if(Keyboard.current.aKey.isPressed){
             PState = PlayerState.Walking;
        }
        if(Keyboard.current.dKey.isPressed){
             PState = PlayerState.Walking;
        }
        SetState(s);
        SetState(c);

        if(PlayerMoveScript.Index ==1){
            FinnsControls();
            Debug.Log("Finns Controls");
        }
        if(PlayerMoveScript.Index ==0){
            BubbleGumsControls();
            Debug.Log("BubbleGum Controls");
        }
        
    }
    //Referencing Mishas Code
    public void SetState(PlayerState s)
    {
        Debug.Log("SetState is running");
        if(PState == PlayerState.Idle)
        {
            AnimationCurrent.Play("Idle");
        }
        if (PState == PlayerState.Walking)
        {
            AnimationCurrent.Play("Walking");
        }
        if (PState == PlayerState.Jumping)
        {
            AnimationCurrent.Play("Jumping");
        }
        if (PState == PlayerState.SwordSwipe)
        {
            AnimationCurrent.Play("SwordSwipe");
        }

    }
    
    public void SetState(CharacterState c)
    {
        if (CState == CharacterState.Finn)
        {
           // AnimationCurrent.Play("Idle");
        }
        if (CState == CharacterState.Jake)
        {
           // AnimationCurrent.Play("Walking");
        }
        if (CState == CharacterState.Bubblegum)
        {
           // AnimationCurrent.Play("Jumping");
        }
        if (CState == CharacterState.IceKing)
        {
           //AnimationCurrent.Play("SwordSwipe");
        }
    }
    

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

        //Quick Press = Stab
        //Hold down for slightly longer = swing 
        //Hold down for even longer == great sword swing
        //Different button => Charging with sword


    }
    public void JakesControls()
    {
        Atk = 10;
        Def = 100;
        Spd = 7;
        Health = 250;

        
        //Quick Press = Stab
        //Hold down for slightly longer = swing 
        //Hold down for even longer == Big Fist Hit
        //Different button => Stretch Charge
    }
    public void BubbleGumsControls()
    {
        Atk = 7;
        Def = 1000;
        Spd = 10;
        Health = 550;

        //Quick Press = Jelly Bean attack
        //Hold down for slightly longer = Jelly Bean Beam
        //Hold down for even longer == Jelly Bean BLAST
        //Different button => Morrow Spawn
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
