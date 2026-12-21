using System;
using System.Collections.Generic;
using System.Text;

namespace IreliaMod.Survivors.Irelia.SkillStates
{
    internal class ShieldAlt : Shield
    {
        public override void OnEnter()
        {
            duration = 3f;
            slamRadius = 40f;
            damageCoef = IreliaStaticValues.shieldAltDamageCoefficient;
            vfxPrefab = IreliaAssets.shieldEffectAlt;
            base.OnEnter();
        }


    }
}
