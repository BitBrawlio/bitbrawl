namespace Core.Patterns.Templates.Chain
{
    public class BaseChain<TValue> : IHandler<TValue>
    {
        private IHandler<TValue> _nextHandler;

        public IHandler<TValue> SetNext(IHandler<TValue> handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual TValue Execute()
        {
            if (_nextHandler != null)
                return _nextHandler.Execute();

            return default;
        }
    }

    public class BaseChain<TValue, TParam> : IHandler<TValue, TParam>
    {
        private IHandler<TValue, TParam> _nextHandler;

        public IHandler<TValue, TParam> SetNext(IHandler<TValue, TParam> handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual TValue Execute(TParam param)
        {
            if (_nextHandler != null)
                return _nextHandler.Execute(param);

            return default;
        }
    }
}