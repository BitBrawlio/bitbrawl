using UnityEngine;

public class MobileGameInputListener : MonoBehaviour
{
    public Joystick joystick;
    public bool isConnectedWithAI;

    // Update is called once per frame
    void Update()
    {
        if (isConnectedWithAI == false)
        {
            PlayerAdvancedInput.Instance.horizontalMovement = joystick.Horizontal;
            PlayerAdvancedInput.Instance.verticalMovement = joystick.Vertical;
        }
    }

    public void LeftMovePressed()
    {
        PlayerAdvancedInput.Instance.movement = -1;
    }

    public void RightMovePressed()
    {
        PlayerAdvancedInput.Instance.movement = 1;
    }

    public void LightAttackPressed()
    {
        PlayerAdvancedInput.Instance.lightAttackPressed = true;
    }
    public void HeavyAttackPressed()
    {
        PlayerAdvancedInput.Instance.heavyAttackPressed = true;
    }
    public void SpecialAttackPressed()
    {
        PlayerAdvancedInput.Instance.specialAttackPressed = true;
    }
    public void DashPressed()
    {
        PlayerAdvancedInput.Instance.dashPressed = true;
    }
    public void JumpPressed()
    {
        PlayerAdvancedInput.Instance.jumpPressed = true;
    }
}
