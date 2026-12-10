using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using System.Collections;
//This script is meant to control finns movement and animation states and in game abilities. It likely will reference a Input Swap script which swtiches input states.
public class PlayerStateScript : MonoBehaviour
{
    //Stats
    public int Atk = 0;
    public int Def = 0;
    public int Spd = 0;

    public int FinnsHealth = 150;
    public int BubblegumHealth = 240;
    public int FParticleCount = 0;
    public int BParticleCount = 0;
    public bool FinnHurt = false;
    public bool BubbleHurt = false;

    public bool FinnIsAttacking = false;
    public bool BubbleIsAttacking = false;

    public float NPCAnimationTimer = 0.0f;
    public float InvincTimer = 2.0f;

    public GameObject TargetObject;

    public GameObject FinnLife;
    public GameObject FinnLife1;
    public GameObject FinnLife2;

    public GameObject BubbleLife;
    public GameObject BubbleLife1;
    public GameObject BubbleLife2;

    public float FinnStunnedTimer = 2.5f;
    public float BubbleGumStunnedTimer =2.5f;

    public NavMeshAgent FinnAI;
    public NavMeshAgent BubblegumAI;

    public Material[] PlayerMaterials;
    public Material[] CharacterMaterials;
    public Material HurtMaterial;

    //Need a defult that update running setstate can refer to 
    PlayerState s = PlayerState.None;
    CharacterState c = CharacterState.None;
    HurtState h = HurtState.None;

    //Goal: Have state machine swap animations which reference not only finn but the other characters as well
    //Reference different inputs from a state machine , oncollision swaps characters.

    public Animator AnimationCurrent;
    public ParticleSystem PartSys;
    public PlayerState PState;
    public CharacterState CState;
    public HurtState HState;

    public PlayerMovement PlayerMoveScript;
    public EnemyAiScript EnemyAi;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AnimationCurrent = GetComponent<Animator>();

        FinnLife.GetComponent<ParticleSystem>();
        FinnLife.GetComponent<ParticleSystem>().Stop();

        FinnLife1.GetComponent<ParticleSystem>();
        FinnLife1.GetComponent<ParticleSystem>().Stop();

        FinnLife2.GetComponent<ParticleSystem>();
        FinnLife2.GetComponent<ParticleSystem>().Stop();

        BubbleLife.GetComponent<ParticleSystem>();
        BubbleLife.GetComponent<ParticleSystem>().Stop();

        BubbleLife1.GetComponent<ParticleSystem>();
        BubbleLife1.GetComponent<ParticleSystem>().Stop();

