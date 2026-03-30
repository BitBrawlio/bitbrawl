using Quantum;
using UnityEngine;

public class AIPlayerController : MonoBehaviour
{
   private GameObject _player;
   
   private Transform _aiPlayer;
   private Transform _mainPlayer;

   private bool _isInitialized;
   private bool _isJumped;
   private bool _isRoaming;
   private bool _isRoamingLeft;
   
   private const float AIAttackDistance = 3f;
   private const float AIJumpDistance = -5f;
   private const float MainPlayerGroundLimit = -3.5f;

    private bool attackCommandInvoked = false;
    private bool movementCommandInvoked = false;
    private bool movementSkillCommandInvoked = false;

    public float latestMovement = 0;
    private void Start()
   {
       if(AIMenuController.Instance.isAIBuild == false)
           Destroy(gameObject);
   }

   private unsafe void Update()
   {
       float randomMovementNumber = Random.Range(0.1f, 0.3f);
       float randomMovementSkillNumber = Random.Range(0.1f, 0.2f);
       float randomAttackNumber = Random.Range(0.2f, 0.6f);
       if (_isInitialized == false)
       {
           var allPlayers = FindObjectsOfType<CustomQuantumAnimator>();

           if (allPlayers.Length > 0)
           {
               foreach (var player in allPlayers)
               {
                   var playerEntityRef = player.GetComponent<EntityView>().EntityRef;
                   var playerId = QuantumRunner.Default.Game.Frames.Verified.Unsafe.GetPointer<PlayerLink>(playerEntityRef);
                   var isLocalPlayer = QuantumRunner.Default.Game.PlayerIsLocal(playerId->Player);

                   if (isLocalPlayer == false)
                   {
                       _mainPlayer = player.transform;
                   }
                   else
                   {
                       _aiPlayer = player.transform;
                   }
               }

               _isInitialized = true;

               var mobileInputListener = FindObjectOfType<MobileGameInputListener>();
               mobileInputListener.isConnectedWithAI = true;
           }
       }
       else
       {
           var mainPlayerDistance = _aiPlayer.position - _mainPlayer.position;

           print($"Player Distance is {mainPlayerDistance}");
           print($"Main Player Position {_mainPlayer.position}");
            if (_mainPlayer.position.y > MainPlayerGroundLimit)
            {
                if (_isRoaming)
                {
                    if (_isRoamingLeft)
                    {
                        if(latestMovement == 1)
                        {
                            AIMoveLeft();
                            //Invoke(nameof(AIMoveLeft), randomMovementNumber);
                        }
                        else
                        {
                            AIMoveLeft();
                        }
                        if (mainPlayerDistance.x > 3)
                        {
                            Invoke(nameof(AIDash), randomMovementSkillNumber);
                            Invoke(nameof(ResetMovementSkillCommandInvoked), randomMovementSkillNumber + 0.15f);
                            //AIDash();
                        }
                    }
                    else
                    {
                        if (latestMovement == -1)
                        {
                            AIMoveRight();
                            //Invoke(nameof(AIMoveRight), randomMovementNumber);
                        }
                        else
                        {
                            AIMoveRight();
                        }
                        //AIMoveRight();
                        //Invoke(nameof(AIMoveRight), randomNumber);
                        //Invoke(nameof(ResetMovementCommandInvoked), randomNumber + 0.1f);
                        if (mainPlayerDistance.x > 3)
                        {
                            Invoke(nameof(AIDash), randomMovementSkillNumber);
                            Invoke(nameof(ResetMovementSkillCommandInvoked), randomMovementSkillNumber + 0.17f);
                            //AIDash();
                        }
                    }
                    return;
                }

                if (mainPlayerDistance.y < AIJumpDistance)
                {
                    if (_isJumped == false)
                    {
                        _isJumped = true;
                        Invoke(nameof(ResetIsJumped), 0.15f);
                        AIJump();
                    }
                }

                if (mainPlayerDistance.x > 0f)
                {
                    if (mainPlayerDistance.x > AIAttackDistance)
                    {
                        if (latestMovement == 1)
                        {
                            AIMoveLeft();
                            //Invoke(nameof(AIMoveLeft), randomMovementNumber);
                        }
                        else
                        {
                            AIMoveLeft();
                        }
                        //AIMoveLeft();
                        //Invoke(nameof(AIMoveLeft), randomNumber);
                        //Invoke(nameof(ResetAttackCommandInvoked), randomNumber + 0.1f);
                        if (mainPlayerDistance.x > 3)
                        {
                            //AIDash();
                            Invoke(nameof(AIDash), randomMovementSkillNumber);
                            Invoke(nameof(ResetAttackCommandInvoked), randomMovementSkillNumber + 0.1f);
                        }
                    }
                    else
                    {
                        AIAttackLogic();
                        //Invoke(nameof(AIAttackLogic), randomAttackNumber);
                        Invoke(nameof(ResetAttackCommandInvoked), randomAttackNumber + 0.1f);
                    }
                }
                else
                {
                    if (mainPlayerDistance.x < -AIAttackDistance)
                    {
                        if (latestMovement == -1)
                        {
                            AIMoveRight();
                            //Invoke(nameof(AIMoveRight), randomMovementNumber);
                        }
                        else
                        {
                            AIMoveRight();
                        }
                    }
                    else
                    {
                        AIAttackLogic();
                        //Invoke(nameof(AIAttackLogic), randomAttackNumber);
                        Invoke(nameof(ResetAttackCommandInvoked), randomAttackNumber + 0.1f);
                    }
                }

            }
            else
            {
                AIStop();
            }
       }
   }

