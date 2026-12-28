using IreliaMod.Survivors.Irelia.SkillStates;

namespace IreliaMod.Survivors.Irelia
{
    public static class IreliaStates
    {
        public static void Init()
        {
            Modules.Content.AddEntityState(typeof(SlashCombo));

            Modules.Content.AddEntityState(typeof(SkillStates.Dash));
            Modules.Content.AddEntityState(typeof(SkillStates.BeginVanguardsEdge));
            Modules.Content.AddEntityState(typeof(SkillStates.VanguardsEdge));
            Modules.Content.AddEntityState(typeof(SkillStates.Shield));
            Modules.Content.AddEntityState(typeof(SkillStates.ShieldDefault));
            Modules.Content.AddEntityState(typeof(SkillStates.ShieldAlt));
            Modules.Content.AddEntityState(typeof(SkillStates.SlashPassive));
            Modules.Content.AddEntityState(typeof(SkillStates.ThrowBomb));
            Modules.Content.AddEntityState(typeof(SkillStates.Bike));
            Modules.Content.AddEntityState(typeof(SkillStates.BikeStart));
            Modules.Content.AddEntityState(typeof(SkillStates.CancelBike));
        }
    }
}
