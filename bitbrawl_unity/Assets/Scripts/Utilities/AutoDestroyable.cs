using UnityEngine;

public class AutoDestroyable : MonoBehaviour
{
    [SerializeField] 
    private float _delay;
    
    void Start()
    {
        Destroy(gameObject,_delay);
    }
}
