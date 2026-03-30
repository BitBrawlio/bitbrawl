using Photon.Deterministic;
using System;
using UnityEngine;
using UnityEditor;
using System.Linq;

public class LightAttackDataEditor : EditorWindow
{
  public string path = "DB/Characters/";
  
  [MenuItem("BitBrawl/LightAttack", priority = 10060)]
  protected static void ShowMenuItem()
  {
    LightAttackDataEditor window = GetWindow(typeof(LightAttackDataEditor), false, "Light Attack Window", true) as LightAttackDataEditor;
  }

  void OnGUI()
  {
    GUILayout.Label("LightAttack", EditorStyles.boldLabel);
    path = EditorGUILayout.TextField("Path to folder", path);

    if (GUILayout.Button("Run"))
    {
      Execute(this);
    }
  }

  static void Execute(LightAttackDataEditor window)
  {
    var attackActionAssets = Resources.LoadAll<AttackActionAsset>(window.path).ToList();

    Debug.Log("Execute AttackDataEditor");
    
    foreach (var attackActionAsset in attackActionAssets)
    {
      if (attackActionAsset.Settings.HitEffects.Damage > FP._0)
      {
        if (attackActionAsset.name.Equals("LightAttack1") || attackActionAsset.name.Equals("LightAttack2"))
        {
          attackActionAsset.Settings.AdditionalTimeToContinueCombo = FP.FromFloat_UNSAFE(2.5f);
          EditorUtility.SetDirty(attackActionAsset);
        }
      }
    }
    
    // Save the changes and refresh the editor
    AssetDatabase.SaveAssets();
    AssetDatabase.Refresh();
  }
}