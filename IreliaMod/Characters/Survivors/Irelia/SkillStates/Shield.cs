using BepHookGen;
using EntityStates;
using IreliaMod.Modules.BaseStates;
using IreliaMod.Survivors.Irelia;
using IreliaMod.Survivors.Irelia.Components;
using RoR2;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace IreliaMod.Survivors.Irelia.SkillStates
{
    public class Shield : BaseSkillState
    {
        protected float duration = 3f;

        protected float slamRadius = 25f;

        protected float damageCoef = IreliaStaticValues.shieldDamageCoefficient;

        private GameObject vfxInstance;  

        private Transform slamIndicatorInstance;

        //private GameObject blades;

        protected GameObject vfxPrefab = IreliaAssets.shieldEffect;

        public override void OnEnter()
        {
            base.OnEnter();
            vfxInstance = UnityEngine.Object.Instantiate(vfxPrefab, transform);
            vfxInstance.transform.position = GetModelChildLocator().FindChild("ShieldPos").position;

            //characterBody.AddBuff(RoR2Content.Buffs.HiddenInvincibility);

            //PlayCrossfade("FullBody, Override", "Special", "Special.playbackRate", duration, 0.05f);

            //blades = GetModelChildLocator().FindChild("Blades").gameObject;

            //blades.SetActive(false);

            Util.PlaySound("Play_SpecialCharge", gameObject);
        }


        public override void FixedUpdate()
        {
            base.FixedUpdate();

            Cancel();

            if (isAuthority && fixedAge >= duration)
            {
                outer.SetNextStateToMain();
            }
        }

        private bool _heldTooLongYaDoofus = true;
        private bool _inputDown;
        private void Cancel()
        {
            if (_heldTooLongYaDoofus && isAuthority && base.inputBank.skill4.justReleased)
            {
                _heldTooLongYaDoofus = false;
            }
            if (!_heldTooLongYaDoofus && isAuthority && base.inputBank.skill4.justPressed)
            {
                _inputDown = true;
            }

            if (isAuthority && inputBank.skill4.justReleased && _inputDown)
            {
                this.outer.SetNextStateToMain();
            }
        }

        private void Fire()
        {
            Util.PlaySound("Play_SpecialProjectilePop", gameObject);

 

            if (!this.slamIndicatorInstance) this.CreateIndicator();

            List<HurtBox> HurtBoxes = new List<HurtBox>();
            HurtBoxes = new SphereSearch
            {
                radius = slamRadius,
                mask = LayerIndex.entityPrecise.mask,
                origin = transform.position
            }.RefreshCandidates().FilterCandidatesByHurtBoxTeam(TeamMask.GetEnemyTeams(base.teamComponent.teamIndex)).FilterCandidatesByDistinctHurtBoxEntities().GetHurtBoxes().ToList();

            foreach (HurtBox hurtbox in HurtBoxes)
            {
                GameObject blade = UnityEngine.Object.Instantiate<GameObject>(IreliaAssets.bladeVFX, characterBody.corePosition, Quaternion.identity);
                BladeHoming homing = blade.AddComponent<BladeHoming>();
                homing.pos = hurtbox.healthComponent.body.corePosition;
                UnityEngine.Object.Destroy(blade, 0.5f);

                float num = fixedAge / duration;

                DamageInfo damageInfo = new DamageInfo();
                damageInfo.damage = this.damageStat * (damageCoef * num);
                damageInfo.attacker = base.gameObject;
                damageInfo.inflictor = base.gameObject;
                damageInfo.force = Vector3.zero;
                damageInfo.crit = base.RollCrit();
                damageInfo.procCoefficient = 1f;
                damageInfo.position = hurtbox.gameObject.transform.position;
                damageInfo.damageType = DamageType.Stun1s;

                hurtbox.healthComponent.TakeDamage(damageInfo);
                GlobalEventManager.instance.OnHitEnemy(damageInfo, hurtbox.healthComponent.gameObject);
                GlobalEventManager.instance.OnHitAll(damageInfo, hurtbox.healthComponent.gameObject);

                GameObject hitEffectPrefab = IreliaAssets.swordHitImpactEffect;
                if (hitEffectPrefab)
                {
                    EffectManager.SpawnEffect(hitEffectPrefab, new EffectData
                    {
                        origin = hurtbox.healthComponent.gameObject.transform.position,
                        rotation = Quaternion.identity,
                        networkSoundEventIndex = IreliaAssets.swordHitSoundEvent.index
                    }, true);
                }

            }
        }

        private void CreateIndicator()
        {
            if (EntityStates.Huntress.ArrowRain.areaIndicatorPrefab)
            {
                this.slamIndicatorInstance = UnityEngine.Object.Instantiate<GameObject>(EntityStates.Huntress.ArrowRain.areaIndicatorPrefab).transform;
                this.slamIndicatorInstance.localScale = Vector3.one * slamRadius;
                this.slamIndicatorInstance.transform.position = transform.position;
            }
        }

        public override void OnExit()
        {

            //characterBody.RemoveBuff(RoR2Content.Buffs.HiddenInvincibility);

            //PlayAnimation("FullBody, Override", "BufferEmpty", "", duration);

            //PlayCrossfade("Gesture, Override", "SpecialRecover", "Special.playbackRate", duration, 0.05f);

            //blades.SetActive(true);


            Fire();

            if (this.slamIndicatorInstance) UnityEngine.Object.Destroy(this.slamIndicatorInstance.gameObject, 0.5f);

            UnityEngine.Object.Destroy(vfxInstance);
            vfxInstance = null;

            base.OnExit();
        }


        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}