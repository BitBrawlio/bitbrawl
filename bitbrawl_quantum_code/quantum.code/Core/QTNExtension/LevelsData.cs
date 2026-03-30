using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class LevelData
    {
        public string Name;
        public AssetRefMap Map;
        public FPBounds2 MapBounds;
        public FP MaxOrthoSize;
        public SpawnData[] SpawnDatas;
        public TwoVsTwoSpawnData TwoVsTwoSpawnData;
        public SFX Sfx;

        [Serializable]
        public struct SFX
        {
            public AssetRefSoundClip Music;
            public AssetRefSoundClip Ambience;
        }
    }

    [Serializable]
    public class SpawnData
    {
        public FPVector2 Position;
        public bool IsFaceRight;
    }

    [Serializable]
    public class TwoVsTwoSpawnData
    {
        public SpawnData[] TeamA;
        public SpawnData[] TeamB;
    }
}