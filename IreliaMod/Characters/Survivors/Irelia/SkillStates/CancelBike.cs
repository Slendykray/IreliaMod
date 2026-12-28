using EntityStates;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;

namespace IreliaMod.Survivors.Irelia.SkillStates
{
    internal class CancelBike : BaseSkillState
    {

        public override void OnEnter()
        {
            base.OnEnter();

            base.skillLocator.utility.UnsetSkillOverride(base.characterBody, IreliaSurvivor.cancelSkillDef, GenericSkill.SkillOverridePriority.Contextual);

            outer.SetNextStateToMain();
        }
    }
}
