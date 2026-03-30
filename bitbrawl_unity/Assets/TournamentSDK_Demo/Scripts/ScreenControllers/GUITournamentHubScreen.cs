using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class GUITournamentHubScreen : GUIScreen, ITournamentHubCallbackHandler
{
    private long initializedTournamentId;
    private bool isInitialized;
    private ITournamentHubController tournamentHubController;

    [SerializeField]
    private GameObject timelineContainer = default;
    [SerializeField]
    private GUITournamentComponent[] hubGuiComponents = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private GameObject[] disableWhileLoading = default;
    [SerializeField]
    private Button showArenaButton = default;
    [SerializeField]
    private Button showBracketButton = default;
    [SerializeField]
    private Button showRoundRobinButton = default;
    [HideInInspector]
    public ReactiveProperty<int> activePhaseID { get; private set; }

    float updateTimer = 0;

    public bool IsInitialized
    {
        get
        {
            return this.isInitialized;
        }
    }

    private void Awake()
    {
        activePhaseID = new ReactiveProperty<int>();
    }

    private void OnEnable()
    {
        var tournament = BackboneManager.Client.Tournaments.GetTournamentById(this.initializedTournamentId);
        if (tournament != null)
        {
            Initialize(tournament);
        }
        updateTimer = 6;
    }

    private void OnDisable()
    {
        this.tournamentHubController = null;
        this.isInitialized = false;
        if (BackboneManager.IsInitialized)
        {
            BackboneManager.Client.DisconnectTournamentHub();
        }
    }

    public void Initialize(long tournamentId)
    {
        this.initializedTournamentId = 0;
        var tournament = BackboneManager.Client.Tournaments.GetTournamentById(tournamentId);
        if (tournament != null)
        {
            this.initializedTournamentId = tournamentId;
        }
    }

    private void Initialize(Tournament tournament)
    {
        SetInactivePhase();
        this.initializedTournamentId = tournament.Id;
        this.isInitialized = false;

        if (this.loadingIndicator != null)
        {
            this.loadingIndicator.SetActive(true);
        }

        for (int i = 0; i < this.hubGuiComponents.Length; i++)
        {
            if (this.hubGuiComponents[i] != null)
            {
                this.hubGuiComponents[i].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < this.disableWhileLoading.Length; i++)
        {
            if (this.disableWhileLoading[i] != null)
            {
                this.disableWhileLoading[i].SetActive(false);
            }
        }
        TournamentSingleton.instance.popupsFactory.OpenPopup<GameUI.Views.Popups.ConnectionPopupView, string>(string.Format("Connecting Tournament"));
        BackboneManager.Client.ConnectTournamentHub(this, tournament);
    }

    private void BindData(Tournament tournament)
    {
        for (int i = 0; i < this.hubGuiComponents.Length; i++)
        {
            if (this.hubGuiComponents[i] != null)
            {
                this.hubGuiComponents[i].BindData(tournament);
                Debug.Log("BindDataTournament " + this.hubGuiComponents[i].name);
            }
        }
    }

    public void OnHubStatusChanged(TournamentHubStatus newStatus)
    {
        for (int i = 0; i < this.hubGuiComponents.Length; i++)
        {
            if (this.hubGuiComponents[i] != null)
            {
                this.hubGuiComponents[i].OnHubStatusChanged(newStatus);
            }
        }
    }

    public void OnInitialized(ITournamentHubController controller)
    {
        this.tournamentHubController = controller;
        Debug.Log("OnInitialized " + tournamentHubController.Status);
        timelineContainer.SetActive(true);
        for (int i = 0; i < this.hubGuiComponents.Length; i++)
        {
            if (this.hubGuiComponents[i] != null)
            {
                this.hubGuiComponents[i].Initialize(this.tournamentHubController.Tournament);
                this.hubGuiComponents[i].gameObject.SetActive(true);
                this.hubGuiComponents[i].OnHubInitialized(controller);
                this.hubGuiComponents[i].SetActiveCommand.Subscribe(activeComponent =>
                {
                    timelineContainer.SetActive(false);
                    foreach (var component in hubGuiComponents)
                    {
                        if (component != activeComponent) component.OnOtherActiveCommand.Execute();
                    }
                }).AddTo(this);
                this.hubGuiComponents[i].SetInactiveCommand.Subscribe(activeComponent =>
                {
                    timelineContainer.SetActive(true);
                }).AddTo(this);
            }
        }

        for (int i = 0; i < this.disableWhileLoading.Length; i++)
        {
            if (this.disableWhileLoading[i] != null)
            {
                this.disableWhileLoading[i].SetActive(true);
            }
        }

        if (this.loadingIndicator != null)
        {
            this.loadingIndicator.SetActive(false);
        }

        OnHubStatusChanged(this.tournamentHubController.Status);
        Debug.Log("OnHubStatusChanged" + this.tournamentHubController.Status);
        BindData(this.tournamentHubController.Tournament);
        this.isInitialized = true;
        TournamentSingleton.instance.popupsFactory.ClosePopup<GameUI.Views.Popups.ConnectionPopupView>();
    }

    public void OnTournamentUpdate()
    {
        if (this.tournamentHubController != null)
            BindData(this.tournamentHubController.Tournament);
    }

    public void OnHubMatchStatusChanged(TournamentHubMatchStatus newStatus)
    {
        for (int i = 0; i < this.hubGuiComponents.Length; i++)
        {
            if (this.hubGuiComponents[i] != null)
            {
                this.hubGuiComponents[i].OnHubMatchStatusChanged(newStatus);
            }
        }
    }

    public void OnHubMatchUpdate()
    {
        for (int i = 0; i < this.hubGuiComponents.Length; i++)
        {
            if (this.hubGuiComponents[i] != null)
            {
                this.hubGuiComponents[i].OnHubMatchUpdate();
            }
        }
    }

    public void ReinitializeAllComponents()
    {
        if (this.isInitialized &&
            this.tournamentHubController != null)
        {
            for (int i = 0; i < this.hubGuiComponents.Length; i++)
            {
                ReinitializeComponent(i);
            }
        }
    }

    public void ReinitializeComponent(GUITournamentComponent component)
    {
        if (this.isInitialized &&
            this.tournamentHubController != null &&
            component != null)
        {
            for (int i = 0; i < this.hubGuiComponents.Length; i++)
            {
                if (this.hubGuiComponents[i] == component)
                {
                    ReinitializeComponent(i);
                    break;
                }
            } 
        }
    }

    public void ReinitializeComponent(int index)
    {
        if (this.isInitialized &&
            this.tournamentHubController != null &&
            index >= 0 &&
            index < this.hubGuiComponents.Length)
        {
            if (this.hubGuiComponents[index] != null)
            {
                this.hubGuiComponents[index].Initialize(this.tournamentHubController.Tournament);
                this.hubGuiComponents[index].gameObject.SetActive(true);
                this.hubGuiComponents[index].OnHubInitialized(this.tournamentHubController);
            }
        }
    }

    public void SetActivePhase(GUITournamentPhaseListItem.TournamentPhaseItem phaseItem, GUITournamentPhaseListItem guiPhaseItem)
    {
        showArenaButton.gameObject.SetActive(false);
        showBracketButton.gameObject.SetActive(false);
        showRoundRobinButton.gameObject.SetActive(false);
        showArenaButton.onClick.RemoveAllListeners();
        showBracketButton.onClick.RemoveAllListeners();
        showRoundRobinButton.onClick.RemoveAllListeners();
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(phaseItem.tournamentId);
        TournamentPhase phase = tournament.GetTournamentPhaseById(phaseItem.phaseId);
        activePhaseID.Value = phaseItem.phaseId;
        switch (phase.Type)
        {
            case TournamentPhaseType.Arena:
                if (this.showArenaButton != null && phase.Id <= tournament.CurrentPhaseId) this.showArenaButton.gameObject.SetActive(true);
                break;
            case TournamentPhaseType.SingleEliminationBracket:
            case TournamentPhaseType.DoubleEliminationBracket:
                if (this.showBracketButton != null && phase.Id <= tournament.CurrentPhaseId) this.showBracketButton.gameObject.SetActive(true);
                break;
            case TournamentPhaseType.DynamicBrackets:
                if (this.showBracketButton != null && phase.Id <= tournament.CurrentPhaseId && phase.UserIsParticipating) this.showBracketButton.gameObject.SetActive(true);
                break;
            case TournamentPhaseType.RoundRobin:
                if (this.showRoundRobinButton != null && phase.Id <= tournament.CurrentPhaseId) this.showRoundRobinButton.gameObject.SetActive(true);
                break;
            default:
                break;
        }
        showArenaButton.onClick.AddListener(guiPhaseItem.OpenArena);
        showBracketButton.onClick.AddListener(guiPhaseItem.OpenBracket);
        showRoundRobinButton.onClick.AddListener(guiPhaseItem.OpenRoundRobin);
    }

    public void SetInactivePhase()
    {
        showArenaButton.gameObject.SetActive(false);
        showBracketButton.gameObject.SetActive(false);
        showRoundRobinButton.gameObject.SetActive(false);
        showArenaButton.onClick.RemoveAllListeners();
        showBracketButton.onClick.RemoveAllListeners();
        showRoundRobinButton.onClick.RemoveAllListeners();
        activePhaseID.Value = -1;
    }

    public ITournamentHubController GetHubController()
    {
        return tournamentHubController;
    }

    private void Update()
    {
        updateTimer += Time.deltaTime;
        if (updateTimer > 5)
        {
            updateTimer = 0;
            if (this.tournamentHubController != null)
                this.tournamentHubController.RefreshActiveMatch();
            OnTournamentUpdate();
        }
    }
}
