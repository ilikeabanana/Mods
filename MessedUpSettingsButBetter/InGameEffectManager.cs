
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Messed_Up_Settings
{
    public class InGameEffectManager
    {
        public static void TranslateCommand(string command)
        {
            if (string.IsNullOrEmpty(command))
                return;

            LogMan.Info($"Received command {command}");

            CommandClass c = JsonUtility.FromJson<CommandClass>(command);

            if (c == null)
            {
                LogMan.Error("Invalid command!");
                return;
            }

            if (c.Arguments == null)
                c.Arguments = new List<string>();

            switch ((CommandType)c.CommandT)
            {
                case CommandType.Spawn:
                    if (HasArguments(c, 1))
                        Spawn(c.Arguments[0]);
                    break;

                case CommandType.RandomFov:
                    RandomFov();
                    break;

                case CommandType.SetFov:
                    if (HasArguments(c, 1))
                        SetFov(ParseFloat(c.Arguments[0], 90f));
                    break;

                case CommandType.RandomVolume:
                    RandomVolume();
                    break;

                case CommandType.SetVolume:
                    if (HasArguments(c, 1))
                        SetVolume(ParseFloat(c.Arguments[0], 1f));
                    break;

                case CommandType.SetFPS:
                    if (HasArguments(c, 1))
                        SetFPS(ParseInt(c.Arguments[0], 60));
                    break;

                case CommandType.SetTimeScale:
                    if (HasArguments(c, 1))
                        SetTimeScale(ParseFloat(c.Arguments[0], 1f));
                    break;

                case CommandType.RandomScale:
                    RandomScale();
                    break;

                case CommandType.SetScale:
                    if (HasArguments(c, 1))
                        SetScale(ParseFloat(c.Arguments[0], 1f));
                    break;

                case CommandType.LaunchPlayer:
                    LaunchPlayer();
                    break;

                case CommandType.LowGravity:
                    LowGravity();
                    break;

                case CommandType.RandomChaos:
                    RandomChaos();
                    break;

                case CommandType.ResetSettings:
                    ResetSettings();
                    break;
            }
        }

        static bool HasArguments(CommandClass c, int count)
        {
            if (c.Arguments.Count < count)
            {
                LogMan.Error("Not enough command arguments!");
                return false;
            }

            return true;
        }

        static float ParseFloat(string value, float fallback)
        {
            if (float.TryParse(value, out float result))
                return result;

            return fallback;
        }

        static int ParseInt(string value, int fallback)
        {
            if (int.TryParse(value, out int result))
                return result;

            return fallback;
        }

        static GameObject GetPlayer()
        {
            GameObject player = GameObject.FindWithTag("Player");

            if (player == null)
                LogMan.Error("Could not find Player!");

            return player;
        }

        static void Spawn(string argument)
        {
            GameObject prefab =
                Addressables.LoadAssetAsync<GameObject>(argument)
                .WaitForCompletion();

            if (prefab == null)
            {
                LogMan.Error($"Tried spawning {argument} but it doesn't exist!");
                return;
            }

            Object.Instantiate(
                prefab,
                Vector3.zero,
                Quaternion.identity
            );
        }

        // FOV effects

        static void RandomFov()
        {
            Camera cam = Camera.main;

            if (cam == null)
                return;

            cam.fieldOfView = Random.Range(20f, 160f);

            LogMan.Info($"FOV changed to {cam.fieldOfView}");
        }

        static void SetFov(float value)
        {
            Camera cam = Camera.main;

            if (cam == null)
                return;

            cam.fieldOfView = Mathf.Clamp(value, 1f, 179f);
        }

        // Volume effects

        static void RandomVolume()
        {
            AudioListener.volume = Random.Range(0f, 3f);

            LogMan.Info($"Volume changed to {AudioListener.volume}");
        }

        static void SetVolume(float value)
        {
            AudioListener.volume = Mathf.Clamp(value, 0f, 5f);
        }

        // FPS effects

        static void SetFPS(int value)
        {
            Application.targetFrameRate = Mathf.Clamp(value, 1, 1000);

            LogMan.Info($"FPS changed to {value}");
        }

        // Game speed effects

        static void SetTimeScale(float value)
        {
            Time.timeScale = Mathf.Clamp(value, 0.1f, 5f);

            LogMan.Info($"Time scale changed to {Time.timeScale}");
        }

        // Pehkui-style player scaling

        static void RandomScale()
        {
            float scale = Random.Range(0.2f, 5f);
            SetScale(scale);
        }

        static void SetScale(float value)
        {
            GameObject player = GetPlayer();

            if (player == null)
                return;

            value = Mathf.Clamp(value, 0.1f, 10f);

            player.transform.localScale = Vector3.one * value;

            LogMan.Info($"Player scale changed to {value}");
        }

        // Launch player upwards

        static void LaunchPlayer()
        {
            GameObject player = GetPlayer();

            if (player == null)
                return;

            Rigidbody rb = player.GetComponent<Rigidbody>();

            if (rb == null)
            {
                LogMan.Error("Player has no Rigidbody!");
                return;
            }

            rb.AddForce(
                Vector3.up * Random.Range(10f, 30f),
                ForceMode.Impulse
            );
        }

        // Low gravity effect

        static void LowGravity()
        {
            GameObject player = GetPlayer();

            if (player == null)
                return;

            Rigidbody rb = player.GetComponent<Rigidbody>();

            if (rb == null)
                return;

            rb.AddForce(
                Vector3.up * 15f,
                ForceMode.Acceleration
            );
        }

        // Random combination of effects

        static void RandomChaos()
        {
            int effect = Random.Range(0, 6);

            switch (effect)
            {
                case 0:
                    RandomFov();
                    break;

                case 1:
                    RandomVolume();
                    break;

                case 2:
                    RandomScale();
                    break;

                case 3:
                    LaunchPlayer();
                    break;

                case 4:
                    SetTimeScale(Random.Range(0.3f, 2.5f));
                    break;

                case 5:
                    SetFPS(Random.Range(15, 120));
                    break;
            }
        }

        // Reset settings changed by this manager

        static void ResetSettings()
        {
            SetFov(90f);
            SetVolume(1f);
            SetFPS(60);
            SetTimeScale(1f);
            SetScale(1f);

            LogMan.Info("Settings reset!");
        }
    }

    [System.Serializable]
    public class CommandClass
    {
        public int CommandT;
        public List<string> Arguments;
    }

    public enum CommandType
    {
        Spawn = 0,
        RandomFov = 1,
        SetFov = 2,
        RandomVolume = 3,
        SetVolume = 4,
        SetFPS = 5,
        SetTimeScale = 6,
        RandomScale = 7,
        SetScale = 8,
        LaunchPlayer = 9,
        LowGravity = 10,
        RandomChaos = 11,
        ResetSettings = 12
    }
}
