using Quantum;
using System;
using UnityEngine;
using Zenject;

namespace Gameplay.Game
{
  public class PlayerCreateObservable : MonoBehaviour, IInitializable, IDisposable
  {
    private CameraController _cameraController;
    private EntityView _view;

    public void Dispose()
    {
      QuantumEvent.UnsubscribeListener(this);
    }

    public void Initialize()
    {
      _cameraController.AddTarget(_view);
      
      QuantumEvent.Subscribe<EventOnPlayerDead>(this, OnPlayerDead);
      QuantumEvent.Subscribe<EventOnCharacterRespawn>(this, onPlayerRespawn);
      
      var frame = QuantumRunner.Default?.Game?.Frames?.Verified;
      if (frame != null)
      {
        var teamID = GameplayUtilities.GetPlayerTeamID(frame, _view.EntityRef);
        if (teamID == 0)
        {
          _cameraController.AddTargetToTeamA(_view);
        }
        else if (teamID == 1)
        {
          _cameraController.AddTargetToTeamB(_view);
        }
      }
    }

    [Inject]
    private void Construct(CameraController cameraController, EntityView entityView)
    {
      _cameraController = cameraController;
      _view = entityView;
    }

    private void OnPlayerDead(EventOnPlayerDead callback)
    {
      if (callback.Entity != _view.EntityRef)
      {
        return;
      }

      gameObject.SetActive(false);
    }

    private void onPlayerRespawn(EventOnCharacterRespawn callback)
    {
      if (callback.RevivedEntity != _view.EntityRef)
      {
        return;
      }

      gameObject.SetActive(true);
    }
  }
}