using EntityStates;
using EntityStates.Chef;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IreliaMod.Survivors.Irelia.SkillStates
{
    internal class BikeStart : BaseSkillState
    {

        private float duration = 0.25f;

      
        private Vector3 idealDirection;
        private float turnSpeed = 3f;
        private float speed = 16f;
        private float proc = 1f;
        private OverlapAttack overlapAttack;

        private GameObject blades;
        private GameObject bike;


        private float knockBackForceTemp;

        private Vector3 dashVector;

        private float dashSpeed = 8f;
        public override void OnEnter()
        {
            base.OnEnter();
            //Vector2 vector = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
            //base.characterDirection.moveVector = new Vector3(vector.x, 0f, vector.y).normalized;

            //this.overlapAttack = base.InitMeleeOverlap(IreliaStaticValues.bikeDamageCoefficient, IreliaAssets.swordHitImpactEffect, base.GetModelTransform(), "SwordGroup");

            //this.overlapAttack.damageType.damageSource = DamageSource.Utility;

            //this.overlapAttack.procCoefficient = proc;

            //overlapAttack.pushAwayForce = force;
            //overlapAttack.pushAwayForce = Vector3.up * RolyPoly.upwardForceMagnitude;

            //this.overlapAttack.forceVector = Vector3.up * RolyPoly.upwardForceMagnitude;
            //this.overlapAttack.pushAwayForce = RolyPoly.knockbackForce;
            skillLocator.utility.SetSkillOverride(base.characterBody, IreliaSurvivor.cancelSkillDef, GenericSkill.SkillOverridePriority.Contextual);

            blades = GetModelChildLocator().FindChild("Blades").gameObject;
            bike = GetModelChildLocator().FindChild("Bike").gameObject;

            blades.SetActive(false);
            bike.SetActive(true);
            foreach (TrailRenderer trail in bike.GetComponentsInChildren<TrailRenderer>(true))
            {
                trail.Clear();
                trail.emitting = true;
            }

            PlayCrossfade("Body", "Bike", "", duration, 0.25f);


            //dashVector = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
            //characterDirection.forward = dashVector;

            //SmallHop(characterMotor, 2f);
        }

        public override void FixedUpdate()
        {

            if (isAuthority && fixedAge >= duration)
            {
                outer.SetNextState(new SkillStates.Bike());
            }

            //if (base.isAuthority)
            //{
            //    //base.characterMotor.Motor.SetDepenetrationProtection(1f);
            //    //base.characterMotor.onHitGroundAuthority += this.CharacterMotor_onHitGroundAuthority;
            //    Vector2 vector = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
            //    base.characterDirection.moveVector = new Vector3(vector.x, 0f, vector.y).normalized;
            //}


            //characterMotor.velocity = Vector3.zero;

            //characterDirection.forward = dashVector;

            //base.characterMotor.rootMotion += dashVector * (this.moveSpeedStat * dashSpeed * base.GetDeltaTime());

            UpdateDirection();

            characterBody.isSprinting = true;

            characterDirection.forward = idealDirection;

            base.characterMotor.rootMotion += idealDirection * (this.moveSpeedStat * dashSpeed * base.GetDeltaTime());


            Vector3 forward = base.characterDirection.forward;
            base.characterMotor.moveDirection = forward * speed;



            //Vector3 forward = base.characterDirection.forward;
            //base.characterMotor.moveDirection = forward * speed;

            //Attack();

            base.FixedUpdate();
        }


        private void UpdateDirection()
        {
            if (base.inputBank)
            {
                Vector3 vector = base.inputBank.moveVector;
                Vector2 vector2;

                //if (vector == Vector3.zero)
                //{
                    vector2 = Util.Vector3XZToVector2XY(base.inputBank.aimDirection);
                    //vector2 = Util.Vector3XZToVector2XY(base.characterDirection.forward);
                //}
                //else
                //{
                //    vector2 = Util.Vector3XZToVector2XY(vector);
                //}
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

            overlapAttack.Fire();


        }

        public override void OnExit()
        {
            //blades.SetActive(true);
            //bike.SetActive(false);

          

            //PlayCrossfade("FullBody, Override", "BufferEmpty", "Special.playbackRate", duration, 0.25f);
            //PlayAnimation("FullBody, Override", "BufferEmpty", "", duration);

            base.OnExit();
        }


    }
}