        BubbleLife2.GetComponent<ParticleSystem>();
        BubbleLife2.GetComponent<ParticleSystem>().Stop();
    }

    // Update is called once per frame
    void Update()
    {
        //FinnHurt Var = Heart2GetComp, in each statement make this switch which heart bleeds.
        NPCAnimationTimer += Time.deltaTime;
        Debug.Log(NPCAnimationTimer);

       if(FinnsHealth < 150 && FinnsHealth > 100){
         FinnHurt = true;
            if(FinnHurt == true){
                FParticleCount = 1;
            }
        }
        if(FinnsHealth < 100 && FinnsHealth > 50){
            FParticleCount = 2;
            FinnLife2.SetActive(false);   
        }
        if(FinnsHealth < 50 && FinnsHealth > 0){
            FParticleCount = 3;
            FinnLife1.SetActive(false);
        }
        if(FinnsHealth <= 0){
           FinnLife.SetActive(false);
        }

        
        if(BubblegumHealth < 240 && BubblegumHealth > 160){
           BubbleLife2.GetComponent<ParticleSystem>().Play();
        }
        if(BubblegumHealth < 160 && BubblegumHealth > 80){
           BubbleLife2.SetActive(false);
           BubbleLife1.GetComponent<ParticleSystem>().Play();
        }
        if(BubblegumHealth < 80 && BubblegumHealth > 0){
           BubbleLife1.SetActive(false);
           BubbleLife.GetComponent<ParticleSystem>().Play();
        }
        if(BubblegumHealth <= 0){
           BubbleLife.SetActive(false);
        }


        //Base States Null
         PState = PlayerState.None;
         CState = CharacterState.None;
         HState = HurtState.None;



//if (Character Selected){If keypress{animate your player character} Run specific control script, Establish character state}
if(PlayerMoveScript.Index ==1){
     PState = PlayerState.FinnIdle;
    
    //Switch Statement
    if (Keyboard.current.spaceKey.isPressed)
        {
            PState = PlayerState.FinnJumping;
            Debug.Log("Finn SpaceBar was pressed!");
        }
        if(Keyboard.current.wKey.isPressed){
             PState = PlayerState.FinnWalking;
        }
        if(Keyboard.current.sKey.isPressed){
             PState = PlayerState.FinnWalking;
        }
        if(Keyboard.current.aKey.isPressed){
             PState = PlayerState.FinnWalking;
        }
        if(Keyboard.current.dKey.isPressed){
             PState = PlayerState.FinnWalking;
        }
            if(Mouse.current.leftButton.isPressed){
                PState = PlayerState.FinnAttack1;
            }
            if(Mouse.current.rightButton.isPressed){
                PState = PlayerState.FinnAttack2;
            }
        FinnsControls();
        CState = CharacterState.Finn;
}
if(PlayerMoveScript.Index ==0){
     PState = PlayerState.BubbleGumIdle;
    //Switch Statement
    if (Keyboard.current.spaceKey.isPressed)
        {
            PState = PlayerState.BubbleGumJumping;
            Debug.Log("Bubblegum SpaceBar was pressed!");
        }
        if(Keyboard.current.wKey.isPressed){
             PState = PlayerState.BubbleGumWalking;
        }
        if(Keyboard.current.sKey.isPressed){
             PState = PlayerState.BubbleGumWalking;
        }
        if(Keyboard.current.aKey.isPressed){
             PState = PlayerState.BubbleGumWalking;
        }
        if(Keyboard.current.dKey.isPressed){
             PState = PlayerState.BubbleGumWalking;
        }
         if(Mouse.current.leftButton.isPressed){
                PState = PlayerState.BubbleGumAttack1;
            }
            if(Mouse.current.rightButton.isPressed){
                PState = PlayerState.BubbleGumAttack2;
            }
         BubbleGumsControls();
         Debug.Log("BubbleGum Controls");
          CState = CharacterState.BubbleGum;
}
if(EnemyAi.CharacterHurt ==  true){
   HState = HurtState.Hurt;
}
        SetState(s);
        SetState(c);
        SetState(h);

HeartParticleFunc();   
}
    public void HeartParticleFunc(){
        Debug.Log("HeartPart");
        if(FParticleCount == 1){
            Debug.Log("FPart1");
            FinnLife2.GetComponent<ParticleSystem>().Play();
        }
        if(FParticleCount == 2){
            Debug.Log("FPart2");
            FinnLife1.GetComponent<ParticleSystem>().Play();
        }
        if(FParticleCount == 3){
            Debug.Log("FPart3");
            FinnLife.GetComponent<ParticleSystem>().Play();
        }
    }
    //Referencing Mishas Code
    public void SetState(PlayerState s)
    {
        Debug.Log("SetState is running");
        if(PState == PlayerState.FinnIdle)
        {
            AnimationCurrent.Play("FinnIdle");
            FinnIsAttacking = false;
            AnimationCurrent.SetBool("FisRunning", false);
             AnimationCurrent.SetBool("FisJumping", false);
              AnimationCurrent.SetBool("FisAttack1", false);
              AnimationCurrent.SetBool("FisAttack2", false);
        }
        if (PState == PlayerState.FinnWalking)
        {
            AnimationCurrent.Play("FinnWalking");
            FinnIsAttacking = false;
             AnimationCurrent.SetBool("FisRunning", true);
             AnimationCurrent.SetBool("FisJumping", false);
              AnimationCurrent.SetBool("FisAttack1", false);
              AnimationCurrent.SetBool("FisAttack2", false);
        }
        if (PState == PlayerState.FinnJumping)
        {
            AnimationCurrent.Play("FinnJumping");
            FinnIsAttacking = false;
            AnimationCurrent.SetTrigger("FJumping");
               AnimationCurrent.SetBool("FisRunning", false);
             AnimationCurrent.SetBool("FisJumping", true);
              AnimationCurrent.SetBool("FisAttack1", false);
              AnimationCurrent.SetBool("FisAttack2", false);
        }
        if (PState == PlayerState.FinnAttack1)
        {
            AnimationCurrent.Play("FinnAttack1");
            FinnIsAttacking = true;
             AnimationCurrent.SetBool("FisRunning", false);
             AnimationCurrent.SetBool("FisJumping", false);
             AnimationCurrent.SetBool("FisAttack1", true);
             AnimationCurrent.SetBool("FisAttack2", false);
        }
        if (PState == PlayerState.FinnAttack2)
        {
            AnimationCurrent.Play("FinnAttack1");
            FinnIsAttacking = true;
             AnimationCurrent.SetBool("FisRunning", false);
             AnimationCurrent.SetBool("FisJumping", false);
             AnimationCurrent.SetBool("FisAttack1", false);
             AnimationCurrent.SetBool("FisAttack2", true);
        }
         if(PState == PlayerState.BubbleGumIdle)
        {
            AnimationCurrent.Play("BubbleGumIdle");
            BubbleIsAttacking = false;
            AnimationCurrent.SetBool("BisRunning", false);
             AnimationCurrent.SetBool("BisJumping", false);
              AnimationCurrent.SetBool("BisAttack1", false);
              AnimationCurrent.SetBool("BisAttack2", false);
        }
        if (PState == PlayerState.BubbleGumWalking)
        {
            AnimationCurrent.Play("BubbleGumWalking");
            BubbleIsAttacking = false;
            AnimationCurrent.SetBool("BisRunning", true);
             AnimationCurrent.SetBool("BisJumping", false);
              AnimationCurrent.SetBool("BisAttack1", false);
              AnimationCurrent.SetBool("BisAttack2", false);
        }
        if (PState == PlayerState.BubbleGumJumping)
        {
            AnimationCurrent.Play("BubbleGumJumping");
            BubbleIsAttacking = false;
            AnimationCurrent.SetBool("BisRunning", false);
             AnimationCurrent.SetBool("BisJumping", true);
              AnimationCurrent.SetBool("BisAttack1", false);
              AnimationCurrent.SetBool("BisAttack2", false);
        }
         if (PState == PlayerState.BubbleGumAttack1)
        {
            AnimationCurrent.Play("BubbleGumAttack1");
            BubbleIsAttacking = true;
             AnimationCurrent.SetBool("BisRunning", false);
             AnimationCurrent.SetBool("BisJumping", false);
             AnimationCurrent.SetBool("BisAttack1", true);
             AnimationCurrent.SetBool("BisAttack2", false);
        }
        if (PState == PlayerState.BubbleGumAttack2)
        {
            AnimationCurrent.Play("BubbleGumAttack2");
            BubbleIsAttacking = true;
             AnimationCurrent.SetBool("BisRunning", false);
             AnimationCurrent.SetBool("BisJumping", false);
             AnimationCurrent.SetBool("BisAttack1", false);
             AnimationCurrent.SetBool("BisAttack2", true);
        }
    }

    public void SetState(CharacterState c)
    {
        //NPC Behavior
        if (CState == CharacterState.Finn)
        { 
            BubblegumAI.isStopped = false;
            FinnAI.isStopped = true;
            BubblegumAI.SetDestination(TargetObject.transform.position);
            //If Target object is xyz far away
            if(NPCAnimationTimer < 20.0f ){
                AnimationCurrent.Play("BubbleGumWalking");
                AnimationCurrent.SetBool("BisRunning", true);
                AnimationCurrent.SetBool("BisJumping", false);
                AnimationCurrent.SetBool("BisAttack1", false);
                AnimationCurrent.SetBool("BisAttack2", false);
            }
            //if raycast is under a certain amount of distance do this.
            if(NPCAnimationTimer > 20.0f && NPCAnimationTimer < 30.0f){
             //when distance is closed play xyz for xyz time
                AnimationCurrent.Play("BubbleGumAttack1");
                AnimationCurrent.SetBool("BisRunning", false);
                AnimationCurrent.SetBool("BisJumping", false);
                AnimationCurrent.SetBool("BisAttack1", true);
                AnimationCurrent.SetBool("BisAttack2", false);
            }
            if(NPCAnimationTimer > 30.0f && NPCAnimationTimer < 40.0f){
             //Then play xyz animation 
                AnimationCurrent.Play("BubbleGumAttack2");
                AnimationCurrent.SetBool("BisRunning", false);
                AnimationCurrent.SetBool("BisJumping", false);
                AnimationCurrent.SetBool("BisAttack1", false);
                AnimationCurrent.SetBool("BisAttack2", true);
            }


        }
        if (CState == CharacterState.Jake)
        {
           // AnimationCurrent.Play("Walking");
        }
        if (CState == CharacterState.BubbleGum)
        {
            BubblegumAI.isStopped = true;
            FinnAI.isStopped = false;
            FinnAI.SetDestination(TargetObject.transform.position);
            //If Target object is xyz far away
            if(NPCAnimationTimer < 20.0f ){
                AnimationCurrent.Play("FinnWalking");
                AnimationCurrent.SetBool("FisRunning", true);
                AnimationCurrent.SetBool("FisJumping", false);
                AnimationCurrent.SetBool("FisAttack1", false);
                AnimationCurrent.SetBool("FisAttack2", false);
            }

            if(NPCAnimationTimer > 20.0f && NPCAnimationTimer < 30.0f){
             //when distance is closed play xyz for xyz time
                AnimationCurrent.Play("FinnAttack1");
                FinnIsAttacking = true;
                AnimationCurrent.SetBool("FisRunning", false);
                AnimationCurrent.SetBool("FisJumping", false);
                AnimationCurrent.SetBool("FisAttack1", true);
                AnimationCurrent.SetBool("FisAttack2", false);
            }
            if(NPCAnimationTimer > 30.0f && NPCAnimationTimer < 40.0f){
             //Then play xyz animation 
                AnimationCurrent.Play("FinnAttack2");
                FinnIsAttacking = true;
                AnimationCurrent.SetBool("FisRunning", false);
                AnimationCurrent.SetBool("FisJumping", false);
                AnimationCurrent.SetBool("FisAttack1", false);
                AnimationCurrent.SetBool("FisAttack2", true);
            }
        }
        if (CState == CharacterState.IceKing)
        {
           //AnimationCurrent.Play("SwordSwipe");
        }
    }
    void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Enemy")){
            Debug.Log("Collided with enemy");
            collision.gameObject.transform.position -= transform.forward * 10;

            if(FinnIsAttacking == true || BubbleIsAttacking == true){
                if(collision.gameObject.TryGetComponent<EnemyAiScript>(out EnemyAiScript Enemy)){
                   Enemy.Health -= 10; 
                }
            Debug.Log("You hit the enemy!");
        }
        }

    }
    
    public void SetState(HurtState h){
        if(HState == HurtState.Hurt){
            //int Timer = 10;
            //Timer -= Time.deltaTime;
            //if(Timer % 2 == 0){
            //} else {PlayerMaterial = CharacterMaterial}
            //Figureout which player is being played
            // PlayerMaterials = HurtMaterial;
            //if()
        }
    }
    //Append a state for each different character?
    //Basic Player State
    public enum PlayerState
    {
        None = 0,
        FinnIdle = 1,
        JakeIdle = 2,
        BubbleGumIdle = 3,
        IceKingIdle = 4,
        FinnWalking = 5,
        JakeWalking = 6,
        BubbleGumWalking = 7,
        IceKingWalking = 8,
        FinnJumping = 9,
        JakeJumping = 10,
        BubbleGumJumping = 11,
        IceKingJumping = 12,
        FinnStunned = 13,
        JakeStunned = 14,
        BubbleGumStunned = 15,
        IceKingStunned = 16,

        FinnAttack1 = 17,
        FinnAttack2 = 18,

        BubbleGumAttack1 = 19,
        BubbleGumAttack2 = 20,
    }
    //Specialized PlayerState
    public enum CharacterState
    {
        None = 0,
        Finn = 1,
        Jake = 2,
        BubbleGum = 3,
        IceKing = 4,

    }

    public enum HurtState
    {
        None = 0,
        Hurt = 1,
    }

    public void FinnsControls()
    {
        Atk = 10;
        Def = 10;
        Spd = 10;

        FinnsHealth = FinnsHealth;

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

        BubblegumHealth = BubblegumHealth;

        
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
        
        BubblegumHealth = BubblegumHealth;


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
    }
 //
// Form
// if player state == finn and hes Jumping ()-> do this play xyz controlls
 
}
