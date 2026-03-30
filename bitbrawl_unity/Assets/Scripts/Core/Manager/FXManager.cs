using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Photon.Deterministic;
using Quantum;
using UnityEngine;
using Zenject;

namespace Core.Manager
{
    [CreateAssetMenu(menuName = "FXManagerData")]
    public class FXManager : ScriptableObject
    {
        [SerializeField] private List<FXData> _vfxDatas = new List<FXData>();
        [SerializeField] private List<FXData> _sfxDatas = new List<FXData>();

        public GameObject VFXFromGuid(AssetGuid guid)
        {
            return ObjectFromGuid(guid, _vfxDatas);
        }
        public GameObject SfxFromGuid(AssetGuid guid)
        {
            return ObjectFromGuid(guid, _sfxDatas);
        }
    
        public GameObject VFXFromAssetRef(AssetRef reference)
        {
            return ObjectFromAssetRef(reference, _vfxDatas);
        }
        public GameObject SfxFromAssetRef(AssetRef reference)
        {
            return ObjectFromAssetRef(reference, _sfxDatas);
        }

        private GameObject ObjectFromGuid(AssetGuid guid, List<FXData> list)
        {
            var ret = list.Find((data => data.Guid.Equals(guid)));
            if (ret != null)
            {
                return ret.Prefab;
            }

            return null;
        }

        private GameObject ObjectFromAssetRef(AssetRef reference, List<FXData> list)
        {
            var ret = list.Find((data => data.AssetRef.Equals(reference)));
            if (ret != null)
            {
                return ret.Prefab;
            }

            return null;
        }
    }

    [Serializable]
    public class FXData
    {
        public AssetGuid Guid;
        public GameObject Prefab;
        public AssetRef AssetRef;
    }
}