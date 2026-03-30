using JetBrains.Annotations;
using Zenject;

namespace GameUI.Base
{
    [UsedImplicitly]
    public class UIEntryPoint<TBuilder> : IInitializable where TBuilder : IBuilder
    {
        private readonly TBuilder _builder;

        public UIEntryPoint(TBuilder builder)
        {
            _builder = builder;
        }

        public void Initialize()
        {
            _builder.Build();
        }
    }
}