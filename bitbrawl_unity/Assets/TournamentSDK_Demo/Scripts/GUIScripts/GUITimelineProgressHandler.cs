using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITimelineProgressHandler : GUIProgressHandlerComponent
{
    private HashSet<GameObject> activated = new HashSet<GameObject>();

    [SerializeField]
    private Text title = default;
    [SerializeField]
    private Text status = default;
    [SerializeField]
    private int normalFontSize = default;
    [SerializeField]
    private int postProgressFontSize = default;
    [SerializeField]
    private CanvasGroup[] timelineCanvasGroups = default;
    [SerializeField]
    [Range(0,1)]
    private float postProgressAlpha = default;
    [SerializeField]
    private GameObject[] activateOnPreProgress = default;
    [SerializeField]
    private GameObject[] activateOnInProgress = default;
    [SerializeField]
    private GameObject[] activateOnPostProgress = default;

    private void DeactivateRest()
    {
        for (int i = 0; i < this.activateOnPreProgress.Length; i++)
        {
            if (this.activateOnPreProgress[i] != null &&
                !this.activated.Contains(this.activateOnPreProgress[i]))
            {
                this.activateOnPreProgress[i].SetActive(false);
            }
        }
        for (int i = 0; i < this.activateOnInProgress.Length; i++)
        {
            if (this.activateOnInProgress[i] != null &&
                !this.activated.Contains(this.activateOnInProgress[i]))
            {
                this.activateOnInProgress[i].SetActive(false);
            }
        }
        for (int i = 0; i < this.activateOnPostProgress.Length; i++)
        {
            if (this.activateOnPostProgress[i] != null &&
                !this.activated.Contains(this.activateOnPostProgress[i]))
            {
                this.activateOnPostProgress[i].SetActive(false);
            }
        }
    }

    public override void OnPreProgress()
    {
        this.title.fontSize = this.normalFontSize;
        this.status.fontSize = this.normalFontSize;
        for (int i = 0; i < this.timelineCanvasGroups.Length; i++)
        {
            if (this.timelineCanvasGroups[i] != null)
            {
                this.timelineCanvasGroups[i].alpha = 1;
            }
        }
        this.activated.Clear();
        for (int i = 0; i < this.activateOnPreProgress.Length; i++)
        {
            if (this.activateOnPreProgress[i] != null)
            {
                this.activateOnPreProgress[i].SetActive(true);
                this.activated.Add(this.activateOnPreProgress[i]);
            }
        }
        DeactivateRest();
    }

    public override void OnInProgress()
    {
        this.title.fontSize = this.normalFontSize;
        this.status.fontSize = this.normalFontSize;
        for (int i = 0; i < this.timelineCanvasGroups.Length; i++)
        {
            if (this.timelineCanvasGroups[i] != null)
            {
                this.timelineCanvasGroups[i].alpha = 1;
            }
        }
        this.activated.Clear();
        for (int i = 0; i < this.activateOnInProgress.Length; i++)
        {
            if (this.activateOnInProgress[i] != null)
            {
                this.activateOnInProgress[i].SetActive(true);
                this.activated.Add(this.activateOnInProgress[i]);
            }
        }
        DeactivateRest();
    }

    public override void OnPostProgress()
    {
        this.title.fontSize = this.postProgressFontSize;
        this.status.fontSize = this.postProgressFontSize;
        for (int i = 0; i < this.timelineCanvasGroups.Length; i++)
        {
            if (this.timelineCanvasGroups[i] != null)
            {
                this.timelineCanvasGroups[i].alpha = this.postProgressAlpha;
            }
        }
        this.activated.Clear();
        for (int i = 0; i < this.activateOnPostProgress.Length; i++)
        {
            if (this.activateOnPostProgress[i] != null)
            {
                this.activateOnPostProgress[i].SetActive(true);
                this.activated.Add(this.activateOnPostProgress[i]);
            }
        }
        DeactivateRest();
    }
}
