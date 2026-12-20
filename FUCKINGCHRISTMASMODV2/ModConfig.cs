using BepInEx.Configuration;

namespace FUCKINGCHRISTMASMOD
{
    public static class ModConfig
    {
        // Text Changers
        public static ConfigEntry<bool> HudMessages;
        public static ConfigEntry<bool> LevelNames;
        public static ConfigEntry<bool> Subtitles;
        public static ConfigEntry<bool> EnemyNames;

        // Material Changer
        public static ConfigEntry<bool> MaterialChanger;

        // Scene Changers
        public static ConfigEntry<bool> ChristmasTrees;
        public static ConfigEntry<bool> LightChanges;
        public static ConfigEntry<bool> SleighTram;
        public static ConfigEntry<bool> IndividualLevelChanges;
        public static ConfigEntry<bool> FireworkRockets;
        public static ConfigEntry<bool> FireworkExplosions;

        // Scene Changers - Enemy Changes
        public static ConfigEntry<bool> IcyCerberus;
        public static ConfigEntry<bool> StreetCleanerSnow;
        public static ConfigEntry<bool> IdolSnowman;
        public static ConfigEntry<bool> SnowySand;

        // Scene Changers - Extras
        public static ConfigEntry<bool> Snow;
        public static ConfigEntry<int> MaxSnow;
        public static ConfigEntry<bool> RemoveFire;
        public static ConfigEntry<bool> DisableHeatwaves;
        public static ConfigEntry<bool> CookieSkulls;
        public static ConfigEntry<bool> ShopMusic;
        public static ConfigEntry<bool> ChangeMusic;

        // Gameplay Changers
        public static ConfigEntry<bool> SolidWater;
        public static ConfigEntry<bool> Snowball;

        // Border
        public static ConfigEntry<bool> Border;

        public static void Bind(ConfigFile cfg)
        {
            const string text = "Text Changers";
            HudMessages = cfg.Bind(text, "Hud Messages", true, "Replace HUD messages with Christmas versions.");
            LevelNames = cfg.Bind(text, "Level Names", true, "Replace layer, level and act names.");
            Subtitles = cfg.Bind(text, "Subtitles", false, "Replace subtitles with Christmas versions.");
            EnemyNames = cfg.Bind(text, "Enemy Names", true, "Replace boss bar names.");

            MaterialChanger = cfg.Bind("Material Changer", "Enabled", true,
                "Turn world materials into snow/ice.");

            const string scene = "Scene Changers";
            ChristmasTrees = cfg.Bind(scene, "Christmas Trees", true, "Replace trees with Christmas trees.");
            LightChanges = cfg.Bind(scene, "Light Changes", true, "Change fog, ambient, skybox and light colors.");
            SleighTram = cfg.Bind(scene, "Sleigh Tram", true, "Replace the tram with a sleigh.");
            IndividualLevelChanges = cfg.Bind(scene, "Individual Level Changes", true,
                "Level-specific changes.");
            FireworkRockets = cfg.Bind(scene, "Firework Rockets", true, "Replace rockets with fireworks.");
            FireworkExplosions = cfg.Bind(scene, "Firework Explosions", true, "Adds firework particles when explosions happen.");

            const string enemy = "Scene Changers/Enemy Changes";
            IcyCerberus = cfg.Bind(enemy, "Icy Cerberus", true, "Turn Cerberus statues into ice.");
            StreetCleanerSnow = cfg.Bind(enemy, "Street Cleaner Snow", true, "Street Cleaner shoots snow instead of fire.");
            IdolSnowman = cfg.Bind(enemy, "Idol Snowman", true, "Replaces the model of the idol into a snowman");
            SnowySand = cfg.Bind(enemy, "Snowy Sand", true, "Make sandification effects snowy.");

            Snow = cfg.Bind(scene, "Snow", true, "Add falling snow around the player.");
            MaxSnow = cfg.Bind(scene, "Max Snow Particles", 100000, "Changes the maximum amount of particles of the snow.");
            RemoveFire = cfg.Bind(scene, "Remove Fire", true, "Remove burn damage zones and fire.");
            DisableHeatwaves = cfg.Bind(scene, "Disable Heatwaves", true, "Force the heatwave effect off.");
            CookieSkulls = cfg.Bind(scene, "Cookie Skulls", true, "Replace skull items with cookie and milk.");
            ShopMusic = cfg.Bind(scene, "Shop Music", true, "Play Christmas music in shops.");
            ChangeMusic = cfg.Bind(scene, "Christmasify Music (can be copyrighted)", true, "Plays random christmas songs instead of the level music, some of these songs can be copyrighted.");

            const string gameplay = "Gameplay Changers";
            SolidWater = cfg.Bind(gameplay, "Solid Water", true,
                "Make water solid and slippery (frozen).");
            Snowball = cfg.Bind(gameplay, "Snowball", true,
                "Punching the environment spawns a snowball (disables leaderboard).");

            Border = cfg.Bind("Border", "Enabled", true,
                "Show a random border image.");
        }
    }
}