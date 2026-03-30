using System;
using UnityEngine;

namespace iLogosEditor.HitboxEditor
{
    [Serializable]
    public struct Hitbox
    {
        public Vector2 Center;
        public Vector2 Size;
    }

    [Serializable]
    public struct HitboxRecord
    {
        public float FromTime;
        public float ToTime;
        public Hitbox Data;
    }
}