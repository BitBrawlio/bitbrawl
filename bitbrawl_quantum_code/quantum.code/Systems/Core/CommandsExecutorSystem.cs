using Quantum.Core.Patterns;

namespace Quantum.Systems.Core
{
    public class CommandsExecutorSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            for (var i = 0; i < f.PlayerCount; i++)
            {
                if (f.GetPlayerCommand(i) is ICommand command)
                    command.Execute(f);
            }
        }
    }
}