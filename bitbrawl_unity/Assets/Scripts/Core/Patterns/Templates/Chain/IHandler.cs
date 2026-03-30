namespace Core.Patterns.Templates.Chain
{
    public interface IHandler<TValue>
    {
        public IHandler<TValue> SetNext(IHandler<TValue> handler);
        public TValue Execute();
    }

    public interface IHandler<TValue, TParam>
    {
        public IHandler<TValue, TParam> SetNext(IHandler<TValue, TParam> handler);
        public TValue Execute(TParam param);
    }
}