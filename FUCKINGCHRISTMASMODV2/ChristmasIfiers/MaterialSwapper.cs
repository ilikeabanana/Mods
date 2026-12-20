using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers
{
    [HarmonyPatch]
    public class MaterialSwapper
    {
        public static Material snow;
        public static Material ice;
        public static Material redIce;
        public static Material iceLight;

        public static UnityAction OnFinish;

        /// <summary>
        /// Water: I mean, yeah thats water
        /// Mulch: the mulch flowing in prelude
        /// Corpses: the water in 5-2
        /// Tornado: vortex in 5-4
        /// Vein and Flesh: to turn gluttony into an icy enviroment
        /// </summary>
        static readonly string[] waterNames = { "water", "mulch", "corpses", "tornado", "mouth", "flesh", "vein", "minced", "faces", "lava", "acid" };
        static readonly string[] glassNames = { "glass" };

        /// <summary>
        /// Anything fleshy. These get Plugin.ThickestIce instead of regular ice.
        /// </summary>
        static readonly string[] fleshNames = { "mouth", "flesh", "vein", "minced", "faces" };

        public static void Init()
        {
            snow = Addressables.LoadAssetAsync<Material>("Assets/Materials/Snow.mat").WaitForCompletion(); // Load the snow
            ice = Addressables.LoadAssetAsync<Material>("Assets/Materials/IceThicker.mat").WaitForCompletion(); // Load the ice
            iceLight = Addressables.LoadAssetAsync<Material>("Assets/Materials/Ice.mat").WaitForCompletion(); // Load the ice

            redIce = new Material(ice);
            redIce.color = Color.red;

            SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        }

        private static void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            // Replace() always runs because it fires OnFinish (trees, lights, etc. depend on it).
            // The material swapping inside it is what the config toggles.
            Plugin.Coroutine(delayedReplace());

            if (ModConfig.SnowySand.Value)
                PostProcessV2_Handler.Instance.sandTex = snow.mainTexture;
        }

        static IEnumerator delayedReplace()
        {
            yield return new WaitForSeconds(0.25f);
            Replace();
        }

        public static void Replace()
        {
            GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var obj in allObjects)
            {
                ReplaceStaticStatue(obj);

                if (ModConfig.MaterialChanger.Value)
                    ReplaceObjectMaterial(obj);
            }

            StatueFake[] allStatues = Object.FindObjectsByType<StatueFake>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var statue in allStatues)
            {
                ReplaceStatue(statue.gameObject);
            }
            OnFinish?.Invoke();
        }

        const string StatueName = "Statue";

        static void ReplaceStaticStatue(GameObject obj)
        {
            if (obj.name.StartsWith(StatueName) && obj.transform.Find("CerberusStatic") != null)
            {
                ReplaceStatue(obj.transform.Find("CerberusStatic").gameObject);
            }
        }

        public static void ReplaceStatue(GameObject stat)
        {
            if (!ModConfig.IcyCerberus.Value) return;

            stat.transform.Find("Cerberus").GetComponent<Renderer>().material = ice;
            stat.transform.Find("Cerberus_Fused").GetComponent<Renderer>().material = ice;
        }

        [HarmonyPatch(typeof(StatueBoss), nameof(StatueBoss.Start))]
        [HarmonyPostfix]
        public static void IcyCerberus(StatueBoss __instance)
        {
            if (!ModConfig.IcyCerberus.Value) return;

            Plugin.Logger.LogInfo("Replacing this stupid ass unjolly statue");
            EnemySimplifier[] simplifiers = __instance.GetComponentsInChildren<EnemySimplifier>(true);
            foreach (var simp in __instance.GetComponentsInChildren<EnemySimplifier>(true))
            {
                // stops UpdateColors() from tinting your ice
                simp.ignoreCustomColor = true;

                // replace every material slot, not just the first
                Renderer rend = simp.GetComponent<Renderer>();
                if (rend != null)
                {
                    var mats = new Material[rend.sharedMaterials.Length];
                    for (int i = 0; i < mats.Length; i++) mats[i] = ice;
                    rend.materials = mats;
                }

                simp.originalMaterial = ice;
                simp.originalMaterial2 = ice;
                simp.originalMaterial3 = ice;
                simp.enragedMaterial = redIce;

                // only replace these if they exist, otherwise SetOutline may index past matList
                if (simp.simplifiedMaterial != null) simp.simplifiedMaterial = ice;
                if (simp.simplifiedMaterial2 != null) simp.simplifiedMaterial2 = ice;
                if (simp.simplifiedMaterial3 != null) simp.simplifiedMaterial3 = ice;
                if (simp.enragedSimplifiedMaterial != null) simp.enragedSimplifiedMaterial = redIce;

                // null means Awake hasn't run; it'll build everything from the values above
                if (simp.materialDict == null) continue;

                if (rend != null) simp.matList = rend.materials;

                simp.materialDict[EnemySimplifier.MaterialState.normal] = ice;
                simp.materialDict[EnemySimplifier.MaterialState.simplified] = ice;
                simp.materialDict[EnemySimplifier.MaterialState.enraged] = redIce;
                simp.materialDict[EnemySimplifier.MaterialState.enragedSimplified] = redIce;
            }
        }

        static bool NameContainsAny(string name, string[] keywords)
        {
            if (string.IsNullOrEmpty(name)) return false;

            string lower = name.ToLower();
            foreach (var keyword in keywords)
            {
                if (lower.Contains(keyword)) return true;
            }
            return false;
        }

        static bool isWaterName(string name) => NameContainsAny(name, waterNames);

        static bool isFleshName(string name) => NameContainsAny(name, fleshNames);
        static bool isGlassName(string name) => NameContainsAny(name, glassNames);

        public static bool isWater(GameObject obj)
        {
            if (obj == null) return false;

            if (isWaterName(obj.name)) return true;

            return obj.transform.parent != null
                && isWaterName(obj.transform.parent.gameObject.name);
        }

        public static bool isWater(Material mat)
        {
            if (mat == null) return false;

            if (isWaterName(mat.name)) return true;

            return false;
        }

        public static bool isWater(Renderer rend)
        {
            if (rend == null) return false;

            foreach (var mat in rend.sharedMaterials)
            {
                if (isWater(mat)) return true;
            }
            return false;
        }

        public static bool isFlesh(Renderer rend)
        {
            if (rend == null) return false;

            foreach (var mat in rend.sharedMaterials)
            {
                if (isFlesh(mat)) return true;
            }
            return false;
        }

        public static bool isFlesh(GameObject obj)
        {
            if (obj == null) return false;

            if (isFleshName(obj.name)) return true;

            return obj.transform.parent != null
                && isFleshName(obj.transform.parent.gameObject.name);
        }

        public static bool isFlesh(Material mat)
        {
            if (mat == null) return false;

            return isFleshName(mat.name);
        }

        public static bool isGlass(Renderer rend)
        {
            if (rend == null) return false;

            foreach (var mat in rend.sharedMaterials)
            {
                if (isGlass(mat)) return true;
            }
            return false;
        }

        public static bool isGlass(GameObject obj)
        {
            if (obj == null) return false;

            if (isGlassName(obj.name)) return true;

            return obj.transform.parent != null
                && isGlassName(obj.transform.parent.gameObject.name);
        }

        public static bool isGlass(Material mat)
        {
            if (mat == null) return false;

            return isGlassName(mat.name);
        }

        public static void ReplaceObjectMaterial(GameObject obj)
        {
            if (Plugin.IgnoreObject(obj)) return;
            Renderer rend = obj.GetComponent<Renderer>();
            obj.isStatic = false; // yeh

            if (rend is ParticleSystemRenderer) return; // dont affect particles

            bool water = isWater(obj);
            bool flesh = isFlesh(obj);

            if (water || flesh || isFlesh(rend) || isWater(rend))
            {
                if (obj.TryGetComponent<ScrollingTexture>(out var tex)) Object.Destroy(tex);
                if (obj.TryGetComponent<AnimatedTexture>(out var anim)) Object.Destroy(anim);
            }

            ReplaceMaterial(rend, water, flesh);
        }

        const string SurfaceTypeProp = "_SurfaceType";

        const int SnowSurfaceType = 20;

        static void SetSurfaceTypeSnow(Material mat)
        {
            if (mat != null && mat.HasProperty(SurfaceTypeProp))
                mat.SetFloat(SurfaceTypeProp, SnowSurfaceType);
        }

        public static void ReplaceMaterial(Renderer rend, bool water = false, bool flesh = false)
        {
            if (rend == null || snow == null) return;

            var original = rend.sharedMaterials;
            var mats = new Material[original.Length];
            for (int i = 0; i < original.Length; i++)
            {
                if (original[i] == null) continue; // leaves null, which was already null, so fine

                // Fleshy stuff becomes the thickest ice, if it exists
                if (Plugin.ThickestIce != null && (flesh || isFlesh(original[i])))
                {
                    mats[i] = Plugin.ThickestIce;
                    continue;
                }

                if (water || isWater(original[i]))
                {
                    mats[i] = ice;
                    continue;
                }

                if (isGlass(original[i]))
                {
                    mats[i] = iceLight;
                    continue;
                }

                if (original[i].name.Contains("Grass"))
                {
                    original[i].color = Color.white;
                    mats[i] = original[i];
                    continue;
                }

                mats[i] = new Material(original[i]);
                ChangeTexture(mats[i]);
                SetSurfaceTypeSnow(mats[i]);
            }
            rend.sharedMaterials = mats;
        }

        public static int _BlendTex = Shader.PropertyToID("_BlendTex");
        public static LocalKeyword? VERTEX_BLENDING => field ??=
    DefaultReferenceManager.TryGetInstance(out var instance) && instance.masterShader
        ? new(instance.masterShader, "VERTEX_BLENDING")
        : null;
        public static void ChangeTexture(Material mat)
        {
            mat.mainTexture = snow.mainTexture;

            if (mat.HasTexture(_BlendTex) && mat.GetTexture(_BlendTex))
                mat.SetTexture(_BlendTex, snow.mainTexture);
        }

        [HarmonyPatch(typeof(SandificationZone), nameof(SandificationZone.Start))]
        [HarmonyPrefix]
        public static void MakeItSnowy(SandificationZone __instance)
        {
            if (!ModConfig.SnowySand.Value) return;

            Transform parent = __instance.transform.parent;
            if (parent == null) return;


            // particle replacement
            ParticleSystem sys = parent.GetComponent<ParticleSystem>();
            ParticleSystem.MainModule mainMod = sys.main;
            mainMod.startColor = new ParticleSystem.MinMaxGradient(Color.white, Color.gray);

            // torus replacement
            Transform torus = parent.Find("Torus");
            var torRend = torus.GetComponent<Renderer>();
            torRend.material = new Material(torRend.material);
            torRend.material.mainTexture = snow.mainTexture;

            // shockwave replacement
            Transform shock = parent.Find("Shockwave (1)");
            shock.GetComponent<SpriteRenderer>().color = Color.white;
        }
    }
}