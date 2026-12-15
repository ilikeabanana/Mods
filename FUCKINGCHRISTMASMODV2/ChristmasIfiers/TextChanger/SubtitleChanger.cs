using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers.TextChanger
{
    [HarmonyPatch]
    public class SubtitleChanger : BaseStringChanger
    {
        private static readonly SubtitleChanger Instance = new SubtitleChanger();
        protected override string JsonFileName => "subtitles.json";

        static Dictionary<string, string> table;
        public static void Init()
        {
            var tables = Instance.LoadTables();
            table = GetTable(tables, "subs");
        }

        [HarmonyPatch((typeof(SubtitleController)), nameof(SubtitleController.DisplaySubtitle), new Type[]
    {
        typeof(string),
        typeof(AudioSource),
        typeof(bool)
    })]
        [HarmonyPrefix]
        public static void Awake_Postfix(SubtitleController __instance, ref string caption)
        {
            if (!ModConfig.Subtitles.Value) return;

            if (table == null) Init();
            if (table.TryGetValue(caption, out string captionValue))
            {
                caption = captionValue;
            }
        }
    }
}