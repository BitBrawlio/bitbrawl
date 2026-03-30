using UnityEngine;

public class RotateCharacterButton : MonoBehaviour
{
    private void Start()
    {
       RotateCharacterButtonWithIndex();
    }

    private void RotateCharacterButtonWithIndex()
    {
        var currentIndex = transform.GetSiblingIndex();

        if (currentIndex > 2)
        {
            transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            transform.GetChild(0).localPosition = new Vector3(-298f, 0f, 0f);
        }
        else
        {
            //transform.localEulerAngles = new Vector3(0f, 0, 0f);
            //transform.GetChild(0).localPosition = new Vector3(-298f, 0f, 0f);
        }
    }
}
