using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.GameSessions;
using Gimmebreak.Backbone.Core;
using UnityEngine;
using UnityEngine.UI;

public class GUIGameSessionListItem : GUIGroupListItemController<GUIGameSessionListItem.GameSessionItem>
{
    public struct GameSessionItem
    {
        public int index;
        public GameSession session;
    }

    [SerializeField]
    private Text info = default;
    [SerializeField]
    private GameObject downloadReplayButton = default;
    [SerializeField]
    private GameObject watchReplayButton = default;
    [SerializeField]
    private GameObject downloadIndicator = default;
    [SerializeField]
    private Text status = default;
    [SerializeField]
    private TournamentMatchCallbackHandler matchHandler = default;

    private void BindData()
    {
        if (this.info != null) this.info.text = string.Format("<b>Game {0}</b> <size=12>({1} | {2}m:{3:00}s)</size>", ListItem.index + 1, ListItem.session.PlayDate.ToShortTimeString() , (int)ListItem.session.PlayTime / 60, (int)ListItem.session.PlayTime % 60);
        if (this.downloadReplayButton != null) this.downloadReplayButton.SetActive(ListItem.session.Replay.Status == ReplayStatus.Ready && !ListItem.session.Replay.IsLoaded);
        if (this.watchReplayButton != null) this.watchReplayButton.SetActive(ListItem.session.Replay.Status == ReplayStatus.Ready && ListItem.session.Replay.IsLoaded);
        if (this.downloadIndicator != null) this.downloadIndicator.SetActive(false);
        if (this.status != null)
        {
            switch (ListItem.session.Replay.Status)
            {
                case ReplayStatus.Unavailable:
                    this.status.text = "Replay not available";
                    break;
                case ReplayStatus.Processing:
                    this.status.text = "Processing replay";
                    break;
                case ReplayStatus.Ready:
                    this.status.text = string.Empty;
                    break;
                case ReplayStatus.Expired:
                    this.status.text = "Replay expired";
                    break;
                default:
                    this.status.text = string.Empty;
                    break;
            }
        }
    }

    protected override void OnInitializeItem(GUIGameSessionListItem.GameSessionItem item)
    {
        BindData();
    }

    protected override void OnRefreshItem(GUIGameSessionListItem.GameSessionItem item)
    {
        BindData();
    }

    public void DownloadReplay()
    {
        if (this.downloadReplayButton != null) this.downloadReplayButton.SetActive(false);
        if (this.watchReplayButton != null) this.watchReplayButton.SetActive(false);
        if (this.downloadIndicator != null) this.downloadIndicator.SetActive(true);
        BackboneManager.Client.DownloadGameSessionReplay(ListItem.session)
            .FinishCallback(BindData)
            .Run(this);
    }

    public void WatchReplay()
    {
        if (this.matchHandler != null)
        {
            this.matchHandler.ReplayGameSession(ListItem.session);
        }
        else
        {
            Debug.LogError("Tournament match handler is not set.");
        }
    }
}
