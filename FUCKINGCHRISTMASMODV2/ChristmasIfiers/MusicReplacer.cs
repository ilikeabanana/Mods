using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers
{
    public class MusicReplacer
    {
        public static void Init()
        {
            SceneManager.sceneLoaded += onLoad;
        }

        static void onLoad(Scene s, LoadSceneMode s2)
        {
            ReplaceThings();
        }

        static AudioClip GetRandom()
        {
            return Plugin.MusicReplacements[Random.Range(0, Plugin.MusicReplacements.Count)];
        }
        public static void ReplaceThings()
        {
            if (!ModConfig.ChangeMusic.Value) return;
            MusicManager man = MusicManager.Instance;
            if (man.bossTheme.clip != null)
                man.bossTheme.clip = GetRandom();
            if (man.cleanTheme.clip != null)
                man.cleanTheme.clip = GetRandom();
            if (man.battleTheme.clip != null)
                man.battleTheme.clip = GetRandom();

            MusicChanger[] changers = Object.FindObjectsByType<MusicChanger>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var change in changers)
            {
                change.battle = GetRandom();
                change.boss = GetRandom();
                change.clean = GetRandom();
            }

            var alreadyReplaced = new HashSet<AudioSource>();

            alreadyReplaced.Add(man.bossTheme);
            alreadyReplaced.Add(man.cleanTheme);
            alreadyReplaced.Add(man.battleTheme);

            foreach (var change in changers)
            {
                var src = change.GetComponent<AudioSource>();
                if (src != null) alreadyReplaced.Add(src);
            }

            AudioSource[] allSources = Object.FindObjectsByType<AudioSource>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var source in allSources)
            {
                if (alreadyReplaced.Contains(source)) continue;   // handled above
                if (source.clip == null) continue;                // nothing to replace
                if (!IsMusic(source)) continue;                   // not a music bus

                source.clip = GetRandom();
            }
        }
        private static bool IsMusic(AudioSource source)
        {

            return source.outputAudioMixerGroup != null &&
                   source.outputAudioMixerGroup.audioMixer.name == "MusicAudio";
        }
    }
}
