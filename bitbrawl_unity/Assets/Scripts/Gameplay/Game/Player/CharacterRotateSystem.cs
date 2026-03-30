using Quantum;
using UnityEngine;

namespace Gameplay.Game.Player
{
    public class CharacterRotateSystem : QuantumCallbacks
    {
        private EntityView _entityView;

        private void Awake()
        {
            _entityView = GetComponentInParent<EntityView>();
        }

        public override void OnUpdateView(QuantumGame game)
        {
            var viewRotation = game.Frames.Predicted.Get<ViewRotation>(_entityView.EntityRef);
           
            transform.rotation = Quaternion.Euler(Vector3.forward * viewRotation.currentRotation.AsFloat / Mathf.Deg2Rad);
            //if (viewRotation.currentRotation != 0) Debug.Log("OnUpdateView" + viewRotation.currentRotation + "rotation" + transform.rotation);
        }

    }

}
