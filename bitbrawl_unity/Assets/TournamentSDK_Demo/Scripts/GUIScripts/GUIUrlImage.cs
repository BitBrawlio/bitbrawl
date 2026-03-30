using Gimmebreak.Backbone.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GUIUrlImage : MonoBehaviour
{
    private Image image;
    private string loadedImageUrl;

    [SerializeField]
    private GameObject loadingIndicator = default;

    private void Awake()
    {
        this.image = GetComponent<Image>();
    }

    private IEnumerator LoadImageRoutine(string url)
    {
        if (!string.IsNullOrEmpty(url) &&
            this.image != null)
        {
            if (url != this.loadedImageUrl)
            {
                if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                if (this.loadedImageUrl != null)
                {
                    var sprite = this.image.overrideSprite;
                    this.image.overrideSprite = null;
                    Destroy(sprite);
                }
                var loadTextureOperation = ResourceCache.LoadResourceTextureFromCacheOrUrl(url, 0, true);
                yield return loadTextureOperation;
                if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                if (loadTextureOperation.ReturnValue != null)
                {
                    var texture = loadTextureOperation.ReturnValue;
                    this.image.overrideSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    this.loadedImageUrl = url;
                }
            }
        }
    }

    public void LoadImage(string url)
    {
        if (isActiveAndEnabled)
        {
            StartCoroutine(LoadImageRoutine(url));
        }
    }
}
