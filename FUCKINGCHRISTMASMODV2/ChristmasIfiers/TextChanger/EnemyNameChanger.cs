using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers.TextChanger
{
    [HarmonyPatch]
    public class EnemyNameChanger : BaseStringChanger
    {
        private static readonly EnemyNameChanger Instance = new EnemyNameChanger();
        protected override string JsonFileName => "enemynames.json";

        static Dictionary<string, string> table;
        public static void Init()
        {
            var tables = Instance.LoadTables();
            table = GetTable(tables, "enemynames");
        }

        [HarmonyPatch(typeof(BossBarManager), "CreateBossBar")]
        [HarmonyPrefix]
        public static void Awake_Postfix(ref BossHealthBar bossBar, BossBarManager __instance)
        {
            if (!ModConfig.EnemyNames.Value) return;

            if (table == null) Init();
            if (table.ContainsKey(bossBar.bossName.ToUpper()))
            {
                bossBar.bossName = table[bossBar.bossName.ToUpper()];
            }
        }

        [HarmonyPatch(typeof(EnemyInfoPage), "DisplayInfo", new Type[] { typeof(SpawnableObject) })]
        [HarmonyPostfix]
        public static void Replace_info(EnemyInfoPage __instance, SpawnableObject source)
        {
            if (!ModConfig.EnemyNames.Value) return;
            if (table == null) Init();

            string key = source.objectName.Trim().ToUpper();
            if (table.TryGetValue(key, out string newName))
            {
                __instance.enemyPageTitle.text = newName;
                __instance.enemyEntryTitle.text = newName;
            }
            else
            {
                Plugin.Logger.LogInfo($"No enemy name entry for '{key}'");
            }
        }
    }
}