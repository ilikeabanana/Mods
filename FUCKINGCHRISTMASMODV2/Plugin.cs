using BepInEx;
using BepInEx.Logging;
using FUCKINGCHRISTMASMOD.ChristmasIfiers;
using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ULTRAKILL.Portal;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.ParticleSystem.PlaybackState;

namespace FUCKINGCHRISTMASMOD
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static bool IgnoreObject(GameObject obj)
        {
            if (obj.name.Contains("Sleigh")) return true;
            if (obj.name.ToLower().Contains("christmas")) return true;
            return IsChildOfPlayer(obj) || IsEnemy(obj);
        }

        public static bool IsEnemy(GameObject obj)
        {
            return LayerMaskDefaults.IsMatchingLayer(obj.layer, LMD.Enemies) || obj.layer == 9 || obj.GetComponent<SkinnedMeshRenderer>() != null;
        }

        public static bool IsChildOfPlayer(GameObject obj)
        {
            if (NewMovement.Instance == null) return false;
            return obj.transform.IsChildOf(NewMovement.Instance.transform);
        }

        internal static new ManualLogSource Logger { get; private set; } = null!;
        Harmony Harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        public static Plugin Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            Logger = base.Logger;

            // Config must be bound before any patch or feature runs
            ModConfig.Bind(Config);

            Harmony.PatchAll();
            BundleLoader.Load();
            // Plugin startup logic
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
            gameObject.hideFlags = HideFlags.DontSaveInEditor;

            MaterialSwapper.Init();
            SceneChanger.Init();
            TreeChristmas.Init();
            WaterToIce.Init();
            Border.Init();
            MusicReplacer.Init();

            SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        }

        GameObject snowPart = null;
        public static GameObject christmasTree = null;
        public static GameObject BorderUI = null;
        public static GameObject SkullReplacer = null;
        public static GameObject Snowball = null;
        public static GameObject SnowCleanerParticle = null;
        public static GameObject Sleigh = null;
        public static GameObject SleighGeryon = null;
        public static GameObject Firework = null;
        public static GameObject ChristmasLights = null;
        public static GameObject FireworkExplosion = null;
        public static GameObject Snowman = null;
        public static Material ThickestIce = null;
        public static Material ArchangelPainting = null;
        public static AudioClip ChristmasMusic = null;

        public static List<AudioClip> MusicReplacements = new List<AudioClip>();
        const string warningKey = "SEEN_PORTAL_WARNING_CHRISTMAS";

        public bool HasSeenWarning
        {
            get
            {
                return PlayerPrefs.GetInt(warningKey, 0) == 1;
            }
            set
            {
                PlayerPrefs.SetInt(warningKey, value ? 1 : 0);
            }
        }

        private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            if (ModConfig.Snow.Value && snowPart != null && NewMovement.Instance != null)
            {
                GameObject snow  = Instantiate(snowPart, NewMovement.Instance.transform);
                var main = snow.GetComponent<ParticleSystem>().main;
                main.maxParticles = ModConfig.MaxSnow.Value;


                Portal portal = FindObjectOfType<Portal>();
                if(portal != null && !HasSeenWarning)
                {
                    HasSeenWarning = true;
                    HudMessageReceiver.Instance.SendHudMessage("<color=orange>Warning</color>. Levels with portals can lag alot when snow is enabled, reduce particle amount or disable snow if it lags too much");
                }

                foreach (var part in GameObject.FindObjectsByType<EnviroParticle>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
                {
                    if (part.gameObject.name.ToLower().Contains("rain")) Destroy(part.gameObject);
                } // remove all the rain
            }
        }

        public static void Coroutine(IEnumerator numerator)
        {
            Instance.StartCoroutine(numerator);
        }

        private void Update()
        {
            if (BundleLoader.alrLoaded && snowPart == null)
            {
                snowPart = BundleLoader.LoadObject("Snowing.prefab");
                ThickestIce = BundleLoader.LoadMat("IceThickest.mat"); // Assets/Modding/Christmas/IceThickest.mat
                ArchangelPainting = BundleLoader.LoadMat("Paintings/ArchangelsChristmas.mat"); // Assets/Modding/Christmas/IceThickest.mat
                christmasTree = BundleLoader.LoadObject("ChristmasTree.prefab");
                SkullReplacer = BundleLoader.LoadObject("CokieAndMilkSkullReplacement.prefab");
                BorderUI = BundleLoader.LoadObject("BorderUI.prefab");
                Snowball = BundleLoader.LoadObject("Snowball.prefab");
                Firework = BundleLoader.LoadObject("MinecraftFirework.prefab");
                Sleigh = BundleLoader.LoadObject("SleighTram.prefab");
                SleighGeryon = BundleLoader.LoadObject("SleighGeryon.prefab");
                Snowman = BundleLoader.LoadObject("Snowman.prefab");
                FireworkExplosion = BundleLoader.LoadObject("FireworkExplosion.prefab");
                SnowCleanerParticle = BundleLoader.LoadObject("Snow.prefab");
                ChristmasLights = BundleLoader.LoadObject("ChristmasLight/Christmaslightt.prefab");
                ChristmasMusic = BundleLoader.LoadSound("ChristmasTerminal.mp3");

                LoadMuzic();
            }

            SceneChanger.Update();
        }

        void LoadMuzic()
        {
            if (MusicReplacements.Count > 0) return;
            MusicReplacements.Add(BundleLoader.LoadSound("Music/everywhereyoulook.mp3"));
            MusicReplacements.Add(BundleLoader.LoadSound("Music/iwantyou.mp3"));
            MusicReplacements.Add(BundleLoader.LoadSound("Music/jollypost status.wav"));
            MusicReplacements.Add(BundleLoader.LoadSound("Music/merrychristmas.mp3"));

        }
    }



    [HarmonyPatch]
    public class Patches
    {
        [HarmonyPatch(typeof(Punch), nameof(Punch.AltHit))]
        [HarmonyPostfix]
        public static void Awake_Postfix(Punch __instance, Transform target)
        {
            if (ModConfig.Snowball.Value && LayerMaskDefaults.IsMatchingLayer(target.gameObject.layer, LMD.Environment) && !__instance.holding)
            {
                GameObject val = Object.Instantiate<GameObject>(Plugin.Snowball);
                __instance.ForceHold(val.GetComponent<ItemIdentifier>());
            }
        }
        [HarmonyPatch(typeof(LeaderboardController), nameof(LeaderboardController.CanSubmitScores), MethodType.Getter)]
        [HarmonyPostfix]
        private static void BlockLeaderboardScores(ref bool __result)
        {

            if (ModConfig.Snowball.Value ||
                (SceneHelper.CurrentScene == "5-4" && ModConfig.SolidWater.Value))
            {
                __result = false;
            }
            
        }
    }


}