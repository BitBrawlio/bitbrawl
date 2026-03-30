namespace Quantum.Core.Patterns
{
    public interface ICommand
    {
        public void Execute(Frame f);
    }
}