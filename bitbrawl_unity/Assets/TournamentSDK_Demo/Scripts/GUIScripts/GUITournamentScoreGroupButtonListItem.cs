using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class SelectTournamentScoreGroupEvent : UnityEvent<int>
{

}

public class GUITournamentScoreGroupButtonListItem : GUIGroupListItemController<GUITournamentScoreGroupButtonListItem.TournamentScoreGroupButtonItem>
{
    public struct TournamentScoreGroupButtonItem
    {
        public int groupId;
        public bool isSelected;
        public bool isLastGroup;
    }

    [SerializeField]
    private TextMeshProUGUI buttonText = default;
    [SerializeField]
    private Color normalColor = default;
    [SerializeField]
    private int normalSize = default;
    [SerializeField]
    private Color selectedColor = default;
    [SerializeField]
    private int selectedSize = default;
    [SerializeField]
    private GameObject separator = default;

    [SerializeField]
    private SelectTournamentScoreGroupEvent onSelect = default;

    protected override void OnInitializeItem(TournamentScoreGroupButtonItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentScoreGroupButtonItem item)
    {
        BindData(item);
    }

    public void BindData(TournamentScoreGroupButtonItem item)
    {
        if (buttonText != null)
        {
            this.buttonText.text = string.Format("Group {0}", item.groupId);
            if (item.isSelected)
            {
                this.buttonText.color = this.selectedColor;
                this.buttonText.fontSize = this.selectedSize;
            }
            else
            {
                this.buttonText.color = this.normalColor;
                this.buttonText.fontSize = this.normalSize;
            }
        }
        if (this.separator != null) this.separator.SetActive(!item.isLastGroup);
    }

    public void Select()
    {
        this.onSelect.Invoke(ListItem.groupId);
    }
}
