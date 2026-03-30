namespace Core.Patterns.Templates.Factory
{
    public interface IFactory<TValue>
    {
        public TValue Create();
    }

    public interface IFactory<TValue, TParam>
    {
        public TValue Create(TParam param);
    }
}