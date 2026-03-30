using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class SelectTournamentRoundRobinRoundEvent : UnityEvent<int>
{

}

public class GUITournamentRoundRobinRoundButtonListItem : GUIGroupListItemController<GUITournamentRoundRobinRoundButtonListItem.TournamentRoundRobinRoundButtonItem>
{
    public struct TournamentRoundRobinRoundButtonItem
    {
        public int roundId;
        public bool isSelected;
        public bool isLastRound;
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
    private SelectTournamentRoundRobinRoundEvent onSelect = default;

    protected override void OnInitializeItem(TournamentRoundRobinRoundButtonItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentRoundRobinRoundButtonItem item)
    {
        BindData(item);
    }

    public void BindData(TournamentRoundRobinRoundButtonItem item)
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
        //if (this.separator != null) this.separator.SetActive(!item.isLastRound);
    }

    public void Select()
    {
        this.onSelect.Invoke(ListItem.roundId);
    }

}
