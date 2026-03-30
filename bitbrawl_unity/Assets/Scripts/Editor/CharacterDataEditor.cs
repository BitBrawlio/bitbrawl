using Photon.Deterministic;
using System;
using UnityEngine;
using UnityEditor;
using System.Linq;

public class CharacterDataEditor : EditorWindow
{
  public string path = "DB/Characters/";
  public float maxAcceleration = 500f;
  public float maxAirAcceleration = 180f;

  [MenuItem("BitBrawl/Character", priority = 10070)]
  protected static void ShowMenuItem()
  {
    CharacterDataEditor window = GetWindow(typeof(CharacterDataEditor), false, "Character window", true) as CharacterDataEditor;
  }

  void OnGUI()
  {
    GUILayout.Label("Edit values of all characters at once", EditorStyles.boldLabel);
    path = EditorGUILayout.TextField("Path to folder", path);
    maxAcceleration = EditorGUILayout.FloatField("Max Acceleration", maxAcceleration);
    maxAirAcceleration = EditorGUILayout.FloatField("Max Air Acceleration", maxAirAcceleration);

    if (GUILayout.Button("Run"))
    {
      Execute(this);
    }
  }

  static void Execute(CharacterDataEditor window)
  {
    var assets = Resources.LoadAll<PlayerDataAsset>(window.path).ToList();

    foreach (var asset in assets)
    {
      asset.Settings.Move.MaxAcceleration = FP.FromFloat_UNSAFE(window.maxAcceleration);
      asset.Settings.Move.MaxAirAcceleration = FP.FromFloat_UNSAFE(window.maxAirAcceleration);

      EditorUtility.SetDirty(asset);
    }


    // Save the changes and refresh the editor
    AssetDatabase.SaveAssets();
    AssetDatabase.Refresh();
  }
}