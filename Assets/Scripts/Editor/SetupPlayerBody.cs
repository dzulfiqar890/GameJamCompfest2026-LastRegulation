#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class SetupPlayerBody : EditorWindow
{
    private float playerHeight = 10f;
    private float playerRadius = 2.5f;
    private float cameraEyeHeight = 8f;
    private bool addVisualBodyMesh = true;

    [MenuItem("Tools/Setup Player Body & Scale")]
    public static void ShowWindow()
    {
        GetWindow<SetupPlayerBody>("Player Body & Scale Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Setup Player Body & Height Scale", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "Gunakan tool ini untuk menyesuaikan tinggi Player dengan Skala Gedung Raksasa.\n\n" +
            "1. Menambahkan visual 3D Body (Mesh Capsule) agar Player terlihat jelas di Scene View.\n" +
            "2. Mengatur tinggi CharacterController & Kamera agar seimbang dengan ukuran pintu/dinding gedung.",
            MessageType.Info);

        GUILayout.Space(10);

        playerHeight = EditorGUILayout.FloatField("Player Height (Tinggi Physical)", playerHeight);
        playerRadius = EditorGUILayout.FloatField("Player Radius (Lebar Physical)", playerRadius);
        cameraEyeHeight = EditorGUILayout.FloatField("Camera Eye Height (Tinggi Mata)", cameraEyeHeight);
        addVisualBodyMesh = EditorGUILayout.Toggle("Add 3D Body Mesh (Capsule)", addVisualBodyMesh);

        GUILayout.Space(15);

        GUI.backgroundColor = new Color(0.3f, 0.7f, 1.0f);
        if (GUILayout.Button("Apply Player Setup", GUILayout.Height(35)))
        {
            ApplySetup();
        }
        GUI.backgroundColor = Color.white;
    }

    private void ApplySetup()
    {
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj == null)
        {
            PlayerMovement pm = Object.FindObjectOfType<PlayerMovement>();
            if (pm != null) playerObj = pm.gameObject;
        }

        if (playerObj == null)
        {
            EditorUtility.DisplayDialog("Error", "GameObject 'Player' tidak ditemukan di Scene!", "OK");
            return;
        }

        Undo.RegisterCompleteObjectUndo(playerObj, "Setup Player Body & Scale");

        // 1. Adjust CharacterController

        CharacterController cc = playerObj.GetComponent<CharacterController>();
        if (cc != null)
        {
            Undo.RecordObject(cc, "Adjust CharacterController");
            cc.height = playerHeight;
            cc.radius = playerRadius;
            cc.center = new Vector3(0, playerHeight / 2f, 0);
        }


        // 2. Adjust Camera position
        Camera cam = playerObj.GetComponentInChildren<Camera>();
        if (cam != null)
        {
            Undo.RecordObject(cam.transform, "Adjust Camera Height");
            cam.transform.localPosition = new Vector3(0, cameraEyeHeight, 0);
        }

        // 3. Optional: Add visual 3D Body (Capsule mesh)
        Transform visualChild = playerObj.transform.Find("PlayerVisualBody");
        if (addVisualBodyMesh)
        {
            GameObject bodyObj;
            if (visualChild == null)
            {
                bodyObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                bodyObj.name = "PlayerVisualBody";
                bodyObj.transform.SetParent(playerObj.transform);
                Undo.RegisterCreatedObjectUndo(bodyObj, "Create Player Visual Body");

                // Remove collider from visual body to prevent self-collision
                Collider col = bodyObj.GetComponent<Collider>();
                if (col != null) DestroyImmediate(col);
            }
            else
            {
                bodyObj = visualChild.gameObject;
            }

            bodyObj.transform.localPosition = new Vector3(0, playerHeight / 2f, 0);
            bodyObj.transform.localRotation = Quaternion.identity;
            bodyObj.transform.localScale = new Vector3(playerRadius * 2f, playerHeight / 2f, playerRadius * 2f);
        }
        else if (visualChild != null)
        {
            Undo.DestroyObjectImmediate(visualChild.gameObject);
        }

        Debug.Log($"[SetupPlayerBody] Selesai! Height: {playerHeight}, Radius: {playerRadius}, Cam Height: {cameraEyeHeight}");
        EditorUtility.DisplayDialog("Sukses!", $"Berhasil menyesuaikan Player Body!\nTinggi Controller: {playerHeight}\nTinggi Kamera: {cameraEyeHeight}", "OK");
    }
}
#endif
