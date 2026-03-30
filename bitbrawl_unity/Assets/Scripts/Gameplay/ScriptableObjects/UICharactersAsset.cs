using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Gameplay.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CharactersContainer", order = 1)]
    public class UICharactersAsset : SerializedScriptableObject, ICharactersRepository
    {
        [SerializeField]
        private List<CharacterContainer> _characters;

        public IEnumerable<CharacterContainer> GetAll()
        {
            return _characters.ToList();
        }

        public CharacterContainer GetCharacterById(int id)
        {
            return _characters[id];
        }

        public CharacterContainer GetCharacterByName(string characterName)
        {
            return _characters.FirstOrDefault(x => x.Name == characterName);
        }
    }
}