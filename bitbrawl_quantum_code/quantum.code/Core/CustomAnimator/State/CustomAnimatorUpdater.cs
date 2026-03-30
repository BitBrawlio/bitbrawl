using System.Collections.Generic;
using Photon.Deterministic;

namespace Quantum.Custom.Animator
{
    public unsafe class AnimatorUpdater
    {
        private readonly List<AnimatorRuntimeBlendData> _blendList;
        private readonly List<AnimatorMotion> _motionList;

        public AnimatorUpdater()
        {
            _blendList = new List<AnimatorRuntimeBlendData>();
            _motionList = new List<AnimatorMotion>();
        }

        public void Update(Frame f)
        {
            var animatorsIterator = f.Unsafe.GetComponentBlockIterator<CustomAnimator>();

            foreach (var (entity, animator) in animatorsIterator)
            {
                if (animator->freeze)
                    continue;
                
                var animatorGraph = f.FindAsset<CustomAnimatorGraph>(animator->animatorGraph.Id);
                
                if (animator->animatorGraph.Id.Equals(default) == false)
                {
                    animatorGraph.UpdateGraphState(f, &entity, animator, f.DeltaTime * animator->speed);

                    if (animatorGraph.rootMotion)
                    {
                        _blendList.Clear();
                        _motionList.Clear();

                        var deltaFrame = animatorGraph.CalculateRootMotion(f, animator, _blendList, _motionList);
                        var deltaRot = -deltaFrame.rotationY;
                        var deltaMovement = new FPVector2(deltaFrame.position.X, deltaFrame.position.Z);

                        PhysicsBody2D* physicsBody;
                        var hasPhysicsBody = f.Unsafe.TryGetPointer(entity, out physicsBody);

                        Transform2D* transform;
                        var hasTransform = f.Unsafe.TryGetPointer(entity, out transform);

                        if (hasPhysicsBody && animatorGraph.rootMotionAppliesPhysics && physicsBody != null && physicsBody->Enabled)
                        {
                            var velocity = deltaMovement / f.DeltaTime;
                            var angularVelocity = deltaRot / f.DeltaTime;
                            physicsBody->Velocity = velocity;   

                            if (!physicsBody->FreezeRotation)
                            {
                                physicsBody->AngularVelocity = angularVelocity;
                            }
                        }
                        else if (hasTransform)
                        {
                            var currentYRot = GameplayUtilities.GetRotation(f, entity);
                            var newRotation = currentYRot + deltaRot;
                            while (newRotation < -FP.Pi) newRotation += FP.PiTimes2;
                            while (newRotation > FP.Pi) newRotation += -FP.PiTimes2;
                            deltaMovement = FPVector2.Rotate(deltaMovement, newRotation);
                            
                            transform->Position += deltaMovement;
                            GameplayUtilities.SetRotation(f, entity, newRotation);
                        }
                    }
                }
            }
        }
    }
}