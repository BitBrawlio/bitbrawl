namespace Quantum.Systems.Logger
{
    public static class Logger
    {
        public static void Log(this Frame f, string description)
        {
            f.Events.Log(new QString256(description), LogType.Log);
        }

        public static void LogWarning(this Frame f, string description)
        {
            f.Events.Log(new QString256(description), LogType.Warning);
        }

        public static void LogError(this Frame f, string description)
        {
            f.Events.Log(new QString256(description), LogType.Error);
        }
    }
}