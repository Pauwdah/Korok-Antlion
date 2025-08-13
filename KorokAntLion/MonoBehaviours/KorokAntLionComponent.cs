using BepInEx;
using System.IO;
using UnityEngine;

namespace KorokAntLion.MonoBehaviours
{
    // TODO Review this file and update to your own requirements, or remove it altogether if not required
    /// <summary>
    /// Template MonoBehaviour class. Use this to add new functionality and behaviours to
    /// the game.
    /// </summary>
    internal class KorokAntLionComponent : MonoBehaviour
    {

        public static GameObject korokPrefab;
        public static GameObject masterSwordPrefab;
        public static Shader shader;


        public static void LoadAssetBundles()
        {
            string asset_path = Path.Combine(Paths.PluginPath, KorokAntLionPlugin.PluginName, "AssetBundles");
            KorokAntLionPlugin.Log.LogInfo("MainMenuPatch: " + asset_path);

            AssetBundle bundle = AssetBundle.LoadFromFile(Path.Combine(asset_path, "yahaha"));
            if (bundle != null)
            {
                GameObject loaded_KorokPrefab = bundle.LoadAsset<GameObject>("Korok");
                if (loaded_KorokPrefab == null)
                {
                    KorokAntLionPlugin.Log.LogError("Prefab 'Korok' not found in bundle.");
                    foreach (var name in bundle.GetAllAssetNames())
                        KorokAntLionPlugin.Log.LogInfo("Bundle contains: " + name);
                    return;
                }

                GameObject loaded_MasterSwordPrefab = bundle.LoadAsset<GameObject>("MasterSword");
                if (loaded_MasterSwordPrefab == null)
                {
                    KorokAntLionPlugin.Log.LogError("Prefab 'MasterSword' not found in bundle.");
                    foreach (var name in bundle.GetAllAssetNames())
                        KorokAntLionPlugin.Log.LogInfo("Bundle contains: " + name);
                    return;
                }



                shader = Shader.Find("W/Character");   // "GD/FoliageGD"
                if (shader == null)
                {
                    KorokAntLionPlugin.Log.LogError("Foliage shader not found!");
                }
                else
                {
                    MeshRenderer korokMesh = loaded_KorokPrefab.GetComponent<MeshRenderer>();

                    korokMesh.materials[0].shader = shader;
                    korokMesh.materials[1].shader = shader;
                    korokMesh.materials[2].shader = shader;

                    korokMesh.materials[0].SetTexture("mainTexture", bundle.LoadAsset<Texture2D>("body.png"));
                    korokMesh.materials[1].SetTexture("mainTexture", bundle.LoadAsset<Texture2D>("mask.png"));
                    korokMesh.materials[2].SetTexture("mainTexture", bundle.LoadAsset<Texture2D>("nose.png"));


                    MeshRenderer masterSwordMesh = loaded_MasterSwordPrefab.GetComponent<MeshRenderer>();
                    masterSwordMesh.material.shader = shader;
                    masterSwordMesh.material.SetTexture("mainTexture", bundle.LoadAsset<Texture2D>("sword_albedo.png"));


                }
                korokPrefab = loaded_KorokPrefab;
                masterSwordPrefab = loaded_MasterSwordPrefab;
            }
            else
            {
                KorokAntLionPlugin.Log.LogError("Failed to load AssetBundle!");
            }



        }
        /// <summary>
        /// Unity Awake method.
        /// </summary>
        public void Awake()
        {

        }

        /// <summary>
        /// Unity Start method
        /// </summary>
        public void Start()
        {

        }

        /// <summary>
        /// Unity Awake method. Runs every frame so remove this if not required.
        /// Runs frequently, so remove if not required.
        /// </summary>
        public void Update()
        {

        }

        /// <summary>
        /// Unity Physics Update (LateUpdate) method.
        /// Runs frequently, so remove if not required.
        /// </summary>
        public void LateUpdate()
        {

        }
    }
}
