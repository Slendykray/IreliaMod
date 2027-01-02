using HG;
using RoR2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace IreliaMod.Survivors.Irelia.Components
{
    public class QuoteController : MonoBehaviour
    {
        private bool startPlayed;

        private bool obliteratePlayed;

        private CharacterBody characterBody;

        private void Awake()
        {
            this.characterBody = base.GetComponent<CharacterBody>();

            TeleporterInteraction.onTeleporterFinishGlobal += TeleporterInteraction_onTeleporterFinishGlobal;

            On.RoR2.Inventory.UpdateEffectiveItemStacks += Inventory_UpdateEffectiveItemStacks;

            On.RoR2.GlobalEventManager.OnCharacterDeath += GlobalEventManager_OnCharacterDeath;

            On.EntityStates.Interactables.MSObelisk.ReadyToEndGame.OnEnter += ReadyToEndGame_OnEnter;

            VehicleSeat.onPassengerExitGlobal += OnPassengerExit;
        }

        private void ReadyToEndGame_OnEnter(On.EntityStates.Interactables.MSObelisk.ReadyToEndGame.orig_OnEnter orig, EntityStates.Interactables.MSObelisk.ReadyToEndGame self)
        {
            orig(self);

            if (!obliteratePlayed)
            {
                obliteratePlayed = true;
                Util.PlaySound("Play_Obliterate", base.gameObject);
            }

    
        }

        private void OnPassengerExit(VehicleSeat seat, GameObject passenger)
        {
            if (startPlayed || passenger != gameObject || !seat.GetComponent<SurvivorPodController>()) return;

            startPlayed = true;
            Util.PlaySound("Play_FirstLevelStart", gameObject);
        }

        private void GlobalEventManager_OnCharacterDeath(On.RoR2.GlobalEventManager.orig_OnCharacterDeath orig, GlobalEventManager self, DamageReport damageReport)
        {
            orig(self, damageReport);


            if (!NetworkServer.active) return;

            CharacterBody victim = damageReport.victimBody;
            if (!victim) return;

            if (victim == characterBody)
            {
                Util.PlaySound("Play_Death", base.gameObject);
            }      

            if (victim.bodyIndex == RoR2.BodyCatalog.FindBodyIndex("BrotherHurtBody"))
            {
                Util.PlaySound("Play_MithrixKill", base.gameObject);
            }


            if (victim.bodyIndex == RoR2.BodyCatalog.FindBodyIndex("MiniVoidRaidCrabBodyPhase3"))
            {
                Util.PlaySound("Play_VoidlingKill", base.gameObject);
            }
        }

        private void Inventory_UpdateEffectiveItemStacks(On.RoR2.Inventory.orig_UpdateEffectiveItemStacks orig, Inventory self, ItemIndex itemIndex)
        {
            int oldCount = self.GetItemCountEffective(itemIndex);

            orig(self, itemIndex);

            if (self.GetItemCountEffective(itemIndex) <= oldCount)
                return;

            CharacterMaster master = self.GetComponent<CharacterMaster>();

            if (!master)
                return;

            CharacterBody body = master.GetBody();

            if (!body || body != characterBody)
                return;

     
            if (itemIndex == ItemCatalog.FindItemIndex("BleedOnHit"))
            {
                Util.PlaySound("Play_TakingTriTippedDagger", base.gameObject);
            }

            if (itemIndex == ItemCatalog.FindItemIndex("Dagger"))
            {
                Util.PlaySound("Play_TakingCeremonialDagger", base.gameObject);
            }

            if (itemIndex == ItemCatalog.FindItemIndex("Icicle"))
            {
                Util.PlaySound("Play_TakeFrostRelic", base.gameObject);
            }



            if (itemIndex == ItemCatalog.FindItemIndex("Firework"))
            {
                Util.PlaySound("Play_TakingBundleofFireworks", base.gameObject);
            }

            if (itemIndex == ItemCatalog.FindItemIndex("Crowbar"))
            {
                Util.PlaySound("Play_TakingCrowbar", base.gameObject);
            }

            if (itemIndex == ItemCatalog.FindItemIndex("UtilitySkillMagazine"))
            {
                Util.PlaySound("Play_TakingHardlightAferburner", base.gameObject);
            }
        }

        private void TeleporterInteraction_onTeleporterFinishGlobal(TeleporterInteraction obj)
        {
            Util.PlaySound("Play_Random_Clear", base.gameObject);
        }

        private void OnDestroy()
        {
            TeleporterInteraction.onTeleporterFinishGlobal -= TeleporterInteraction_onTeleporterFinishGlobal;

            On.RoR2.Inventory.UpdateEffectiveItemStacks -= Inventory_UpdateEffectiveItemStacks;

            On.RoR2.GlobalEventManager.OnCharacterDeath -= GlobalEventManager_OnCharacterDeath;
 
            On.EntityStates.Interactables.MSObelisk.ReadyToEndGame.OnEnter -= ReadyToEndGame_OnEnter;

            VehicleSeat.onPassengerExitGlobal -= OnPassengerExit;
        }
    }
}

