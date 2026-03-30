using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GUIProgressHandlerComponent : MonoBehaviour
{
    public abstract void OnPreProgress();
    public abstract void OnInProgress();
    public abstract void OnPostProgress();
}
