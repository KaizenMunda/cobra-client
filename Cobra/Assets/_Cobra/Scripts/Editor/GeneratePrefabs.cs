using UnityEditor;
using UnityEngine;

namespace Cobra.Editor
{
    public class GeneratePrefabs
    {
        [MenuItem("Tools/Cobra/Generate All Screen Prefabs")]
        public static void Generate()
        {
            Debug.Log("Generating screen prefabs...");
            ScreenPrefabFactory.GenerateAllScreenPrefabs();
        }
    }
}
