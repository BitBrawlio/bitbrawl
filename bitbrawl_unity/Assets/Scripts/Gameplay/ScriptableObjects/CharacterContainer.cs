using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace Gameplay.ScriptableObjects
{
    public interface ICharactersRepository
    {
        public IEnumerable<CharacterContainer> GetAll();
        public CharacterContainer GetCharacterById(int id);
        public CharacterContainer GetCharacterByName(string name);
    }

    [Serializable]
    public class CharacterContainer
    {
        public string Name;
        public SkeletonDataAsset SkeletonData;
        public Sprite Icon;
        public Sprite IconSmall;
    }
}