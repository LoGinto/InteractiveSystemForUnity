using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Conquerror.Interaction.UI;

namespace Conquerror.Interaction.Demo
{
    public static class DemoSceneBuilder
    {
        const string Root = "Assets/Conquerror/InteractionSystem/Demo";
        const string ScenePath = Root + "/InteractionDemo.unity";
        const string MaterialsPath = Root + "/Materials";
        const string PrefabsPath = Root + "/Prefabs";

        static Shader shader;

        [MenuItem("Conquerror/Interaction/Open Demo Scene")]
        public static void Open()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                Build();
                return;
            }

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Conquerror/Interaction/Build Demo Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EnsureFolder("Materials");
            EnsureFolder("Prefabs");
            shader = ResolveShader();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Camera defaultCamera = Camera.main;
            if (defaultCamera != null) Object.DestroyImmediate(defaultCamera.gameObject);

            Material floorMat = Mat("DemoFloor", new Color(0.32f, 0.34f, 0.38f));
            Material wallMat = Mat("DemoWall", new Color(0.72f, 0.72f, 0.7f));
            Material doorMat = Mat("DemoDoor", new Color(0.45f, 0.3f, 0.18f));
            Material lockedMat = Mat("DemoLockedDoor", new Color(0.55f, 0.12f, 0.12f));
            Material darkMat = Mat("DemoDark", new Color(0.12f, 0.12f, 0.14f));
            Material leverMat = Mat("DemoLever", new Color(0.75f, 0.75f, 0.8f));
            Material crateMat = Mat("DemoCrate", new Color(0.5f, 0.36f, 0.2f));
            Material keyMat = Mat("DemoKey", new Color(0.9f, 0.15f, 0.15f));
            Material npcMat = Mat("DemoNpc", new Color(0.25f, 0.55f, 0.9f));
            Material goldMat = Mat("DemoGold", new Color(0.95f, 0.75f, 0.15f));
            Material lampMat = Mat("DemoLamp", new Color(0.25f, 0.25f, 0.25f));

            BuildRoom(floorMat, wallMat);

            DemoToast toast = new GameObject("DemoToast").AddComponent<DemoToast>();

            BuildDoor(doorMat);
            BuildLockedDoor(lockedMat, toast);
            DemoLamp lamp = BuildLamp(darkMat, lampMat);
            BuildLever(darkMat, leverMat, lamp);
            BuildCrateAndKey(crateMat, keyMat, toast);
            BuildNpc(npcMat, toast);
            BuildTreasure(goldMat, toast);
            BuildPlayer();

