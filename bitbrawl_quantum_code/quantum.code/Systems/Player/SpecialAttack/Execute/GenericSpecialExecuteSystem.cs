using Photon.Deterministic;

namespace Quantum.Systems
{
  public unsafe class GenericSpecialExecuteSystem : SystemSignalsOnly, ISignalOnSpecialAtkExecute
  {
    public void OnSpecialAtkExecute(Frame f, EntityRef entity)
    {
      Filter result = default;

      if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result) &&
          (
          result.SelectedCharacter->Value == CharacterType.Dynasty ||
          result.SelectedCharacter->Value == CharacterType.BigFoot ||
          result.SelectedCharacter->Value == CharacterType.Kiara ||
          result.SelectedCharacter->Value == CharacterType.Kain ||
          result.SelectedCharacter->Value == CharacterType.Khamzat ||
          result.SelectedCharacter->Value == CharacterType.DeadGod ||
          result.SelectedCharacter->Value == CharacterType.Frog ||
          result.SelectedCharacter->Value == CharacterType.Taiyo ||
          result.SelectedCharacter->Value == CharacterType.GGSG ||
          result.SelectedCharacter->Value == CharacterType.BoDoggo ||
          result.SelectedCharacter->Value == CharacterType.Azuki
          )
         )
      {
        var data = f.FindAsset<GenericSpecialAttackData>(result.SpecialAttack->Asset.Id);

        var waveSpawnerComponent = new SpecialWaveSpawner {
          Asset = result.SpecialAttack->Asset,
          Position = result.Transform->Position,
          IsFaceRight = result.FlipDirection->IsFaceRight,
          TotalTime = data.WaveSpawnDelayOffset,
          RemainsTime = FP._0,
          TotalWaves = data.Waves.Length,
          CurrentWave = 0,
          OffsetMultipier = FP._1
        };

        f.Add(entity, waveSpawnerComponent);

        f.Signals.PerformSoundClip(data.Sfx.Wave, false);
      }
    }

    public struct Filter
    {
      public EntityRef Entity;
      public SelectedCharacter* SelectedCharacter;
      public SpecialAttack* SpecialAttack;
      public Transform2D* Transform;
      public FlipDirection* FlipDirection;
    }
  }
}