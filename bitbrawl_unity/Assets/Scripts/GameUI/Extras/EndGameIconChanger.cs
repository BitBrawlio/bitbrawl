using UnityEngine;
using UnityEngine.UI;

public class EndGameIconChanger : MonoBehaviour
{
   [SerializeField] private Sprite[] endIcons;

   private void Start()
   {
      ChangeIconToEndIcon();
   }

   private void ChangeIconToEndIcon()
   {
        return;
      var currentSprite = GetComponent<Image>();
      Sprite newSprite = currentSprite.sprite;
      var currentIconName = GetComponent<Image>().sprite.name;
      
      if (currentIconName.Contains("Ghule") )
         newSprite = endIcons[0];
      else if (currentIconName.Contains("Nedunia"))
         newSprite = endIcons[1];
      else if (currentIconName.Contains("Dynasty"))
         newSprite = endIcons[2];
      else if (currentIconName.Contains("Underground") || currentIconName.Contains("Cyberpunk"))
         newSprite = endIcons[3];
        else if (currentIconName.Contains("Khamzat"))
            newSprite = endIcons[4];

        currentSprite.sprite = newSprite;

      Invoke(nameof(ChangeIconToEndIcon),0.1f);
   }
}
