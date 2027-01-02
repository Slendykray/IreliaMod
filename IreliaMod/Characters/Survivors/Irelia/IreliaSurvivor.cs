using BepInEx.Configuration;
using IreliaMod.Modules;
using IreliaMod.Modules.Characters;
using IreliaMod.Survivors.Irelia.Components;
using IreliaMod.Survivors.Irelia.SkillStates;
using RoR2;
using RoR2.Skills;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace IreliaMod.Survivors.Irelia
{
    public class IreliaSurvivor : SurvivorBase<IreliaSurvivor>
    {
        //used to load the assetbundle for this character. must be unique
        public override string assetBundleName => "ireliaassetbundle"; //if you do not change this, you are giving permission to deprecate the mod

        //the name of the prefab we will create. conventionally ending in "Body". must be unique
        public override string bodyName => "IreliaBody"; //if you do not change this, you get the point by now

        //name of the ai master for vengeance and goobo. must be unique
        public override string masterName => "IreliaMonsterMaster"; //if you do not

        //the names of the prefabs you set up in unity that we will use to build your character
        public override string modelPrefabName => "mdlIrelia";
        public override string displayPrefabName => "IreliaDisplay";

        public const string HENRY_PREFIX = IreliaPlugin.DEVELOPER_PREFIX + "_IRELIA_";

        //used when registering your survivor's language tokens
        public override string survivorTokenPrefix => HENRY_PREFIX;
        
        public override BodyInfo bodyInfo => new BodyInfo
        {
            bodyName = bodyName,
            bodyNameToken = HENRY_PREFIX + "NAME",
            subtitleNameToken = HENRY_PREFIX + "SUBTITLE",

            characterPortrait = assetBundle.LoadAsset<Texture>("texIreliaIcon"),
            bodyColor = new Color32(245, 37, 78, 255),
            sortPosition = 100,

            crosshair = Asset.LoadCrosshair("Standard"),
            podPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/NetworkedObjects/SurvivorPod"),

            maxHealth = 160f,
            healthRegen = 1.5f,
            armor = 0f,

            jumpCount = 1,
        };

        public override CustomRendererInfo[] customRendererInfos => new CustomRendererInfo[]
        {
                new CustomRendererInfo
                {
                    childName = "Model",
                },
                new CustomRendererInfo
                {
                    childName = "Blades",
                },
                new CustomRendererInfo
                {
                    childName = "BikeModel",
                }
        };
        
        public override UnlockableDef characterUnlockableDef => IreliaUnlockables.characterUnlockableDef;
        //public override ItemDisplaysBase itemDisplays => new IreliaItemDisplays();
        public override ItemDisplaysBase itemDisplays => null;

        //set in base classes
        public override AssetBundle assetBundle { get; protected set; }

        public override GameObject bodyPrefab { get; protected set; }
        public override CharacterBody prefabCharacterBody { get; protected set; }
        public override GameObject characterModelObject { get; protected set; }
        public override CharacterModel prefabCharacterModel { get; protected set; }
        public override GameObject displayPrefab { get; protected set; }

        public override void Initialize()
        {
            //uncomment if you have multiple characters
            //ConfigEntry<bool> characterEnabled = Config.CharacterEnableConfig("Survivors", "Henry");

            //if (!characterEnabled.Value)
            //    return;

            base.Initialize();
        }

        public override void InitializeCharacter()
        {
            //need the character unlockable before you initialize the survivordef
            IreliaUnlockables.Init();

            base.InitializeCharacter();

            //IreliaConfig.Init();
            IreliaStates.Init();
            IreliaTokens.Init();

            IreliaAssets.Init(assetBundle);
            IreliaBuffs.Init(assetBundle);

            InitializeEntityStateMachines();
            InitializeSkills();
            InitializeSkins();
            InitializeCharacterMaster();

            AdditionalBodySetup();

            AddHooks();
        }

        private void AdditionalBodySetup()
        {
            AddHitboxes();
            bodyPrefab.AddComponent<IreliaController>();
            displayPrefab.AddComponent<MenuSound>();
            bodyPrefab.AddComponent<QuoteController>();
            bodyPrefab.AddComponent<RadioController>();

            //bodyPrefab.AddComponent<HuntressTrackerComopnent>();
            //anything else here
        }

        public void AddHitboxes()
        {
            //example of how to create a HitBoxGroup. see summary for more details
            Prefabs.SetupHitBoxGroup(characterModelObject, "SwordGroup", "SwordHitbox");
        }

        public override void InitializeEntityStateMachines() 
        {
            //clear existing state machines from your cloned body (probably commando)
            //omit all this if you want to just keep theirs
            Prefabs.ClearEntityStateMachines(bodyPrefab);

            //the main "Body" state machine has some special properties
            Prefabs.AddMainEntityStateMachine(bodyPrefab, "Body", typeof(EntityStates.GenericCharacterMain), typeof(EntityStates.SpawnTeleporterState));
            //if you set up a custom main characterstate, set it up here
                //don't forget to register custom entitystates in your HenryStates.cs

            Prefabs.AddEntityStateMachine(bodyPrefab, "Weapon");
            Prefabs.AddEntityStateMachine(bodyPrefab, "Weapon2");
        }

        #region skills
        public override void InitializeSkills()
        {
            //remove the genericskills from the commando body we cloned
            Skills.ClearGenericSkills(bodyPrefab);
            //add our own
            AddPassiveSkill();
            AddPrimarySkills();
            AddSecondarySkills();
            AddUtiitySkills();
            AddSpecialSkills();
        }

        //skip if you don't have a passive
        //also skip if this is your first look at skills
        private void AddPassiveSkill()
        {
            bodyPrefab.AddComponent<PassiveController>();
            ////option 1. fake passive icon just to describe functionality we will implement elsewhere
            //bodyPrefab.GetComponent<SkillLocator>().passiveSkill = new SkillLocator.PassiveSkill
            //{
            //    enabled = true,
            //    skillNameToken = HENRY_PREFIX + "PASSIVE_NAME",
            //    skillDescriptionToken = HENRY_PREFIX + "PASSIVE_DESCRIPTION",
            //    //keywordToken = "KEYWORD_STUNNING",
            //    icon = assetBundle.LoadAsset<Sprite>("texPassiveIcon"),
            //};

            //option 2. a new SkillFamily for a passive, used if you want multiple selectable passives

            bodyPrefab.GetComponent<PassiveController>().passiveGenericSkill = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "PassiveSkill");

            SkillDef passiveSkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaPassiveStrike",
                skillNameToken = HENRY_PREFIX + "PASSIVE_STRIKE_NAME",
                skillDescriptionToken = HENRY_PREFIX + "PASSIVE_STRIKE_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("texPassiveIcon"),
            });
            Skills.AddSkillsToFamily(bodyPrefab.GetComponent<PassiveController>().passiveGenericSkill.skillFamily, passiveSkillDef1);

            SkillDef passiveSkillDef2 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaPassiveShuriken",
                skillNameToken = HENRY_PREFIX + "PASSIVE_SHURIKEN_NAME",
                skillDescriptionToken = HENRY_PREFIX + "PASSIVE_SHURIKEN_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("texPassiveIcon"),

            });
            Skills.AddSkillsToFamily(bodyPrefab.GetComponent<PassiveController>().passiveGenericSkill.skillFamily, passiveSkillDef2);
        }

        //if this is your first look at skilldef creation, take a look at Secondary first
        private void AddPrimarySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Primary);

            //the primary skill is created using a constructor for a typical primary
            //it is also a SteppedSkillDef. Custom Skilldefs are very useful for custom behaviors related to casting a skill. see ror2's different skilldefs for reference
            SteppedSkillDef primarySkillDef1 = Skills.CreateSkillDef<SteppedSkillDef>(new SkillDefInfo
                (
                    "IreliaSlash",
                    HENRY_PREFIX + "PRIMARY_SLASH_NAME",
                    HENRY_PREFIX + "PRIMARY_SLASH_DESCRIPTION",
                    assetBundle.LoadAsset<Sprite>("Primary"),
                    new EntityStates.SerializableEntityStateType(typeof(SkillStates.SlashCombo)),
                    "Weapon",
                    true
                ));
            //custom Skilldefs can have additional fields that you can set manually
            primarySkillDef1.stepCount = 4;
            primarySkillDef1.stepGraceDuration = 0.5f;


            Skills.AddPrimarySkills(bodyPrefab, primarySkillDef1);
        }

        private void AddSecondarySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Secondary);

            //here is a basic skill def with all fields accounted for
            SkillDef secondarySkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaDash",
                skillNameToken = HENRY_PREFIX + "SECONDARY_DASH_NAME",
                skillDescriptionToken = HENRY_PREFIX + "SECONDARY_DASH_DESCRIPTION",
                keywordTokens = new string[] { "KEYWORD_AGILE" },
                skillIcon = assetBundle.LoadAsset<Sprite>("Secondary"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Dash)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                baseRechargeInterval = 5f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,

            });

            Skills.AddSecondarySkills(bodyPrefab, secondarySkillDef1);
        }

        private void AddUtiitySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Utility);

            //here's a skilldef of a typical movement skill.
            SkillDef utilitySkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaEdge",
                skillNameToken = HENRY_PREFIX + "UTILITY_EDGE_NAME",
                skillDescriptionToken = HENRY_PREFIX + "UTILITY_EDGE_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("Utility"),
                keywordTokens = new string[] { "KEYWORD_STUNNING" },

                activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.BeginVanguardsEdge)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 10f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = true,
                forceSprintDuringState = false,
            });

            Skills.AddUtilitySkills(bodyPrefab, utilitySkillDef1);

            SkillDef utilitySkillDef2 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaBike",
                skillNameToken = HENRY_PREFIX + "UTILITY_BIKE_NAME",
                skillDescriptionToken = HENRY_PREFIX + "UTILITY_BIKE_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("Bike"),
                keywordTokens = new string[] { "KEYWORD_STUNNING" },

                activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Bike)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 20f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = true,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = true,
            });

            cancelSkillDef = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaCancelUtility",
                skillNameToken = HENRY_PREFIX + "UTILITY_BIKE_NAME",
                skillDescriptionToken = HENRY_PREFIX + "UTILITY_BIKE_DESCRIPTION",
                skillIcon = Addressables.LoadAssetAsync<Sprite>("RoR2/Base/UI/texGenericSkillIcons.png").WaitForCompletion(),
                //skillIcon = assetBundle.LoadAsset<Sprite>("Bike"),
                keywordTokens = new string[] { "KEYWORD_STUNNING" },

                activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.CancelBike)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.Death,

                baseRechargeInterval = 10f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = true,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = true,
            });

            Skills.AddUtilitySkills(bodyPrefab, utilitySkillDef2);
        }
        public static SkillDef cancelSkillDef;

        private void AddSpecialSkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Special);

            SkillDef specialSkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaShield",
                skillNameToken = HENRY_PREFIX + "SPECIAL_SHIELD_NAME",
                skillDescriptionToken = HENRY_PREFIX + "SPECIAL_SHIELD_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("Special"),
                keywordTokens = new string[] { "KEYWORD_STUNNING" },

                //activationState = new EntityStates.SerializableEntityStateType(typeof(EntityStates.Mage.Weapon.ChargeIcebomb)),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.ShieldDefault)),
                //setting this to the "weapon2" EntityStateMachine allows us to cast this skill at the same time primary, which is set to the "weapon" EntityStateMachine
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                baseRechargeInterval = 15f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = true,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = true,
                forceSprintDuringState = false,
            });

            Skills.AddSpecialSkills(bodyPrefab, specialSkillDef1);

            SkillDef specialSkillDef2 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "IreliaShieldAlt",
                skillNameToken = HENRY_PREFIX + "SPECIAL_SHIELDALT_NAME",
                skillDescriptionToken = HENRY_PREFIX + "SPECIAL_SHIELDALT_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("SpecialAlt"),
                keywordTokens = new string[] { "KEYWORD_AGILE", "KEYWORD_STUNNING"  },

                //activationState = new EntityStates.SerializableEntityStateType(typeof(EntityStates.Mage.Weapon.ChargeIcebomb)),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.ShieldAlt)),
                //setting this to the "weapon2" EntityStateMachine allows us to cast this skill at the same time primary, which is set to the "weapon" EntityStateMachine
                activationStateMachineName = "Weapon2",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                baseRechargeInterval = 15f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = true,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
            });

            Skills.AddSpecialSkills(bodyPrefab, specialSkillDef2);
        }
        #endregion skills
        
        #region skins
        public override void InitializeSkins()
        {
            ModelSkinController skinController = prefabCharacterModel.gameObject.AddComponent<ModelSkinController>();
            ChildLocator childLocator = prefabCharacterModel.GetComponent<ChildLocator>();

            CharacterModel.RendererInfo[] defaultRendererinfos = prefabCharacterModel.baseRendererInfos;

            List<SkinDef> skins = new List<SkinDef>();

            #region DefaultSkin
            //this creates a SkinDef with all default fields
            SkinDef defaultSkin = Skins.CreateSkinDef("DEFAULT_SKIN",
                assetBundle.LoadAsset<Sprite>("texSkinDefault"),
                defaultRendererinfos,
                prefabCharacterModel.gameObject);

            //these are your Mesh Replacements. The order here is based on your CustomRendererInfos from earlier
            //pass in meshes as they are named in your assetbundle
            //currently not needed as with only 1 skin they will simply take the default meshes
            //uncomment this when you have another skin
            defaultSkin.meshReplacements = Modules.Skins.getMeshReplacements(assetBundle, defaultRendererinfos,
                "meshIrelia",
                "meshBlade",
                "meshBike");

            //add new skindef to our list of skindefs. this is what we'll be passing to the SkinController
            skins.Add(defaultSkin);
            #endregion

            //uncomment this when you have a mastery skin
            #region MasterySkin

            ////creating a new skindef as we did before
            SkinDef masterySkin = Modules.Skins.CreateSkinDef(HENRY_PREFIX + "GUARDIAN_SKIN_NAME",
                assetBundle.LoadAsset<Sprite>("texSkinGuardian"),
                defaultRendererinfos,
                prefabCharacterModel.gameObject,
                null);

            ////adding the mesh replacements as above. 
            ////if you don't want to replace the mesh (for example, you only want to replace the material), pass in null so the order is preserved
            masterySkin.meshReplacements = Modules.Skins.getMeshReplacements(assetBundle, defaultRendererinfos,
                "meshIreliaGuardian",
                null,
                null);

            ////masterySkin has a new set of RendererInfos (based on default rendererinfos)
            ////you can simply access the RendererInfos' materials and set them to the new materials for your skin.
            masterySkin.rendererInfos[0].defaultMaterial = assetBundle.LoadMaterial("matIreliaGuardian");
            masterySkin.rendererInfos[1].defaultMaterial = assetBundle.LoadMaterial("matIreliaGuardian");
            masterySkin.rendererInfos[2].defaultMaterial = assetBundle.LoadMaterial("matIreliaBike_Guardian");

            ////here's a barebones example of using gameobjectactivations that could probably be streamlined or rewritten entirely, truthfully, but it works
            //masterySkin.gameObjectActivations = new SkinDef.GameObjectActivation[]
            //{
            //    new SkinDef.GameObjectActivation
            //    {
            //        gameObject = childLocator.FindChildGameObject("GunModel"),
            //        shouldActivate = false,
            //    }
            //};
            //simply find an object on your child locator you want to activate/deactivate and set if you want to activate/deacitvate it with this skin

            skins.Add(masterySkin);

            #endregion

            skinController.skins = skins.ToArray();
        }
        #endregion skins

        //Character Master is what governs the AI of your character when it is not controlled by a player (artifact of vengeance, goobo)
        public override void InitializeCharacterMaster()
        {
            //you must only do one of these. adding duplicate masters breaks the game.

            //if you're lazy or prototyping you can simply copy the AI of a different character to be used
            //Modules.Prefabs.CloneDopplegangerMaster(bodyPrefab, masterName, "Merc");

            //how to set up AI in code
            IreliaAI.Init(bodyPrefab, masterName);

            //how to load a master set up in unity, can be an empty gameobject with just AISkillDriver components
            //assetBundle.LoadMaster(bodyPrefab, masterName);
        }

        private void AddHooks()
        {
            R2API.RecalculateStatsAPI.GetStatCoefficients += RecalculateStatsAPI_GetStatCoefficients;
            //On.EntityStates.VagrantNovaItem.BaseVagrantNovaItemState.OnEnter += BaseVagrantNovaItemState_OnEnter;
        }

        private void BaseVagrantNovaItemState_OnEnter(On.EntityStates.VagrantNovaItem.BaseVagrantNovaItemState.orig_OnEnter orig, EntityStates.VagrantNovaItem.BaseVagrantNovaItemState self)
        {
            orig(self);

            if (self.attachedBody)
            {
                if (self.attachedBody.name.Contains(bodyName))
                {
                    GameObject.Destroy(self.chargeSparks);
                }
            }      
        }

        private void RecalculateStatsAPI_GetStatCoefficients(CharacterBody sender, R2API.RecalculateStatsAPI.StatHookEventArgs args)
        {
            int num = sender.GetBuffCount(IreliaBuffs.atkSpeedBuff);
            args.attackSpeedMultAdd += num * SlashCombo.buffCoefficient;

         

        }
    }
}