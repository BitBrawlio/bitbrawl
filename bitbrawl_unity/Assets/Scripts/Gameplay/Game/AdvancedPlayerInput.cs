using Cinemachine;
using Gameplay.Game.Player;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAdvancedInput
{
    public bool lightAttackPressed = false;
    public bool heavyAttackPressed = false;
    public bool specialAttackPressed = false;
    public bool jumpPressed = false;
    public bool dashPressed = false;
    public float movement = 0;
    public float verticalMovement;
    public float horizontalMovement = 0;

    public static Dictionary<string, KeyCode> KeyboardInputMapping = new Dictionary<string, KeyCode>();

    public PlayerAdvancedInput() {
        
    }
   
    public KeyCode GetKeyCodeFromKey(string key)
    {
        return KeyboardInputMapping[key];
    }
    public void SetKeyCodeIntoKeymap(string key, KeyCode keyCode)
    {
        KeyboardInputMapping[key] = keyCode;
        PlayerPrefs.SetString(key, keyCode.ToString());
    }
    private static PlayerAdvancedInput instance = null;
    public static PlayerAdvancedInput Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new PlayerAdvancedInput();
               
                KeyCode upKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("UpKey" , "UpArrow"));
                KeyboardInputMapping.Add("UpKey", upKey);

                KeyCode downKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("DownKey", "DownArrow"));
                KeyboardInputMapping.Add("DownKey", downKey);
                
                KeyCode rightKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("RightKey", "RightArrow"));
                KeyboardInputMapping.Add("RightKey", rightKey);

                KeyCode leftKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("LeftKey", "LeftArrow"));
                KeyboardInputMapping.Add("LeftKey", leftKey);

                KeyCode lightAttackKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("LightAttackKey", "Z"));
                KeyboardInputMapping.Add("LightAttackKey", lightAttackKey);

                KeyCode heavyAttackKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("HeavyAttackKey", "X"));
                KeyboardInputMapping.Add("HeavyAttackKey", heavyAttackKey);

                KeyCode specialAttackKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("SpecialAttackKey", "R"));
                KeyboardInputMapping.Add("SpecialAttackKey", specialAttackKey);

                KeyCode jumpKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("JumpKey", "Space"));
                KeyboardInputMapping.Add("JumpKey", jumpKey);

                KeyCode dashKey = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("DashKey", "LeftShift"));
                KeyboardInputMapping.Add("DashKey", dashKey);
            }
            return instance;
        }
    }
    public float GetHorizontalMovement()
    {
        float moveX = 0;
        if(GetKey(KeyboardInputMapping["RightKey"]))
        {
            moveX = 1;
        }
        else if (GetKey(KeyboardInputMapping["LeftKey"]))
        {
            moveX = -1;
        }

        return moveX;
    }

    public float GetVerticalMovement()
    {
        float moveY = 0;
        if (GetKey(KeyboardInputMapping["UpKey"]))
        {
            moveY = 1;
        }
        else if (GetKey(KeyboardInputMapping["DownKey"]))
        {
            moveY = -1;
        }

        return moveY;
    }
    public bool GetKeyDownFromInput(string key)
    {
        
        return false;
    }
    public bool GetKeyDown(UnityEngine.KeyCode keyCode)
    {
        return (UnityEngine.Input.GetKeyDown(keyCode));
    }
    public bool GetKey(UnityEngine.KeyCode keyCode)
    {
        return (UnityEngine.Input.GetKey(keyCode));
    }

    public bool JumpPressed()
    {
        if (jumpPressed)
        {
            jumpPressed = false;
            return true;
        }
        return GetKeyDown(KeyboardInputMapping["JumpKey"]) || GetKeyDown(KeyCode.Joystick1Button0);
    }

    public bool DashPressed()
    {
        if (dashPressed)
        {
            dashPressed = false;
            return true;
        }
        return GetKeyDown(KeyboardInputMapping["DashKey"]) || GetKeyDown(KeyCode.Joystick1Button4) || GetKeyDown(KeyCode.Joystick1Button5) || (Input.GetAxis("9th Axis") > 0.05f) || (Input.GetAxis("10th Axis") > 0.05f);
    }
    public bool LightAttackPressed()
    {
        if(lightAttackPressed)
        {
            lightAttackPressed = false;
            return true;
        }
        return GetKeyDown(KeyboardInputMapping["LightAttackKey"]) || GetKeyDown(KeyCode.Joystick1Button2);
    }

    public bool HeavyAttackPressed()
    {
        if (heavyAttackPressed)
        {
            heavyAttackPressed = false;
            return true;
        }
        return GetKeyDown(KeyboardInputMapping["HeavyAttackKey"]) || GetKeyDown(KeyCode.Joystick1Button3);
    }

    public bool SpecialAttackPressed()
    {
        if (specialAttackPressed)
        {
            specialAttackPressed = false;
            return true;
        }
        return GetKeyDown(KeyboardInputMapping["SpecialAttackKey"]) || GetKeyDown(KeyCode.Joystick1Button1);
    }

}