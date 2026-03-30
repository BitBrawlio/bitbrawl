using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class SelectTournamentArenaRoundEvent : UnityEvent<int>
{

}

public class GUITournamentArenaRoundButtonListItem : GUIGroupListItemController<GUITournamentArenaRoundButtonListItem.TournamentArenaRoundButtonItem>
{
    public struct TournamentArenaRoundButtonItem
    {
        public int roundId;
        public bool isSelected;
        public bool isLastRound;
    }

    [SerializeField]
    private Text buttonText = default;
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
    private SelectTournamentArenaRoundEvent onSelect = default;

    protected override void OnInitializeItem(TournamentArenaRoundButtonItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentArenaRoundButtonItem item)
    {
        BindData(item);
    }

    public void BindData(TournamentArenaRoundButtonItem item)
    {
        if (buttonText != null)
        {
            this.buttonText.text = string.Format("Round {0}", item.roundId);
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
        if (this.separator != null) this.separator.SetActive(!item.isLastRound);
    }

    public void Select()
    {
        this.onSelect.Invoke(ListItem.roundId);
    }

}
