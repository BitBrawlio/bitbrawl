using Photon.Deterministic;
using UnityEngine;
using UnityEditor;
using System.Linq;

public class KnockbackDataEditor : EditorWindow
{
  public string path = "DB/Characters/Data/TaiyoAttacks";

  [MenuItem("BitBrawl/Knockback", priority = 10060)]
  protected static void ShowMenuItem()
  {
    KnockbackDataEditor window = GetWindow(typeof(KnockbackDataEditor), false, "Knockback window", true) as KnockbackDataEditor;
  }

  void OnGUI()
  {
    GUILayout.Label("Knockback", EditorStyles.boldLabel);
    path = EditorGUILayout.TextField("Path to folder", path);

    if (GUILayout.Button("Run"))
    {
      Execute(this);
    }
  }

  static void Execute(KnockbackDataEditor window)
  {
    var attackActionAssets = Resources.LoadAll<AttackActionAsset>(window.path).ToList();

    Debug.Log("Execute KnockbackDataEditor");
    
    foreach (var attackActionAsset in attackActionAssets)
    {
      if (attackActionAsset.Settings.HitEffects.Damage > FP._0)
      {
        // Light attacks
        
        if (attackActionAsset.name.Equals("LightAttack1"))
        {
          attackActionAsset.Settings.HitEffects.Damage = 7;
          attackActionAsset.Settings.HitEffects.StunDuration = FP.FromFloat_UNSAFE(0.8f);
        }
        else if (attackActionAsset.name.Equals("LightAttack2"))
        {
          attackActionAsset.Settings.HitEffects.Damage = 7;
          attackActionAsset.Settings.HitEffects.StunDuration = FP.FromFloat_UNSAFE(0.8f);
        }        
        else if (attackActionAsset.name.Equals("LightAttack3"))
        {
          attackActionAsset.Settings.HitEffects.Damage = 8;
        }
        
        // Exit condition for light attack 1 and 2
        if (attackActionAsset.name.Equals("LightAttack1") || attackActionAsset.name.Equals("LightAttack2"))
        {
          attackActionAsset.Settings.Knockback.Enabled = false;
          attackActionAsset.Settings.Knockback.KnockbackDirection = FPVector2.Zero;
          attackActionAsset.Settings.Knockback.KnockbackBase = FP._0;
          attackActionAsset.Settings.Knockback.KnockbackScale = FP._0;
          
          EditorUtility.SetDirty(attackActionAsset);
          
          continue;
        }
        
        // When reached here we can set knockback
        attackActionAsset.Settings.Knockback.Enabled = true;

        // Heavy (exit condition)
        if (attackActionAsset.name.Contains("Heavy"))
        {
          // Heavy Neutral
          if (attackActionAsset.name.Equals("HeavyAttackDasher"))
          {
            attackActionAsset.Settings.HitEffects.Damage = 12;
            attackActionAsset.Settings.Knockback.KnockbackBase = FP.FromFloat_UNSAFE(70f);
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.9f);
          }       
        
          // Heavy Side
          if (attackActionAsset.name.Equals("HeavyAttackSide"))
          {
            attackActionAsset.Settings.HitEffects.Damage = 11;
            attackActionAsset.Settings.Knockback.KnockbackBase = FP.FromFloat_UNSAFE(70f);
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.9f);
          }

          // Heavy Down
          if (attackActionAsset.name.Equals("HeavyAttackUppercute"))
          {
            attackActionAsset.Settings.HitEffects.Damage = 12;
            attackActionAsset.Settings.Knockback.KnockbackBase = FP.FromFloat_UNSAFE(40f);
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.9f);
          }
          
          EditorUtility.SetDirty(attackActionAsset);
          continue;
        }
        
        // Air attacks set attack damage generic
        if (attackActionAsset.name.Equals("AirAttackDown") || attackActionAsset.name.Equals("AirAttackSide") || attackActionAsset.name.Equals("AirAttackUp"))
        {
          attackActionAsset.Settings.Knockback.KnockbackBase = FP.FromFloat_UNSAFE(70f);
          attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.75f);
          attackActionAsset.Settings.HitEffects.Damage = 9;

          if (attackActionAsset.name.Equals("AirAttackSide"))
          {
            attackActionAsset.Settings.Knockback.KnockbackDirection = new FPVector2(FP.FromFloat_UNSAFE(1f), FP.FromFloat_UNSAFE(0.8f));
          }
          
          EditorUtility.SetDirty(attackActionAsset);
          continue;
        }
        
        // All other attacks below
        
        // Generic base attack for now
        attackActionAsset.Settings.Knockback.KnockbackBase = FP.FromFloat_UNSAFE(40f);
        
        // Set knockback to around 35 degrees
        if (attackActionAsset.Settings.Knockback.KnockbackDirection.X == FP._0 && attackActionAsset.Settings.Knockback.KnockbackDirection.Y == FP._0)
        {
          attackActionAsset.Settings.Knockback.KnockbackDirection = new FPVector2(FP.FromFloat_UNSAFE(1f), FP.FromFloat_UNSAFE(0.8f));
        }
        
        // Set knockback scale and base based on damage for now as a starting point
        switch (attackActionAsset.Settings.HitEffects.Damage)
        {
          case <= 4:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2.2f);
            break;
          case 5:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2.2f);
            break;
          case 6:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2.2f);
            break;
          case 7:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2.1f);
            break;
          case 8:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2.1f);
            break;
          case 9:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2.1f);
            break;
          case 10:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2f);
            break;
          case 11:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2f);
            break;
          case 12:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(2f);
            break;
          case 13:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.9f);
            break;
          case 14:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.9f);
            break;
          case 15:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.9f);
            break;
          case 16:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.8f);
            break;
          case 17:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.8f);
            break;
          case >= 18:
            attackActionAsset.Settings.Knockback.KnockbackScale = FP.FromFloat_UNSAFE(1.8f);
            break;
        }

        EditorUtility.SetDirty(attackActionAsset);
      }
    }
    
    // Save the changes and refresh the editor
    AssetDatabase.SaveAssets();
    AssetDatabase.Refresh();
  }
}