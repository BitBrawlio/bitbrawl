using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUISubScreen : MonoBehaviour
{
    [SerializeField]
    private GUIScreen returnScreen = default;

    public void Back()
    {
        if (this.returnScreen != null)
        {
            this.returnScreen.gameObject.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }

    public void ExitTournament()
    {
        TournamentSingleton.instance.SetActive(false);
    }
}
