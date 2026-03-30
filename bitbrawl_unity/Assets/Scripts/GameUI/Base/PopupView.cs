using Quantum.Core;

namespace GameUI.Base
{
    [RequireComponent(typeof(ViewRoot))]
    public abstract class PopupView<TViewModel> : MonoView<TViewModel>, IPopup
    {
    }
}