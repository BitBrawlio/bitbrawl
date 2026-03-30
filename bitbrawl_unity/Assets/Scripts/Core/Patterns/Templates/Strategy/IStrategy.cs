namespace Core.Patterns.Templates.Strategy
{
    public interface IStrategy
    {
        public void Execute();
    }

    public interface IStrategy<TParam>
    {
        public void Execute(TParam param);
    }
}