using Cysharp.Threading.Tasks;

namespace Core.Patterns.Templates.Command
{
    public interface ICommandAsync : IUndo
    {
        public UniTaskVoid Execute();
    }
}