namespace GameUI.Base.Animations
{
    public interface IAnimation
    {
        float Duration { get; }
        bool IsPlaying { get; }
        void Play();
        void Stop();
    }
}