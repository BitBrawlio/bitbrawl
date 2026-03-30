using System;

namespace Quantum
{
    [Serializable]
    public unsafe class AudioPlayTrigger : SFXAnimatorTriggerBehaviour
    {
        public QBoolean StopOnAnimationExit;
        public QBoolean HitSFX1 = false;
        public QBoolean HitSFX2 = false;
        public QBoolean HitSFX3 = false;
        protected override unsafe bool OnTriggerBehaviour(Frame f, EntityRef entity, CustomAnimator* animator,
            Transform2D* transform)
        {
            //Log.Warn("Frame elapsed: -> " + f.ElapsedTime);
            SFXHitFilter awresult = default;
            if (f.Unsafe.ComponentGetter<SFXHitFilter>().TryGet(f, entity, &awresult))
            {
                //Log.Error("LatestHitNumber " + awresult.LatestAttackData->LatestHitNumber);
            }

            if (HitSFX1)
            {
                //Log.Error("Entered HitSFX 1");
                //Log.Error(entity.Index);
                SFXHitFilter result = default;
                if (f.Unsafe.ComponentGetter<SFXHitFilter>().TryGet(f, entity, &result))
                {
                    //Log.Error("HitSFX 1 checking -> " + result.LatestAttackData->LatestHitNumber);
                    if(result.LatestAttackData->LatestHitNumber == 1)
                    {
                        //Log.Error("Playing SFX 1");
                        f.Signals.PerformSoundClip(Asset, false);
                        return true;
                    }
                }
            }
            else if(HitSFX2)
            {
                //Log.Error("Entered HitSFX 2");
                //Log.Error(entity.Index);
                SFXHitFilter result = default;
                if (f.Unsafe.ComponentGetter<SFXHitFilter>().TryGet(f, entity, &result))
                {
                    //Log.Error("HitSFX 2 checking -> " + result.LatestAttackData->LatestHitNumber);
                    if (result.LatestAttackData->LatestHitNumber == 2)
                    {
                        //Log.Error("Playing SFX 2");
                        f.Signals.PerformSoundClip(Asset, false);
                        return true;
                    }
                }
            }
            else if(HitSFX3)
            {
                //Log.Error("Entered HitSFX 3");
                //Log.Error(entity.Index);
                SFXHitFilter result = default;
                if (f.Unsafe.ComponentGetter<SFXHitFilter>().TryGet(f, entity, &result))
                {
                    //Log.Error("HitSFX 2 checking -> " + result.LatestAttackData->LatestHitNumber);
                    if (result.LatestAttackData->LatestHitNumber == 3)
                    {
                        Log.Error("Playing SFX 3");
                        f.Signals.PerformSoundClip(Asset, false);
                        return true;
                    }
                }
            }
            else
            {
                f.Signals.PerformSoundClip(Asset, false);
                return true;
            }
            return true;
        }

        public override unsafe void OnExit(Frame frame, EntityRef fighterRef, CustomAnimator* animator,
            Transform2D* transform)
        {
            if (StopOnAnimationExit)
            {
                frame.Events.OnStopSoundClip(Asset);
            }

            base.OnExit(frame, fighterRef, animator, transform);
        }

        public struct SFXHitFilter
        {
            public EntityRef Entity;
            public LatestAttackData* LatestAttackData;
        }
    }
}