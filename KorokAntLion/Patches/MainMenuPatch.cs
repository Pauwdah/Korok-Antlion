using BepInEx;
using HarmonyLib;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using UnityEngine;
using UnityEngine.Networking;
using KorokAntLion.MonoBehaviours;
using static DynamicBoneColliderBase;

namespace KorokAntLion.Patches
{
    // TODO Review this file and update to your own requirements, or remove it altogether if not required

    /// <summary>
    /// Sample Harmony Patch class. Suggestion is to use one file per patched class
    /// though you can include multiple patch classes in one file.
    /// Below is included as an example, and should be replaced by classes and methods
    /// for your mod.
    /// </summary>
    [HarmonyPatch(typeof(MainMenu))]
    internal class MainMenuPatch
    {
        public static AudioClip[] custom_antlion_clips;
        /// <param name="__instance"></param>
        [HarmonyPatch(typeof(MainMenu), "Start")]
        [HarmonyPrefix]
        public static bool Awake_Prefix(MainMenu __instance)
        {
            KorokAntLionPlugin.Log.LogInfo("MainMenuPatch...");

            KorokAntLionComponent.LoadAssetBundles();

            LoadAudioClips();

            LoadKorok();
            Greeting();

            KorokAntLionPlugin.Log.LogInfo("MainMenuPatch ready.");
            return true;
        }


        private static void Greeting()
        {
           
            GameObject greeting = new GameObject("YAHAHA", typeof(AudioSource));

            greeting.GetComponent<AudioSource>().clip = custom_antlion_clips[0];
            greeting.transform.SetParent(MainCamera.instance.transform, false);
            greeting.transform.localPosition = Vector3.zero;
            greeting.GetComponent<AudioSource>().Play();
        }

        




        public static void LoadKorok()
        {
            
            Dictionary<int, Vector3[]> korokPossiblePos = new Dictionary<int, Vector3[]>();

            korokPossiblePos.Add(
                1, new Vector3[] { 
                    new Vector3(93.75f, 504.7833f, 839.5175f), 
                    new Vector3(0f, 180f, 340f) });
            korokPossiblePos.Add(
               2, new Vector3[] {
                    new Vector3(93.7517f ,503.7858f ,828.1384f), 
                    new Vector3(0f, 180f, 340f) });
            korokPossiblePos.Add(
               3, new Vector3[] {
                    new Vector3(67.5449f, 496.6694f, 836.6749f),
                    new Vector3(355.9379f, 118.7319f, 7.7246f) });
            korokPossiblePos.Add(
               4, new Vector3[] {
                    new Vector3(40.9471f, 514.0787f, 858.8271f),
                    new Vector3(355.9379f, 118.7319f, 7.7246f) });
            korokPossiblePos.Add(
               5, new Vector3[] {
                    new Vector3(50.731f, 501.9291f, 828.1708f),
                    new Vector3(355.9379f, 118.7319f, 7.7246f) });


            var rnd = Random.Range(1,5);

            GameObject korokInstance = GameObject.Instantiate(KorokAntLionComponent.korokPrefab);

            var newTrans = korokPossiblePos[rnd];
            korokInstance.name = "Korok";
            korokInstance.transform.position = newTrans[0];
            korokInstance.transform.eulerAngles = newTrans[1];
            korokInstance.transform.localScale = new Vector3(1, 1, 1);
        }


        public static void LoadAudioClips()
        {
            string[] new_sounds = new string[] { 
                "Audio\\Antlion\\1.ogg" 
            };

            AudioClip new_clip = AudioClip.Create("YAHAHA", 44100 * 2, 1, 44100, true);
            custom_antlion_clips = new AudioClip[new_sounds.Length];

            for (int i = 0;  i < new_sounds.Length; i++)
            {
                string new_path = Path.Combine(Paths.PluginPath, KorokAntLionPlugin.PluginName, new_sounds[i]);

                if (File.Exists(new_path))
                {
                    KorokAntLionPlugin.Log.LogInfo("File Exists..");

                    UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip("file://" + new_path, audioType: AudioType.OGGVORBIS);
                    www.SendWebRequest();
                    while (!www.isDone) ;
                    new_clip = DownloadHandlerAudioClip.GetContent(www);
      
                    custom_antlion_clips[i] = new_clip;

                }
                else
                {
                    KorokAntLionPlugin.Log.LogFatal("File does not exist!");
                }

            }



            
        }

     

        /// <summary>
        /// Patches the Player Awake method with postfix code.
        /// </summary>
        /// <param name="__instance"></param>
        [HarmonyPatch(typeof(MainMenu), "Start")]
        [HarmonyPostfix]
        public static void Awake_Postfix(MainMenu __instance)
        {
            //YahahaAntLionPlugin.Log.LogDebug("In MainMenu Awake method Postfix.");
        }
    }
}