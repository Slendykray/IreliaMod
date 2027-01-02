using BepInEx.Configuration;
using IreliaMod.Modules;
using UnityEngine;

namespace IreliaMod.Survivors.Irelia
{
    public static class IreliaConfig
    {
        public static ConfigEntry<float> voiceVolume;
        public static ConfigEntry<float> radioVolume;

        public static ConfigEntry<bool> altSfx;

        public static ConfigEntry<bool> radio;

        public static ConfigEntry<KeyboardShortcut> radioHotkey;
        //public static ConfigEntry<KeyboardShortcut> driftHotkey;

        public static void Init()
        {
            voiceVolume = Config.BindAndOptions("Voice Lines", "Volume", 100f, min:0f, max: 100f);
          

            altSfx = Config.BindAndOptions("Voice Lines", "Alt SFX", true, description: "Enable alt sfx for different skins");


            radioVolume = Config.BindAndOptions("Bike", "RadioVolume", 50f, min: 0f, max: 100f);
            radio = Config.BindAndOptions("Bike", "Radio?", false, description: "Enable Neon Bike radio");
            radioHotkey = Config.BindAndOptions("Bike", "RadioHotkey", new KeyboardShortcut(KeyCode.None));

           


            //driftHotkey = Config.BindAndOptions("Bike", "DriftHotkey", new KeyboardShortcut(KeyCode.None));
        }
    }
}
