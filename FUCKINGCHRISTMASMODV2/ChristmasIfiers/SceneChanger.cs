using HarmonyLib;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Train;
using ULTRAKILL.Cheats;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers
{

    [HarmonyPatch]
    public class SceneChanger
    {
        public static Light mainLight;

        public static Color ambientLightColor = new Color(0.1f, 0.1f, 0.2f);

        public static Color mainLightColor = new Color(1f, 0.8f, 0.6f);

        public static float mainLightIntensity = 0.8f;

        public static int numberOfChristmasLights = 50;

        public static Color skyboxColor = new Color(0f, 0f, 0.1f);

        public static bool enableFog = true;

        public static Color fogColor = new Color(0.15f, 0.15f, 0.2f);

        public static float fogDensity = 0.02f;

        public static void Init()
        {
            MaterialSwapper.OnFinish += Done;
        }

        private static void Done()
        {
            Setup();

            HurtZone[] hurtZones = ModConfig.RemoveFire.Value
                ? Object.FindObjectsOfType<HurtZone>(true)
                : new HurtZone[0];
            foreach (var zone in hurtZones)
            {
                if (zone.damageType == EnviroDamageType.Burn || zone.damageType == EnviroDamageType.WeakBurn)
                {
                    Object.Destroy(zone); // No More ZONE
                }
            }

            ExplosionController[] controllers = ModConfig.RemoveFire.Value
                ? Object.FindObjectsByType<ExplosionController>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                : new ExplosionController[0];
            foreach (var con in controllers)
            {
                if (con.gameObject.name.ToLower().Contains("fire"))
                {
                    Object.Destroy(con.gameObject); // no more fire
                }
            }

            ItemIdentifier[] items = ModConfig.CookieSkulls.Value
                ? Object.FindObjectsByType<ItemIdentifier>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                : new ItemIdentifier[0];
            foreach (var item in items)
            {
                Transform skul = item.transform.Find("NewSkull");

                if (skul != null)
                {
                    GameObject cookies = Object.Instantiate(Plugin.SkullReplacer, item.transform);
                    Object.Destroy(skul.gameObject);
                }
            }

            if (ModConfig.IndividualLevelChanges.Value)
            {
                if(SceneHelper.CurrentScene == "Level 8-1")
                    ChangeEightOneChristmasShit();
               
            }
            if (SceneHelper.CurrentScene == "Level 7-3")
                ReplaceFeedIt();
            if (SceneHelper.CurrentScene == "Level 5-4")
                FixSoftlock();
        }

        static void FixSoftlock()
        {
            // in FixSoftlock
            Plugin.Logger.LogInfo("AAAAAAAAAAAAAAAAAAAAAAAAA");
            if (!ModConfig.SolidWater.Value) return;
            
            GameObject activator = GameObject.FindObjectOfType<PlayerActivator>().gameObject;
            Plugin.Logger.LogInfo(activator.name);
            activator.transform.position += Vector3.up; 
        }

        static void ReplaceFeedIt()
        { 
            if (!ModConfig.HudMessages.Value) return;
            GameObject canv = GameObject.FindObjectOfType<OptionsMenuToManager>().gameObject;
            var feed = canv.transform.Find("Feed It");

            feed.GetComponent<TMP_Text>().text = "S P R E A D   T H E   C H E E R .";
        }
        static GameObject FindRootByName(string name)
        {
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
                if (go.name == name) return go;
            return null;
        }

        public static void ChangeEightOneChristmasShit()
        {
            Transform tease = FindRootByName("Outside").transform.Find("14 - Rooftops/14 Nonstuff/GeryonTease");

            Transform rig = tease.Find("Geryon_Rig");
            Transform parent = rig.Find("Armature/ROOT/Pelvis");

            if (Plugin.SleighGeryon == null) return;

            SkinnedMeshRenderer[] rends = rig.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (var rend in rends)
            {
                rend.enabled = false;
            }

            GameObject createdGeryonSleigh = Object.Instantiate(Plugin.SleighGeryon, parent);

        }

        public static void Setup()
        {
            if (!ModConfig.LightChanges.Value) return;

            SetupFog();
            SetupAmbientLighting();
            SetupMainLighting();
        }

        public static void Update()
        {
            Setup();
        }

        private static void SetupFog()
        {
            RenderSettings.fog = RenderSettings.fog;
            if (RenderSettings.fog)
            {
                RenderSettings.fogColor = fogColor;
                RenderSettings.fogMode = (FogMode)2;
                RenderSettings.fogDensity = fogDensity;
            }
        }

        private static void SetupAmbientLighting()
        {
            RenderSettings.ambientMode = (AmbientMode)3;
            RenderSettings.ambientLight = ambientLightColor;
            if (RenderSettings.skybox != null)
            {
                RenderSettings.skybox = RenderSettings.skybox;
                RenderSettings.skybox.SetColor("_Tint", skyboxColor);
            }
            else
            {
                Debug.LogWarning("Skybox material is not assigned!");
            }
        }

        private static void SetupMainLighting()
        {
            if (mainLight == null)
            {
                foreach (Light item in GameObject.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    item.color = mainLightColor;
                    item.intensity = mainLightIntensity;
                    item.shadows = (LightShadows)2;
                }
            }
            if ((Object)(object)mainLight != (Object)null)
            {
                mainLight.color = mainLightColor;
                mainLight.intensity = mainLightIntensity;
                mainLight.shadows = (LightShadows)2;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TimeOfDayChanger), "Activate")]
        private static void ActivatePostfix(TimeOfDayChanger __instance)
        {
            if (!ModConfig.LightChanges.Value) return;

            __instance.fogColor = fogColor;
            RenderSettings.skybox.SetColor("_Tint", skyboxColor);
            if (__instance.newSky != null)
            {
                __instance.newSky.SetColor("_Tint", skyboxColor);
            }
            Light[] newLights = __instance.newLights;
            foreach (Light val in newLights)
            {
                val.color = mainLightColor;
                val.intensity = mainLightIntensity;
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Streetcleaner), nameof(Streetcleaner.Awake))]
        public static void ReplaceFire(Streetcleaner __instance)
        {
            if (!ModConfig.StreetCleanerSnow.Value) return;

            if (Plugin.SnowCleanerParticle != null && __instance.firePoint != null)
            {
                GameObject createdSnow = Object.Instantiate(Plugin.SnowCleanerParticle, __instance.firePoint.transform.parent);
                Object.Destroy(__instance.firePoint);
                __instance.firePoint = createdSnow;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerActivator), nameof(PlayerActivator.Activate))]
        public static void Fix54Softlock(PlayerActivator __instance)
        {
            if (!ModConfig.SolidWater.Value) return;
            if (SceneHelper.CurrentScene != "Level 5-4") return;
            Transform Target = GameObject.FindObjectOfType<CheckPoint>().transform;
            var check = Target.GetComponent<CheckPoint>();
            Teleport(Target, Target.GetComponent<CheckPoint>());
            if (check)
            {
                check.toActivate.SetActive(true);
                if (check.doorsToUnlock.Length != 0)
                {
                    foreach (Door door in check.doorsToUnlock)
                    {
                        if (door.locked)
                        {
                            door.Unlock();
                        }
                        if (door.startOpen)
                        {
                            door.Open(false, false);
                        }
                    }
                }
                UnityEvent onRestart = check.onRestart;
                if (onRestart != null)
                {
                    onRestart.Invoke();
                }
            }
        }

        static void Teleport(Transform target, CheckPoint checkpoint = null)
        {
            NewMovement instance = MonoSingleton<NewMovement>.Instance;
            CameraController instance2 = MonoSingleton<CameraController>.Instance;
            if (instance.sliding)
            {
                instance.StopSlide();
            }
            if (instance.boost)
            {
                instance.boost = false;
            }
            instance.transform.position = target.position + target.up * 1.25f;
            instance.rb.position = instance.transform.position;
            instance.rb.velocity = Vector3.zero;
            instance.rb.SetCustomGravityMode(false);
            instance2.gravityRotation = Quaternion.identity;
            instance2.gravityVec = Physics.gravity.normalized;
            instance2.rotationOffset = Quaternion.identity;
            instance2.transitionRotationZ = 0f;
            instance2.transitionRotationZSmooth = 0f;
            instance2.tiltRotationZ = 0f;
            instance2.tiltRotationZSmooth = 0f;
            float num = target.rotation.eulerAngles.y + 0.01f;
            if (instance.transform.parent && instance.transform.parent.gameObject.CompareTag("Moving"))
            {
                num -= instance.transform.parent.rotation.eulerAngles.y;
            }
            instance2.ResetCamera(num, 0f);
            instance2.ApplyRotations(false);
            if (checkpoint != null && checkpoint.activated)
            {
                instance.rb.SetCustomGravity(checkpoint.gravity);
                instance.rb.SetCustomGravityMode(true);
                instance2.Transform(Matrix4x4.identity, new Vector3?(checkpoint.gravity), null);
            }
            instance.gc.heavyFall = false;
            if (MonoSingleton<PlayerTracker>.Instance.playerType == PlayerType.Platformer)
            {
                MonoSingleton<PlatformerMovement>.Instance.transform.position = target.position;
                MonoSingleton<PlatformerMovement>.Instance.rb.velocity = Vector3.zero;
                MonoSingleton<PlatformerMovement>.Instance.playerModel.rotation = target.rotation;
                MonoSingleton<PlatformerMovement>.Instance.SnapCamera();
            }
            MonoSingleton<OptionsManager>.Instance.UnFreeze();
            MonoSingleton<PlayerTracker>.Instance.LevelStart();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Idol), nameof(Idol.Awake))]
        public static void ReplaceIdol(Idol __instance)
        {
            if (!ModConfig.IdolSnowman.Value) return;

            if (Plugin.Snowman != null && __instance.transform.Find("Model") != null)
            {
                GameObject createdSnow = Object.Instantiate(Plugin.Snowman, __instance.transform.Find("Model"));
            }
        }

        [HarmonyPatch(typeof(SeasonalHats))]
        internal class ChrismasHat
        {
            [HarmonyPatch("Start")]
            [HarmonyPostfix]
            public static void Awake_Postfix(SeasonalHats __instance)
            {
                __instance.christmas.SetActive(true);
            }
        }
        [HarmonyPatch(typeof(DisabledEnemiesChecker), nameof(DisabledEnemiesChecker.Update))]
        [HarmonyPostfix]
        public static void DontSpawnLevi(DisabledEnemiesChecker __instance)
        {
            if (!__instance.activated && MonoSingleton<StatsManager>.Instance && MonoSingleton<StatsManager>.Instance.levelStarted && SceneHelper.CurrentScene == "Level 5-4"
                && ModConfig.SolidWater.Value)
            {
                __instance.activated = true;
                __instance.Activate();
            }
        }

        [HarmonyPatch(typeof(Grenade), nameof(Grenade.Start))]
        [HarmonyPostfix]
        public static void ReplaceModel(Grenade __instance)
        {
            if (!ModConfig.FireworkRockets.Value) return;
            if (!__instance.rocket) return;

            GameObject rocketModel = Object.Instantiate(Plugin.Firework, __instance.transform);
            var modelChild = __instance.transform.Find("Model");
            if (modelChild != null)
                Object.Destroy(modelChild.gameObject);
        }

        [HarmonyPatch(typeof(Explosion), nameof(Explosion.Start))]
        [HarmonyPostfix]
        public static void FireworkExplosion(Explosion __instance)
        {
            if (!ModConfig.FireworkExplosions.Value) return;

            GameObject rocketModel = Object.Instantiate(Plugin.FireworkExplosion, __instance.transform.position, Plugin.FireworkExplosion.transform.rotation);
        }
    }

    [HarmonyPatch(typeof(PrefsManager))]
    public class DontHaveHeat
    {
        [HarmonyPatch(nameof(PrefsManager.GetBoolLocal))]
        [HarmonyPostfix]
        public static void Local(ref bool __result, string key, bool fallback = false)
        {
            if (ModConfig.DisableHeatwaves.Value && key == "disableHeatwaves") __result = true; // always return true if heatwave disabling
        }
        [HarmonyPatch(nameof(PrefsManager.GetBool))]
        [HarmonyPostfix]
        public static void GlobalIG(ref bool __result, string key, bool fallback = false)
        {
            if (ModConfig.DisableHeatwaves.Value && key == "disableHeatwaves") __result = true; // always return true if heatwave disabling
        }
    }

    [HarmonyPatch(typeof(ShopZone))]
    public class CoolMusic
    {
        [HarmonyPatch(nameof(ShopZone.Start))]
        [HarmonyPostfix]
        public static void musice(ShopZone __instance)
        {
            if (!ModConfig.ShopMusic.Value || Plugin.ChristmasMusic == null) return;

            __instance.music.clip = Plugin.ChristmasMusic;
        }
    }

    [HarmonyPatch(typeof(Tram))]
    public class TramSleigh
    {
        [HarmonyPatch(nameof(Tram.Awake))]
        [HarmonyPostfix]
        public static void Sleigh(Tram __instance)
        {
            if (!ModConfig.SleighTram.Value) return;
            if (Plugin.Sleigh == null) return;
            MeshRenderer[] renderers = __instance.transform.Find("Geometry").GetComponentsInChildren<MeshRenderer>();
            foreach (var rend in renderers)
            {
                rend.enabled = false;
            }

            Object.Instantiate(Plugin.Sleigh, __instance.transform);
        }
    }
}