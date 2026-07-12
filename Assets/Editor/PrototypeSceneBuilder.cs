using CoverDuel.Combat;
using CoverDuel.Prototype;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CoverDuel.EditorTools
{
    public static class PrototypeSceneBuilder
    {
        private const string SceneFolder = "Assets/Scenes";
        private const string ScenePath = SceneFolder + "/PrototypeScene.unity";

        [MenuItem("Cover Duel/Build Prototype Scene")]
        public static void BuildPrototypeScene()
        {
            EnsureFolder("Assets", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateDirectionalLight();
            Camera mainCamera = CreateMainCamera();
            GameObject ground = CreatePrimitive("Ground", PrimitiveType.Plane, Vector3.zero, new Vector3(2f, 1f, 2f));
            ground.GetComponent<Renderer>().sharedMaterial = CreateMaterialIfMissing("GroundMaterial", new Color(0.25f, 0.28f, 0.32f));

            GameObject player = CreatePrimitive("Player", PrimitiveType.Capsule, new Vector3(0f, 1f, -4f), Vector3.one);
            player.GetComponent<Renderer>().sharedMaterial = CreateMaterialIfMissing("PlayerMaterial", new Color(0.2f, 0.55f, 0.95f));

            GameObject enemy = CreatePrimitive("Enemy", PrimitiveType.Capsule, new Vector3(0f, 1f, 4f), Vector3.one);
            enemy.GetComponent<Renderer>().sharedMaterial = CreateMaterialIfMissing("EnemyMaterial", new Color(0.9f, 0.25f, 0.2f));

            GameObject playerCover = CreatePrimitive("PlayerCover", PrimitiveType.Cube, new Vector3(1.7f, 1f, -1.5f), new Vector3(2f, 2f, 0.6f));
            GameObject enemyCover = CreatePrimitive("EnemyCover", PrimitiveType.Cube, new Vector3(-1.7f, 1f, 1.5f), new Vector3(2f, 2f, 0.6f));
            Material coverMaterial = CreateMaterialIfMissing("CoverMaterial", new Color(0.5f, 0.5f, 0.55f));
            playerCover.GetComponent<Renderer>().sharedMaterial = coverMaterial;
            enemyCover.GetComponent<Renderer>().sharedMaterial = coverMaterial;

            CombatStateController stateController = player.AddComponent<CombatStateController>();
            player.AddComponent<Health>();
            WeaponShooter weaponShooter = player.AddComponent<WeaponShooter>();
            PrototypeAutoDemo autoDemo = player.AddComponent<PrototypeAutoDemo>();
            enemy.AddComponent<Health>();

            AssignObjectReference(weaponShooter, "aimCamera", mainCamera);
            AssignObjectReference(weaponShooter, "stateController", stateController);
            AssignObjectReference(autoDemo, "stateController", stateController);
            AssignObjectReference(autoDemo, "weaponShooter", weaponShooter);

            mainCamera.transform.LookAt(enemy.transform.position + Vector3.up * 0.25f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            Selection.activeGameObject = player;

            Debug.Log("Prototype scene created. Press Play to run the automatic Hidden → Aiming → Shoot → Hidden loop.");
        }

        private static Camera CreateMainCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 1.8f, -6f);
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            return camera;
        }

        private static void CreateDirectionalLight()
        {
            GameObject lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
        }

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale)
        {
            GameObject gameObject = GameObject.CreatePrimitive(type);
            gameObject.name = name;
            gameObject.transform.position = position;
            gameObject.transform.localScale = scale;
            return gameObject;
        }

        private static void AssignObjectReference(Object target, string propertyName, Object value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);

            if (property == null)
            {
                Debug.LogError($"Could not find serialized property '{propertyName}' on {target.name}.");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string parent, string child)
        {
            string fullPath = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(fullPath))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static Material CreateMaterialIfMissing(string materialName, Color color)
        {
            const string materialFolder = "Assets/Materials";
            EnsureFolder("Assets", "Materials");
            string materialPath = materialFolder + "/" + materialName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

            if (material != null)
            {
                return material;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            material = new Material(shader)
            {
                name = materialName,
                color = color
            };
            AssetDatabase.CreateAsset(material, materialPath);
            return material;
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
        }
    }
}
