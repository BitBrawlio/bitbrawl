using UnityEngine;
using ObjectPooling;

namespace VFXSystem
{
    /// <summary>
    /// component to put in vfx gameobject to make them automatically deactivate and return to objectpool after last particle duration + last particle lifetime
    /// </summary>
    public class VFXLimitDestroyer : MonoBehaviour
    {
        public float lifeLimit;
        private float durationRemaining;

        private void OnEnable()
        {
            durationRemaining = lifeLimit;
        }

        void Update()
        {
            if (gameObject.activeInHierarchy)
            {
                durationRemaining -= Time.deltaTime;
                if (durationRemaining <= 0)
                {
                    ObjectPools.Instance.DeactivateObject(gameObject);
                }
            }
        }
    }
}