            new GameObject("InteractionPromptUI").AddComponent<InteractionPromptUI>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Interaction demo scene saved to " + ScenePath + ". Prefabs saved to " + PrefabsPath + ".");
        }

        static void BuildRoom(Material floorMat, Material wallMat)
        {
            GameObject room = new GameObject("DemoRoom");
            Transform parent = room.transform;

            Box("Floor", new Vector3(0f, -0.1f, 4f), new Vector3(10f, 0.2f, 20f), floorMat, parent);
            Box("WallWest", new Vector3(-5.25f, 1.75f, 4f), new Vector3(0.5f, 3.5f, 20.5f), wallMat, parent);
            Box("WallEast", new Vector3(5.25f, 1.75f, 4f), new Vector3(0.5f, 3.5f, 20.5f), wallMat, parent);
            Box("WallSouth", new Vector3(0f, 1.75f, -6.25f), new Vector3(11f, 3.5f, 0.5f), wallMat, parent);
            Box("WallNorth", new Vector3(0f, 1.75f, 14.25f), new Vector3(11f, 3.5f, 0.5f), wallMat, parent);
            BuildPartition("PartitionA", 2f, wallMat, parent);
            BuildPartition("PartitionB", 10f, wallMat, parent);
            Box("Pedestal", new Vector3(0f, 0.35f, 12.5f), new Vector3(0.8f, 0.7f, 0.8f), wallMat, parent);

            Prefabize(room);
        }

        static void BuildPartition(string name, float z, Material wallMat, Transform parent)
        {
            Transform group = new GameObject(name).transform;
            group.SetParent(parent, false);
            Box("Left", new Vector3(-3f, 1.75f, z), new Vector3(4f, 3.5f, 0.4f), wallMat, group);
            Box("Right", new Vector3(3f, 1.75f, z), new Vector3(4f, 3.5f, 0.4f), wallMat, group);
            Box("Lintel", new Vector3(0f, 3f, z), new Vector3(2f, 1f, 0.4f), wallMat, group);
        }

        static void BuildDoor(Material doorMat)
        {
            GameObject root = new GameObject("Door");
            root.transform.position = new Vector3(-1f, 0f, 2f);
            Box("Panel", new Vector3(0.98f, 1.25f, 0f), new Vector3(1.96f, 2.5f, 0.12f), doorMat, root.transform);

            Door door = root.AddComponent<Door>();
            SetEnum(door, "style", (int)Door.Style.Rotate);
            SetVector(door, "openRotation", new Vector3(0f, -90f, 0f));
            root.AddComponent<InteractableHighlight>();

            Prefabize(root);
        }

        static void BuildLockedDoor(Material lockedMat, DemoToast toast)
        {
            GameObject root = new GameObject("LockedDoor");
            root.transform.position = new Vector3(0f, 0f, 10f);
            Box("Panel", new Vector3(0f, 1.25f, 0f), new Vector3(1.96f, 2.5f, 0.12f), lockedMat, root.transform);

            Door door = root.AddComponent<Door>();
            SetEnum(door, "style", (int)Door.Style.Slide);
            SetVector(door, "openOffset", new Vector3(2.2f, 0f, 0f));
            SetString(door, "requiredKeyId", "red_key");
            SetBool(door, "consumeKey", true);
            SetString(door, "lockedPrompt", "Locked - find the red key");
            root.AddComponent<InteractableHighlight>();

            GameObject instance = Prefabize(root);
            Door placed = instance.GetComponent<Door>();
            UnityEventTools.AddStringPersistentListener(placed.onInteractFailed, toast.Show, "The door is locked. Find the red key.");
            PrefabUtility.RecordPrefabInstancePropertyModifications(placed);
        }

        static DemoLamp BuildLamp(Material darkMat, Material lampMat)
        {
            GameObject root = new GameObject("Lamp");
            root.transform.position = new Vector3(3f, 0f, -3f);

            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Pole";
            pole.transform.SetParent(root.transform, false);
            pole.transform.localPosition = new Vector3(0f, 1.3f, 0f);
            pole.transform.localScale = new Vector3(0.15f, 1.3f, 0.15f);
            pole.GetComponent<Renderer>().sharedMaterial = darkMat;

            GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "Bulb";
            bulb.transform.SetParent(root.transform, false);
            bulb.transform.localPosition = new Vector3(0f, 2.8f, 0f);
            bulb.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            bulb.GetComponent<Renderer>().sharedMaterial = lampMat;

            GameObject lightObject = new GameObject("Light");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, 2.8f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 9f;
            light.intensity = 3f;
            light.enabled = false;

            DemoLamp lamp = root.AddComponent<DemoLamp>();
            lamp.lamp = light;
            lamp.bulb = bulb.GetComponent<Renderer>();

            GameObject instance = Prefabize(root);
            return instance.GetComponent<DemoLamp>();
        }

        static void BuildLever(Material darkMat, Material leverMat, DemoLamp lamp)
        {
            GameObject root = new GameObject("Lever");
            root.transform.position = new Vector3(-4.94f, 1.2f, -2f);
            Box("Base", Vector3.zero, new Vector3(0.12f, 0.45f, 0.3f), darkMat, root.transform);

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(root.transform, false);
            handle.transform.localPosition = new Vector3(0.1f, 0f, 0f);
            Box("Stick", new Vector3(0f, 0.2f, 0f), new Vector3(0.06f, 0.4f, 0.06f), leverMat, handle.transform);

            SwitchInteractable lever = root.AddComponent<SwitchInteractable>();
            SetRef(lever, "handle", handle.transform);
            SetVector(lever, "offEuler", new Vector3(0f, 0f, -25f));
            SetVector(lever, "onEuler", new Vector3(0f, 0f, 25f));
            SetString(lever, "offPrompt", "Pull lever");
            SetString(lever, "onPrompt", "Push lever back");
            root.AddComponent<InteractableHighlight>();

            GameObject instance = Prefabize(root);
            SwitchInteractable placed = instance.GetComponent<SwitchInteractable>();
            UnityEventTools.AddBoolPersistentListener(placed.onTurnedOn, lamp.SetOn, true);
            UnityEventTools.AddBoolPersistentListener(placed.onTurnedOff, lamp.SetOn, false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(placed);
        }

        static void BuildCrateAndKey(Material crateMat, Material keyMat, DemoToast toast)
        {
            GameObject crate = Box("Crate", new Vector3(3f, 0.4f, 6f), new Vector3(1.2f, 0.8f, 0.9f), crateMat, null);
            Interactable crateInteractable = crate.AddComponent<Interactable>();
            SetString(crateInteractable, "prompt", "Hold to search crate");
            SetFloat(crateInteractable, "holdDuration", 2f);
            SetBool(crateInteractable, "oneShot", true);
            crate.AddComponent<InteractableHighlight>();
            GameObject crateInstance = Prefabize(crate);

            GameObject key = Box("RedKey", new Vector3(3f, 0.88f, 6f), new Vector3(0.3f, 0.08f, 0.15f), keyMat, null);
            Pickup pickup = key.AddComponent<Pickup>();
            SetString(pickup, "prompt", "Take red key");
            SetString(pickup, "itemId", "red_key");
            key.AddComponent<InteractableHighlight>();
            GameObject keyInstance = Prefabize(key);

            Pickup placedPickup = keyInstance.GetComponent<Pickup>();
            UnityEventTools.AddStringPersistentListener(placedPickup.onPickedUp, toast.Show, "Picked up the red key.");
            PrefabUtility.RecordPrefabInstancePropertyModifications(placedPickup);
            keyInstance.SetActive(false);

            Interactable placedCrate = crateInstance.GetComponent<Interactable>();
            UnityEventTools.AddBoolPersistentListener(placedCrate.onInteract, keyInstance.SetActive, true);
            PrefabUtility.RecordPrefabInstancePropertyModifications(placedCrate);
        }

        static void BuildNpc(Material npcMat, DemoToast toast)
        {
            GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "Npc";
            npc.transform.position = new Vector3(-3f, 1f, 6f);
            npc.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            npc.GetComponent<Renderer>().sharedMaterial = npcMat;

            Interactable interactable = npc.AddComponent<Interactable>();
            SetString(interactable, "prompt", "Talk");
            npc.AddComponent<InteractableHighlight>();
            npc.AddComponent<DemoNpc>();

            GameObject instance = Prefabize(npc);
            DemoNpc placedNpc = instance.GetComponent<DemoNpc>();
            SetRef(placedNpc, "toast", toast);
            Interactable placed = instance.GetComponent<Interactable>();
            UnityEventTools.AddPersistentListener(placed.onInteract, placedNpc.Talk);
            PrefabUtility.RecordPrefabInstancePropertyModifications(placed);
        }

        static void BuildTreasure(Material goldMat, DemoToast toast)
        {
            GameObject treasure = Box("Treasure", new Vector3(0f, 0.95f, 12.5f), new Vector3(0.4f, 0.4f, 0.4f), goldMat, null);
            treasure.transform.rotation = Quaternion.Euler(0f, 45f, 0f);

            Pickup pickup = treasure.AddComponent<Pickup>();
            SetString(pickup, "prompt", "Take treasure");
            SetString(pickup, "itemId", "treasure");
            SetBool(pickup, "grantAsKey", false);
            treasure.AddComponent<InteractableHighlight>();

            GameObject instance = Prefabize(treasure);
            Pickup placed = instance.GetComponent<Pickup>();
            UnityEventTools.AddStringPersistentListener(placed.onPickedUp, toast.Show, "You found the treasure. Demo complete.");
            PrefabUtility.RecordPrefabInstancePropertyModifications(placed);
        }

        static void BuildPlayer()
        {
            GameObject player = new GameObject("DemoPlayer");
            player.transform.position = new Vector3(0f, 0.05f, -4.5f);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            GameObject cameraObject = new GameObject("Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            cameraObject.AddComponent<AudioListener>();

            DemoFirstPersonController fps = player.AddComponent<DemoFirstPersonController>();
            fps.cameraPivot = cameraObject.transform;

            player.AddComponent<KeyRing>();
            player.AddComponent<Interactor>();

            Prefabize(player);
        }

        static GameObject Prefabize(GameObject go)
        {
            Vector3 position = go.transform.position;
            Quaternion rotation = go.transform.rotation;
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            string path = PrefabsPath + "/" + go.name + ".prefab";
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            instance.transform.SetPositionAndRotation(position, rotation);
            return instance;
        }

        static GameObject Box(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        static void EnsureFolder(string name)
        {
            if (!AssetDatabase.IsValidFolder(Root + "/" + name)) AssetDatabase.CreateFolder(Root, name);
        }

        static Shader ResolveShader()
        {
            RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
            if (pipeline != null && pipeline.defaultMaterial != null) return pipeline.defaultMaterial.shader;
            return Shader.Find("Standard");
        }

        static Material Mat(string name, Color color)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        static SerializedProperty Prop(SerializedObject so, string name)
        {
            SerializedProperty property = so.FindProperty(name);
            if (property == null) Debug.LogError("Demo builder: missing property '" + name + "' on " + so.targetObject.GetType().Name);
            return property;
        }

        static void SetString(Object target, string name, string value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = Prop(so, name);
            if (property == null) return;
            property.stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetFloat(Object target, string name, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = Prop(so, name);
            if (property == null) return;
            property.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetBool(Object target, string name, bool value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = Prop(so, name);
            if (property == null) return;
            property.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetEnum(Object target, string name, int index)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = Prop(so, name);
            if (property == null) return;
            property.enumValueIndex = index;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetVector(Object target, string name, Vector3 value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = Prop(so, name);
            if (property == null) return;
            property.vector3Value = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetRef(Object target, string name, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = Prop(so, name);
            if (property == null) return;
            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
