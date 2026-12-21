using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IreliaMod.Survivors.Irelia.SkillStates
{
    internal class ShieldDefault : Shield
    {
        private GameObject blades;

        public override void OnEnter()
        {
            //duration = 3f;
            //slamRadius = 40f;
            //damageCoef = IreliaStaticValues.shieldAltDamageCoefficient;
            //vfxPrefab = IreliaAssets.executionMarkAlt;
            base.OnEnter();

            characterBody.AddBuff(RoR2Content.Buffs.HiddenInvincibility);

            PlayCrossfade("FullBody, Override", "Special", "Special.playbackRate", duration, 0.05f);

            blades = GetModelChildLocator().FindChild("Blades").gameObject;

            blades.SetActive(false);
        }


        public override void OnExit()
        {
            characterBody.RemoveBuff(RoR2Content.Buffs.HiddenInvincibility);

            PlayAnimation("FullBody, Override", "BufferEmpty", "", duration);

            PlayCrossfade("Gesture, Override", "SpecialRecover", "Special.playbackRate", duration, 0.05f);

            blades.SetActive(true);

            base.OnExit();
        }

    }
}
