#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class AutoColliderSetup : EditorWindow
{
    private bool useConvex = false;
    private bool includeInactive = true;

    [MenuItem("Tools/Auto Setup Colliders")]
    public static void ShowWindow()
    {
        GetWindow<AutoColliderSetup>("Auto Collider Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Auto Collider Setup", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "Tool ini akan menambahkan MeshCollider ke semua objek " +
            "yang memiliki MeshFilter/MeshRenderer tapi belum punya Collider.\n\n" +
            "Berguna untuk mencegah player menembus tembok, lantai, plafon, dan furniture.",
            MessageType.Info);

        GUILayout.Space(10);

        useConvex = EditorGUILayout.Toggle(
            new GUIContent("Use Convex",
                "Centang jika objek perlu berinteraksi dengan Rigidbody. " +
                "Non-convex MeshCollider hanya bisa collide dengan objek convex/primitive."),
            useConvex);

        includeInactive = EditorGUILayout.Toggle(
            new GUIContent("Include Inactive Objects",
                "Centang untuk juga menambahkan collider ke objek yang tidak aktif."),
            includeInactive);

        GUILayout.Space(15);

        // Tombol untuk scan dulu
        if (GUILayout.Button("Scan (Preview)", GUILayout.Height(30)))
        {
            ScanObjects();
        }

        GUILayout.Space(5);

        // Tombol untuk apply
        GUI.backgroundColor = new Color(0.4f, 0.8f, 0.4f);
        if (GUILayout.Button("Apply Colliders", GUILayout.Height(35)))
        {
            ApplyColliders();
        }
        GUI.backgroundColor = Color.white;
    }

    private void ScanObjects()
    {
        MeshFilter[] allMeshFilters = includeInactive
            ? Resources.FindObjectsOfTypeAll<MeshFilter>()
            : Object.FindObjectsOfType<MeshFilter>();

        int withoutCollider = 0;
        int withCollider = 0;

        foreach (var mf in allMeshFilters)
        {
            // Skip prefabs (hanya proses scene objects)
            if (EditorUtility.IsPersistent(mf.gameObject))
                continue;

            if (mf.GetComponent<Collider>() == null)
                withoutCollider++;
            else
                withCollider++;
        }

        EditorUtility.DisplayDialog("Scan Result",
            $"Total objek dengan mesh: {withoutCollider + withCollider}\n" +
            $"Sudah punya Collider: {withCollider}\n" +
            $"Belum punya Collider: {withoutCollider}\n\n" +
            $"Klik 'Apply Colliders' untuk menambahkan MeshCollider " +
            $"ke {withoutCollider} objek.",
            "OK");
    }

    private void ApplyColliders()
    {
        MeshFilter[] allMeshFilters = includeInactive
            ? Resources.FindObjectsOfTypeAll<MeshFilter>()
            : Object.FindObjectsOfType<MeshFilter>();

        int addedCount = 0;
        int skippedCount = 0;

        Undo.SetCurrentGroupName("Auto Setup Colliders");
        int undoGroup = Undo.GetCurrentGroup();

        foreach (var mf in allMeshFilters)
        {
            // Skip prefabs
            if (EditorUtility.IsPersistent(mf.gameObject))
                continue;

            // Skip objek yang sudah punya collider
            if (mf.GetComponent<Collider>() != null)
            {
                skippedCount++;
                continue;
            }

            // Skip jika tidak punya mesh
            if (mf.sharedMesh == null)
                continue;

            // Tambahkan MeshCollider
            MeshCollider mc = Undo.AddComponent<MeshCollider>(mf.gameObject);
            mc.sharedMesh = mf.sharedMesh;

            if (useConvex)
            {
                mc.convex = true;
            }

            addedCount++;
        }

        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log($"[AutoColliderSetup] Selesai! " +
                  $"Ditambahkan: {addedCount} MeshCollider. " +
                  $"Dilewati (sudah ada): {skippedCount}.");

        EditorUtility.DisplayDialog("Selesai!",
            $"Berhasil menambahkan {addedCount} MeshCollider.\n" +
            $"Dilewati (sudah punya Collider): {skippedCount}.\n\n" +
            $"Kamu bisa Undo (Ctrl+Z) jika ingin membatalkan.",
            "OK");
    }
}
#endif
