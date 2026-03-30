namespace Quantum.Systems.Player.Grab;

public unsafe class GrabbingExitSystem : SystemSignalsOnly, ISignalOnComponentRemoved<Grabbing>
{
    public void OnRemoved(Frame f, EntityRef entity, Grabbing* component)
    {
        if (f.Unsafe.TryGetPointer<PlayerInitData>(entity, out var initData))
        {
            var data = f.FindAsset<PlayerData>(initData->Value.Id);
            f.Events.OnPlaybackSoundClip(data.WallSliding.Sfx.GrabbingExit);
        }
    }
}