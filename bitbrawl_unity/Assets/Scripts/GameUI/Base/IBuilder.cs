using Cysharp.Threading.Tasks;

namespace GameUI.Base
{
    public interface IBuilder
    {
        UniTask Build();
    }
}