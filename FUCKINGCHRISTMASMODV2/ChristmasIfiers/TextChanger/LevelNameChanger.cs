using HarmonyLib;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers.TextChanger
{
    [HarmonyPatch]
    public class LevelNameChanger : BaseStringChanger
    {
        private static readonly LevelNameChanger Instance = new LevelNameChanger();
        protected override string JsonFileName => "levelnames.json";

        static Dictionary<string, string> layerTable;
        static Dictionary<string, string> levelTable;
        static Dictionary<string, string> actTable;

        public static void Init()
        {
            var tables = Instance.LoadTables();
            // Copy into a case-insensitive dictionary so "GLUTTONY" finds "gluttony"
            layerTable = new Dictionary<string, string>(
                GetTable(tables, "layername"), StringComparer.OrdinalIgnoreCase);
            levelTable = new Dictionary<string, string>(
                GetTable(tables, "levelname"), StringComparer.OrdinalIgnoreCase);
            actTable = new Dictionary<string, string>(
                GetTable(tables, "actname"), StringComparer.OrdinalIgnoreCase);
        }

        [HarmonyPatch(typeof(LayerSelect), nameof(LayerSelect.Awake))]
        [HarmonyPostfix]
        public static void ChangeLayerName(LayerSelect __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (layerTable == null) Init();
            Transform textChild = __instance.transform.Find("Header/Text");
            if (textChild == null) return;

            TMP_Text layerText = textChild.GetComponent<TMP_Text>();
            if (layerText == null) return;

            layerText.text = ReplaceKeepingCase(layerText.text, layerTable);

            LevelSelectPanel[] panels = __instance.GetComponentsInChildren<LevelSelectPanel>();

            foreach (var panel in panels)
            {
                Transform textChildLevel = panel.transform.Find("Name");
                if (textChildLevel == null) return;

                TMP_Text levelText = textChildLevel.GetComponent<TMP_Text>();
                if (levelText == null) return;

                levelText.text = ReplaceKeepingCase(levelText.text, levelTable);
            }
        }

        [HarmonyPatch(typeof(ChapterSelectButton), nameof(ChapterSelectButton.Awake))]
        [HarmonyPostfix]
        public static void ChangeActName(LayerSelect __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (actTable == null) Init();
            Transform textChild = __instance.transform.Find("Name");
            if (textChild == null) return;

            TMP_Text layerText = textChild.GetComponent<TMP_Text>();
            if (layerText == null) return;

            layerText.text = ReplaceKeepingCase(layerText.text, actTable);
        }

        [HarmonyPatch(typeof(HellMap), nameof(HellMap.Start))]
        [HarmonyPostfix]
        public static void ChangeActName(HellMap __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (layerTable == null) Init();
            foreach (var txt in __instance.GetComponentsInChildren<TMP_Text>())
            {
                txt.text = ReplaceKeepingCase(txt.text, layerTable);
            }
        }

        [HarmonyPatch(typeof(LevelStats), nameof(LevelStats.Start))]
        [HarmonyPostfix]
        public static void ChangeLevelStatsName(LevelStats __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (levelTable == null) Init();


            __instance.levelName.text = ReplaceKeepingCase(__instance.levelName.text, levelTable);
        }

        [HarmonyPatch(typeof(LevelNameFinder), nameof(LevelNameFinder.OnEnable))]
        [HarmonyPostfix]
        public static void ChangeRankName(LevelNameFinder __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (levelTable == null) Init();

            if (__instance.txt2 != null)
            {
                __instance.txt2.text = ReplaceKeepingCase(__instance.txt2.text, levelTable);
            }
            else if (__instance.txt != null)
            {
                __instance.txt.text = ReplaceKeepingCase(__instance.txt.text, levelTable);
            }
        }
        [HarmonyPatch(typeof(LevelNamePopup), nameof(LevelNamePopup.NameAppear))]
        [HarmonyPrefix]
        public static void ChangeLevelPopup(LevelNamePopup __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (levelTable == null) Init();
            __instance.layerString = ReplaceKeepingCase(__instance.layerString, layerTable);
            __instance.nameString = ReplaceKeepingCase(__instance.nameString, levelTable);
        }

        [HarmonyPatch(typeof(DiscordController), nameof(DiscordController.SendActivity))]
        [HarmonyPrefix]
        public static void ActivityChange(DiscordController __instance)
        {
            if (!ModConfig.LevelNames.Value) return;

            if (levelTable == null) Init();
            __instance.cachedActivity.Assets.LargeText = ReplaceKeepingCase(__instance.cachedActivity.Assets.LargeText, levelTable);
        }

        private static string ReplaceKeepingCase(string input, Dictionary<string, string> table)
        {
            if (string.IsNullOrEmpty(input) || table.Count == 0) return input;

            var keys = table.Keys
                .Where(k => !string.IsNullOrEmpty(k))
                .OrderByDescending(k => k.Length)
                .Select(Regex.Escape)
                .ToArray();
            if (keys.Length == 0) return input;

            string pattern = @"(?<!\w)(?:" + string.Join("|", keys) + @")(?!\w)";

            return Regex.Replace(
                input,
                pattern,
                match => table.TryGetValue(match.Value, out string replacement)
                    ? MatchCase(match.Value, replacement)
                    : match.Value,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }
        [HarmonyPatch(typeof(SteamController), nameof(SteamController.FetchSceneActivity))]
        [HarmonyPostfix]
        public static void ChangeSteamPresence(string scene)
        {
            if (!ModConfig.LevelNames.Value) return;
            if (!SteamClient.IsValid) return;
            if (scene == "Main Menu" || scene == "Endless") return;

            var info = StockMapInfo.Instance;
            if (info == null) return;

            string levelName = info.assets.Deserialize().LargeText;
            if (string.IsNullOrEmpty(levelName)) return;

            if (levelTable == null) Init();
            SteamFriends.SetRichPresence("level", ReplaceKeepingCase(levelName, levelTable));
        }
        private static string MatchCase(string original, string replacement)
        {
            if (!original.Any(char.IsLetter)) return replacement;

            if (original.Where(char.IsLetter).All(char.IsUpper))
                return replacement.ToUpperInvariant();

            if (original.Where(char.IsLetter).All(char.IsLower))
                return replacement.ToLowerInvariant();

            var words = original.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.All(w => char.IsUpper(w[0])))
                return Regex.Replace(replacement.ToLowerInvariant(), @"(?<!\S)\S",
                    m => m.Value.ToUpperInvariant());

            return replacement;
        }
    }
}