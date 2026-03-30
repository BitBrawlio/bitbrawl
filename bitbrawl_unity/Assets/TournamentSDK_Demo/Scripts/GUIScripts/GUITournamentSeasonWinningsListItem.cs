using System;
using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Season;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentSeasonWinningsListItem : GUIGroupListItemController<UserSeasonProfile.PrizeItem>
{
    [SerializeField]
    private Text itemTitle = default;
    [SerializeField]
    private Text itemId = default;
    [SerializeField]
    private Text itemAmount = default;


    protected override void OnInitializeItem(UserSeasonProfile.PrizeItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(UserSeasonProfile.PrizeItem item)
    {
        BindData(item);
    }

    public void BindData(UserSeasonProfile.PrizeItem item)
    {
        if (this.itemTitle != null) this.itemTitle.text = GetItemTitle(item);
        if (this.itemId != null) this.itemId.text = item.ItemId.ToString();
        if (this.itemAmount != null) this.itemAmount.text = item.Amount.ToString();
    }

    private string GetItemTitle(UserSeasonProfile.PrizeItem item)
    {
        switch (item.ItemType)
        {
            case Gimmebreak.Backbone.Tournaments.TournamentItemType.VirtualCurrency:
                return "Currency/Points";
            case Gimmebreak.Backbone.Tournaments.TournamentItemType.StoreItem:
                return "Item";
            case Gimmebreak.Backbone.Tournaments.TournamentItemType.ExternalVirtualCurrency:
                return "External Currency/Points";
            case Gimmebreak.Backbone.Tournaments.TournamentItemType.ExternalStoreItem:
                return "External Item";
            case Gimmebreak.Backbone.Tournaments.TournamentItemType.Unkown:
            default:
                return "Unknown type";
        }
    }
}
