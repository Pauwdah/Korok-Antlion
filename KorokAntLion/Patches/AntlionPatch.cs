using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using KorokAntLion.MonoBehaviours;





namespace KorokAntLion.Patches
{

  
 
    [HarmonyPatch(typeof(Antlion))]
    internal class AntlionPatch
    {
        public static Transform head;

        [HarmonyPatch(typeof(Antlion), "Start")]
        [HarmonyPrefix]
        public static bool Awake_Prefix(Antlion __instance)
        {
            KorokAntLionPlugin.Log.LogInfo("AntlionPatch...");

            Transform head = __instance.transform.GetChild(0).GetChild(0);

   
            SwapShit(head);
            AssingSFX(__instance);
            
            //LoadKorok(head);

            KorokAntLionPlugin.Log.LogInfo("AntlionPatches ready.");
            return true;
        }
        public static void LoadKorok(Transform head)
        {
            GameObject korokMesh = GameObject.Instantiate(KorokAntLionComponent.korokPrefab);
            korokMesh.name = "HeadMeshKorok";
            korokMesh.transform.parent = head;

            //korokInstance.transform.position = new Vector3(93.75f, 504.7833f, 839.5175f);
            //korokInstance.transform.eulerAngles = new Vector3(0f, 180f, 340f);
            //korokInstance.transform.localScale = new Vector3(1, 1, 1);
        }
        public static void SwapShit(Transform head)
        {

            GameObject headMesh = GameObject.Instantiate(KorokAntLionComponent.korokPrefab);
            headMesh.name = "HeadMeshKorok";
            headMesh.transform.parent = head.Find("HeadMesh").GetComponent<Transform>();
            headMesh.transform.localPosition = new Vector3(-1.7836f, -0.7944f, - 1.0809f);
            headMesh.transform.eulerAngles = new Vector3(0 , 100f, 0f);
            headMesh.transform.localScale = new Vector3(5,5,5);

            //GameObject swordL = GameObject.Instantiate(YahahaAntLionComponent.masterSwordPrefab);
            //swordL.name = "swordL";
            //swordL.transform.parent = head.Find("AntlionPincerL").Find("Mesh").GetComponent<Transform>();
            //swordL.transform.localPosition = new Vector3(0, 0, 0);
            //swordL.transform.eulerAngles = new Vector3(47.911f, 149.9929f, 0f);
            //swordL.transform.localScale = new Vector3(3, 3, 3);

            GameObject swordR = GameObject.Instantiate(KorokAntLionComponent.masterSwordPrefab);
            swordR.name = "swordR";
            swordR.transform.parent = head.Find("AntlionPincerR").Find("Mesh").GetComponent<Transform>();
            swordR.transform.localPosition = new Vector3(0, 0, 0);
            swordR.transform.eulerAngles = new Vector3(47.911f, 149.9929f, 0f);
            swordR.transform.localScale = new Vector3(3, 3, 3);


   
            head.Find("HeadMesh").GetComponent<MeshFilter>().mesh = null;

            head.Find("AntlionPincerL").Find("Mesh").GetComponent<MeshFilter>().mesh = null;
            head.Find("AntlionPincerR").Find("Mesh").GetComponent<MeshFilter>().mesh = null;
            //UnityEngine.Object.Destroy(head.Find("HeadMesh").GetComponent<Transform>().gameObject);
            //UnityEngine.Object.Destroy(head.Find("AntlionPincerL").Find("Mesh").GetComponent<Transform>().gameObject);
            //UnityEngine.Object.Destroy(head.Find("AntlionPincerR").Find("Mesh").GetComponent<Transform>().gameObject);
            UnityEngine.Object.Destroy(head.Find("Jaws?").GetComponent<Transform>().gameObject);



            //MeshFilter piercerLeftMesh = head.Find("AntlionPincerL").Find("Mesh").GetComponent<MeshFilter>();
            //MeshFilter piercerRightMesh = head.Find("AntlionPincerR").Find("Mesh").GetComponent<MeshFilter>();

            //headMesh.mesh = YahahaAntLionComponent.korokPrefab.GetComponent<MeshFilter>().mesh;
            //headMesh.transform.localScale = new Vector3(50, 50, 50);

        }


        public static void AssingSFX(Antlion __instance)
        {
            Transform sfx_parent = __instance.transform.GetChild(0).GetChild(0).Find("AntlionSFX");

            for (int i = 0; i < sfx_parent.childCount; i++)
            {
                if (sfx_parent.GetChild(i).name.Contains("AntlionSFX"))
                {
                    SFX_Instance instance = new SFX_Instance();
                    instance.name = "MIC_SFX_Instance";
                    instance.clips = MainMenuPatch.custom_antlion_clips;
                    sfx_parent.GetChild(i).gameObject.GetComponent<SFX_PlayOneShot>().sfxs = new SFX_Instance[] { instance };
                }
                else if (sfx_parent.GetChild(i).name.Contains("Audio Source"))
                {
                    KorokAntLionPlugin.Log.LogInfo("AntlionPatches: Found Audio Source: " + sfx_parent.GetChild(i).name);
                    sfx_parent.GetChild(i).gameObject.GetComponent<AudioSource>().clip = MainMenuPatch.custom_antlion_clips[0];
                    KorokAntLionPlugin.Log.LogInfo("AntlionPatches: Assgined new AntlionSFX " + sfx_parent.GetChild(i).name);
                }
            }
        }



 
        [HarmonyPatch(typeof(Antlion), "Start")]
        [HarmonyPostfix]
        public static void Awake_Postfix(Antlion __instance)
        {
            //YahahaAntLionPlugin.Log.LogDebug("In Antlion Awake method Postfix.");
        }
    }
}