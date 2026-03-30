namespace Core.Patterns.Templates.Command
{
    public interface ICommand : IUndo
    {
        void Execute();
    }
}