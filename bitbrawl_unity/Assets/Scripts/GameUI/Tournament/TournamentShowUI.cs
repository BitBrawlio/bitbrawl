using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TournamentShowUI : MonoBehaviour
{
    public GameObject _tournamentUI;

    public void ShowTournamentUI() // instantiate Tournament Canvas
    {
        TournamentSingleton objSingletonTournament = TournamentSingleton.instance;

        if (objSingletonTournament==null)
        {
            GameObject tournamentCanvasPrefab = Instantiate(_tournamentUI);

            objSingletonTournament = tournamentCanvasPrefab.GetComponent<TournamentSingleton>();
            objSingletonTournament.SetActive(true, true);
        }
        else
        {
            objSingletonTournament.SetActive(true, true);
        }

        _tournamentUI.SetActive(true);
    }
}
