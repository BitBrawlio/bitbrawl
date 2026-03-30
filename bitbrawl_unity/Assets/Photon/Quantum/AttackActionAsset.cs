using System;
using Newtonsoft.Json;
using Photon.Deterministic;
using Quantum;
using UnityEngine;

public partial class AttackActionAsset
{
    [SerializeField] 
    private TextAsset _hitboxAsset;

    private void OnValidate()
    {
        if (_hitboxAsset != null)
        {
            var text = _hitboxAsset.text;
            var hitboxesArr = JsonConvert.DeserializeObject<HitboxRecordUnity[]>(text);

            if (hitboxesArr != null)
            {
                Settings.Hitboxes.Hitboxes = new HitboxRecord[hitboxesArr.Length];

                for (var i = 0; i < hitboxesArr.Length; i++)
                {
                    var hitbox = new HitboxRecord();
                    hitbox.Data = new Hitbox();

                    var newHitbox = hitboxesArr[i];

                    hitbox.Data.Center = newHitbox.Data.Center.ToFPVector2();
                    hitbox.Data.Size = newHitbox.Data.Size.ToFPVector2();
                    hitbox.FromTime = FP.FromFloat_UNSAFE(newHitbox.FromTime);
                    hitbox.ToTime = FP.FromFloat_UNSAFE(newHitbox.ToTime);

                    Settings.Hitboxes.Hitboxes[i] = hitbox;
                }
            }
        }
    }

    [Serializable]
    public class HitboxRecordUnity
    {
        [Range(0, 1)] public float FromTime;

        [Range(0, 1)] public float ToTime;

        public HitboxUnity Data;
    }

    [Serializable]
    public class HitboxUnity
    {
        public Vector2 Center;
        public Vector2 Size;
    }
}