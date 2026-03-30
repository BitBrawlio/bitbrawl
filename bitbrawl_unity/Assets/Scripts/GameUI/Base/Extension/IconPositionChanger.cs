using System;
using UnityEngine;
using UnityEngine.UI;

public class IconPositionChanger : MonoBehaviour
{
    private Sprite _sprite;
    private void Start()
    {
        Invoke(nameof(SetPositionByIcon),3f);
        SetPositionByIcon();
    }

    private void SetPositionByIcon()
    {
        _sprite = GetComponent<Image>().sprite;
        var transform1 = transform;
        
        transform1.localPosition = _sprite.name switch
        {
            "Ghule" => new Vector3(129f, -338f, 0f),
            "Dynasty" => new Vector3(44f, -338f, 0f),
            "Nedunia" => new Vector3(205f, -338f, 0f),
            "Underground" => new Vector3(196f, -310.9f, 0f),
            _ => transform1.localPosition
        };
    }
}
