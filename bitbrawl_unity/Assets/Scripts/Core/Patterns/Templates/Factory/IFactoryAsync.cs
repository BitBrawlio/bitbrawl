using Cysharp.Threading.Tasks;

namespace Core.Patterns.Templates.Factory
{
    public interface IFactoryAsync<TValue> : IFactory<UniTask<TValue>>
    {
    }

    public interface IFactoryAsync<TValue, TParam> : IFactory<UniTask<TValue>, TParam>
    {
    }
}