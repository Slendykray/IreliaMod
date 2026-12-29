using EntityStates;
using EntityStates.Chef;
using RoR2;
using RoR2.Projectile;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IreliaMod.Survivors.Irelia.SkillStates
{
    internal class Bike : GenericCharacterMain
    {

        private float duration = 6f;

        private float dashDuration = 0.25f;
        private float dashSpeed = 8f;
        private bool dashing;

        private Vector3 idealDirection;
        private float turnSpeed = 3f;
        private float speed = 4f;
        private float proc = 1f;
        private OverlapAttack overlapAttack;

        private GameObject blades;
        private GameObject bike;

        private int originalLayer;

        private float knockBackForceTemp;

        private GameObject trailInstance;
        public override void OnEnter()
        {
            base.OnEnter();

            this.originalLayer = base.gameObject.layer;
            //Vector2 vector = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
            //base.characterDirection.moveVector = new Vector3(vector.x, 0f, vector.y).normalized;

            this.overlapAttack = base.InitMeleeOverlap(IreliaStaticValues.bikeDamageCoefficient, IreliaAssets.swordHitImpactEffect, base.GetModelTransform(), "SwordGroup");

            this.overlapAttack.damageType.damageSource = DamageSource.Utility;
            this.overlapAttack.damageType.damageType = DamageType.Stun1s;

            this.overlapAttack.procCoefficient = proc;

            //overlapAttack.pushAwayForce = force;
            //overlapAttack.pushAwayForce = Vector3.up * RolyPoly.upwardForceMagnitude;

            this.overlapAttack.forceVector = Vector3.up * RolyPoly.upwardForceMagnitude;
            this.overlapAttack.pushAwayForce = RolyPoly.knockbackForce;


            blades = GetModelChildLocator().FindChild("Blades").gameObject;
            bike = GetModelChildLocator().FindChild("Bike").gameObject;

            blades.SetActive(false);
            bike.SetActive(true);


            Transform trailPos = GetModelChildLocator().FindChild("TrailPos").transform;
            trailInstance = UnityEngine.Object.Instantiate(IreliaAssets.trailPrefab, trailPos.position, Quaternion.identity, trailPos);
            //foreach (TrailRenderer trail in bike.GetComponentsInChildren<TrailRenderer>(true))
            //{
            //    trail.Clear();
            //    trail.emitting = true;
            //}

            PlayCrossfade("Body", "Bike", "", duration, 0.25f);
            skillLocator.utility.SetSkillOverride(base.characterBody, IreliaSurvivor.cancelSkillDef, GenericSkill.SkillOverridePriority.Contextual);

            characterBody.isSprinting = true;
            //PlayCrossfade("FullBody, Override", "Bike", "Special.playbackRate", duration, 0.25f);

            Util.PlaySound("Play_BikeStart", gameObject);
            Util.PlaySound("Play_BikeLoop", gameObject);
        }
  
        public override void FixedUpdate()
        {

            trailStopwatch += GetDeltaTime();


            if (isAuthority && fixedAge >= duration)
            {
                outer.SetNextStateToMain();
            }

            dashing = fixedAge <= dashDuration;

            if (dashing)
            {
                base.characterMotor.rootMotion += idealDirection * (this.moveSpeedStat * dashSpeed * base.GetDeltaTime());
                characterDirection.forward = idealDirection;
            }
        



            base.gameObject.layer = LayerIndex.GetAppropriateFakeLayerForTeam(base.teamComponent.teamIndex).intVal;
            base.characterMotor.Motor.RebuildCollidableLayers();

            //if (base.isAuthority)
            //{
            //    //base.characterMotor.Motor.SetDepenetrationProtection(1f);
            //    //base.characterMotor.onHitGroundAuthority += this.CharacterMotor_onHitGroundAuthority;
            //    Vector2 vector = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
            //    base.characterDirection.moveVector = new Vector3(vector.x, 0f, vector.y).normalized;
            //}

            //Cancel();

            UpdateDirection();

            characterBody.isSprinting = true;

            Vector3 forward = base.characterDirection.forward;
            base.characterMotor.moveDirection = forward * speed;

            Attack();

            base.FixedUpdate();
        }

        private bool _heldTooLongYaDoofus = true;
        private bool _inputDown;
        private void Cancel()
        {
            if (_heldTooLongYaDoofus && isAuthority && base.inputBank.skill3.justReleased)
            {
                _heldTooLongYaDoofus = false;
            }
            if (!_heldTooLongYaDoofus && isAuthority && base.inputBank.skill3.justPressed)
            {
                _inputDown = true;
            }

            if (isAuthority && inputBank.skill3.justReleased && _inputDown)
            {
                this.outer.SetNextStateToMain();
            }
        }

        private void UpdateDirection()
        {
            if (base.inputBank)
            {
                Vector3 vector = base.inputBank.moveVector;

                if (dashing)
                {
                    vector = base.inputBank.aimDirection;
                }
                

                Vector2 vector2;

                if (vector == Vector3.zero)
                {
                    //vector2 = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
                    vector2 = Util.Vector3XZToVector2XY(base.characterDirection.forward);
                }
                else
                {
                    vector2 = Util.Vector3XZToVector2XY(vector);
                }
                if (vector2 != Vector2.zero)
                {
                    vector2.Normalize();
                    this.idealDirection = new Vector3(vector2.x, 0f, vector2.y).normalized;
                }
                base.characterDirection.moveVector = Vector3.Lerp(base.characterDirection.moveVector, this.idealDirection, Time.deltaTime * this.turnSpeed);
            }
        }

        private float attackStopwatch;
        private float damageFrequency = 1f;


        private float trailStopwatch;
        private float trailFrequency = 0.3f;
        private void Attack()
        {
     
            float deltaTime = base.GetDeltaTime();
            this.attackStopwatch += deltaTime;
            //float num = 1f / damageFrequency / this.attackSpeedStat;
            float num = damageFrequency;

            if (this.attackStopwatch >= num)
            {
                this.attackStopwatch -= num;

                overlapAttack.ResetIgnoredHealthComponents();


            }

            this.trailStopwatch += deltaTime;
            //float num = 1f / damageFrequency / this.attackSpeedStat;
            float num2 = trailFrequency;

            if (this.trailStopwatch >= num2)
            {
                this.trailStopwatch -= num2;


                if (isAuthority)
                {
                    //Ray aimRay = base.GetAimRay();

                    ProjectileManager.instance.FireProjectile(
                        IreliaAssets.trailProjectile,
                        transform.position,
                        transform.rotation,
                        gameObject,
                        characterBody.damage * IreliaStaticValues.trailDamageCoefficient,
                        0f,
                        Util.CheckRoll(characterBody.crit, characterBody.master),
                        damageType: DamageSource.Utility
                    );
                }

            }


          

            overlapAttack.Fire();


        }

        public override void OnExit()
        {
            trailInstance.transform.parent = null;

            Util.PlaySound("Stop_BikeLoop", gameObject);

            blades.SetActive(true);
            bike.SetActive(false);

            base.gameObject.layer = this.originalLayer;
            base.characterMotor.Motor.RebuildCollidableLayers();

            //SmallHop(characterMotor, 10f);

            //PlayAnimation("Body", "Run", "", duration);
            PlayCrossfade("Body", "Jump", "Special.playbackRate", duration, 0.25f);
            //PlayCrossfade("FullBody, Override", "BufferEmpty", "Special.playbackRate", duration, 0.25f);
            //PlayAnimation("FullBody, Override", "BufferEmpty", "", duration);

            base.skillLocator.utility.UnsetSkillOverride(base.characterBody, IreliaSurvivor.cancelSkillDef, GenericSkill.SkillOverridePriority.Contextual);

            base.OnExit();
        }

        //public override void ProcessJump()
        //{
        //    //base.ProcessJump();
        //}
        public override void HandleMovements()
        {
            //base.HandleMovements();
            ProcessJump();
        }
        public override bool TryPerformJump(float horizontalBonus, float verticalBonus)
        {
            GenericCharacterMain.ApplyJumpVelocity(base.characterMotor, base.characterBody, horizontalBonus, verticalBonus, false);
            if (base.sfxLocator != null && !string.IsNullOrEmpty(base.sfxLocator.jumpSound))
            {
                Util.PlaySound(base.sfxLocator.jumpSound, this.outer.gameObject);
            }
            //if (this.hasModelAnimator)
            //{
            //    int layerIndex = base.modelAnimator.GetLayerIndex("Body");
            //    if (layerIndex >= 0)
            //    {
            //        if (base.characterMotor.jumpCount == 0 || base.characterBody.baseJumpCount == 1)
            //        {
            //            base.modelAnimator.CrossFadeInFixedTime("Jump", this.smoothingParameters.intoJumpTransitionTime, layerIndex);
            //        }
            //        else
            //        {
            //            base.modelAnimator.CrossFadeInFixedTime("BonusJump", this.smoothingParameters.intoJumpTransitionTime, layerIndex);
            //        }
            //    }
            //}
            base.characterMotor.jumpCount++;
            base.characterBody.TriggerJumpEventGlobally();
            return true;
        }

    }
}