    private void AIDash()
    {
        if (!movementSkillCommandInvoked)
            PlayerAdvancedInput.Instance.dashPressed = true;
    }

   private void AIMoveLeft()
   {
      PlayerAdvancedInput.Instance.horizontalMovement = -1;
      latestMovement = -1;
   }

   private void AIMoveRight()
   {
      PlayerAdvancedInput.Instance.horizontalMovement = 1;
      latestMovement = 1;
   }

   private void AIStop()
   {
       PlayerAdvancedInput.Instance.horizontalMovement = 0;
   }

   private void AIJump()
   {
       PlayerAdvancedInput.Instance.jumpPressed = true;
   }

   private int _lightAttackCounter;
   private int _heavyAttackCounter;



   private void AIAttackLogic()
   {
       if (_lightAttackCounter++ < 10)
       {
           print("Doing Light Attack.");
           AILightAttack();

            if (_lightAttackCounter == 5)
            {
                AISpecialAttack();
            }
       }
       else
       {
           print("Doing Heavy Attack.");
           _lightAttackCounter = 0;
            AIHeavyAttack();
       }
   }

   private void AIRandomMovement(bool direction)
   {
       var randomNumber = Random.Range(0, 100);
       print($"Random Number is {randomNumber}");

       if (randomNumber > 95)
       {
           //_isRoaming = true;
           _isRoamingLeft = direction;
           Invoke(nameof(SetRoamingRight),0.5f);
           Invoke(nameof(TurnOffRoaming),2f);
       }

       if (randomNumber is > 40 and < 50)
       {
           AIJump();
       }
   }

   private void AILightAttack()
   {
        if (!attackCommandInvoked)
            PlayerAdvancedInput.Instance.lightAttackPressed = true;
   }

   private void AIHeavyAttack()
   {
        if (!attackCommandInvoked)
            PlayerAdvancedInput.Instance.heavyAttackPressed = true;
   }

   private void AISpecialAttack()
   {
        if (!attackCommandInvoked)
            PlayerAdvancedInput.Instance.specialAttackPressed = true;
   }

    private void ResetAttackCommandInvoked()
    {
        attackCommandInvoked = false;
    }
    private void ResetMovementCommandInvoked()
    {
        movementCommandInvoked = false;
    }
    private void ResetMovementSkillCommandInvoked()
    {
        movementSkillCommandInvoked = false;
    }

    private void ResetIsJumped()
   {
       _isJumped = false;
   }

   private void SetRoamingRight()
   {
        if (!attackCommandInvoked)
            _isRoamingLeft = !_isRoamingLeft;
   }

   private void TurnOffRoaming()
   {
        if (!attackCommandInvoked)
            _isRoaming = false;
   }
}