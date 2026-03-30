using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ObjectPooling
{
    /// <summary>
    /// pools of multiple instantiated and pooled objects disabled in the scene, to use quickly without needing to re-instantiate and destroy
    /// </summary>
    /// all object pools are automatically expanding if needed, put this in a gameobject that stays during the gameplay where the pools are neede
    public class ObjectPools : MonoBehaviour
    {
        public static ObjectPools Instance { get; private set; }

        public bool initializeOnStart = true;
        public List<ObjectPoolConfig> initialPools;

        private Dictionary<string, RuntimeObjectPool> runtimePools;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
            }
        }

        private void Start()
        {
            if (initializeOnStart)
                InitializePools();
        }

        public void InitializePools()
        {
            if (runtimePools != null) DestroyPools();
            runtimePools = new Dictionary<string, RuntimeObjectPool>();

            for (int i = 0; i < initialPools.Count; i++)
            {
                CreateNewPool(initialPools[i]);
            }
        }

        /// <summary>
        /// destroy all instantiated pooledobjects
        /// </summary>
        private void DestroyPools()
        {
            foreach (KeyValuePair<string, RuntimeObjectPool> pool in runtimePools)
            {
                for (int i = 0; i < pool.Value.pooledObject.Count; i++)
                {
                    Destroy(pool.Value.pooledObject[i]);
                }
                pool.Value.pooledObject.Clear();
            }
        }

        public void CreateNewPool(ObjectPoolConfig config)
        {
            RuntimeObjectPool newPool = new RuntimeObjectPool(config.prefab); 
            for (int i = 0; i < config.initialCount; i++)
            {
                GameObject newObject = Instantiate(newPool.prefab, transform);
                newObject.SetActive(false);
                newPool.pooledObject.Add(newObject);
            }
            runtimePools.Add(config.id, newPool);
        }

        /// <summary>
        /// get inactive (ready) gameobject in the pool with corresponding id, activate it, and return it
        /// </summary>
        /// <param name="id">the id for the objectpool</param>
        /// <param name="objTransform">the transform of activated object in world space, will be set before setting parent</param>
        /// <param name="parent">activated object will be set as the child of this parent in scene hierarchy</param>
        /// <returns>the activated object from pool</returns>
        public GameObject ActivateObject(string id, Transform objTransform, Transform parent = null)
        {
            RuntimeObjectPool pool;
            if(runtimePools.TryGetValue(id, out pool))
            {
                for (int i = 0; i < pool.pooledObject.Count; i++)
                {
                    if (!pool.pooledObject[i].activeInHierarchy)
                    {
                        pool.pooledObject[i].transform.position = objTransform.position;
                        //pool.pooledObject[i].transform.rotation = objTransform.rotation;
                        pool.pooledObject[i].transform.localScale = objTransform.localScale; //Debug.Log("scale " + pool.pooledObject[i].transform.localScale);
                        pool.pooledObject[i].transform.SetParent(parent != null ? parent : transform); //Debug.Log("scale 2" + pool.pooledObject[i].transform.localScale);
                        pool.pooledObject[i].SetActive(true);
                        return pool.pooledObject[i];
                    }
                }
                //inactive (ready to use) gameobject not found, instantiate new and expand the pool
                GameObject newObject = Instantiate(pool.prefab, parent != null ? parent : transform);
                pool.pooledObject.Add(newObject);
                return newObject;
            }
            else
            {
                Debug.LogWarning("object pool not found " + id);
                return null;
            }
        }

        public void DeactivateObject(GameObject deactivatedObject)
        {
            if(deactivatedObject.transform.parent != transform)
            {
                deactivatedObject.transform.SetParent(transform);
            }
            deactivatedObject.SetActive(false);
        }
    }

    [System.Serializable]
    public class ObjectPoolConfig
    {
        public string id;
        public GameObject prefab;
        public int initialCount;
    }

    public class RuntimeObjectPool
    {
        public GameObject prefab;
        public List<GameObject> pooledObject;

        public RuntimeObjectPool(GameObject _prefab)
        {
            prefab = _prefab;
            pooledObject = new List<GameObject>();
        }
    }
}