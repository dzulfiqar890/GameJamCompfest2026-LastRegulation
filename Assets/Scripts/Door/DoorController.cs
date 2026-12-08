using UnityEngine;

public enum HingeSide
{
    Automatic,
    Left,
    Right,
    Front,
    Back,
    Custom
}

public class DoorController : MonoBehaviour, IInteractable
{
    [Header("Door Settings")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 3f;

    [Header("Hinge / Engsel")]
    [SerializeField] private HingeSide hingeSide = HingeSide.Automatic;

    [Tooltip("Arah engsel relatif dari center pintu. Hanya digunakan jika Hinge Side = Custom atau sebagai petunjuk arah untuk Automatic.")]
    [SerializeField] private Vector3 hingeDirection = new Vector3(-0.5f, 0, 0);

    [Tooltip("Jika true, posisi engsel dihitung otomatis dari ukuran mesh pintu. " +
             "hingeDirection/hingeSide hanya menentukan ARAH.")]
    [SerializeField] private bool autoDetectHingeFromMesh = true;

    private Transform pivotParent;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    private bool isOpen;

    private void Start()
    {
        CreateRuntimePivot();
    }

    private void CreateRuntimePivot()
    {
        // Hitung posisi engsel
        Vector3 hingeWorldPos = CalculateHingePosition();

        // Buat empty GameObject sebagai pivot parent
        pivotParent = new GameObject(gameObject.name + "_Pivot").transform;
        pivotParent.position = hingeWorldPos;
        pivotParent.rotation = transform.rotation;

        // Jika pintu punya parent, simpan di parent yang sama
        if (transform.parent != null)
        {
            pivotParent.SetParent(transform.parent, true);
        }

        // Jadikan pintu sebagai child dari pivot
        transform.SetParent(pivotParent, true);

        // Simpan rotasi awal dan target
        closedRotation = pivotParent.localRotation;
        openedRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }

    private Vector3 CalculateHingePosition()
    {
        if (autoDetectHingeFromMesh)
        {
            MeshFilter mf = GetComponent<MeshFilter>();
            Transform targetTransform = transform;
            
            if (mf == null)
            {
                mf = GetComponentInChildren<MeshFilter>();
                if (mf != null)
                {
                    targetTransform = mf.transform;
                }
            }
            
            if (mf != null && mf.sharedMesh != null)
            {
                Bounds localBounds = mf.sharedMesh.bounds;
                Vector3 localCenter = localBounds.center;
                Vector3 localSize = localBounds.size;

                Vector3 localOffset = Vector3.zero;

                switch (hingeSide)
                {
                    case HingeSide.Automatic:
                        // Tentukan axis horizontal mana yang lebih lebar (lebar pintu)
                        if (localSize.x > localSize.z)
                        {
                            // Lebar pintu ada di sumbu X. Gunakan sign dari hingeDirection.x
                            float sign = hingeDirection.x >= 0 ? 0.5f : -0.5f;
                            localOffset.x = sign * localSize.x;
                        }
                        else
                        {
                            // Lebar pintu ada di sumbu Z. Gunakan sign dari hingeDirection.z
                            float sign = (hingeDirection.z != 0 ? hingeDirection.z : hingeDirection.x) >= 0 ? 0.5f : -0.5f;
                            localOffset.z = sign * localSize.z;
                        }
                        break;

                    case HingeSide.Left:
                        localOffset.x = -0.5f * localSize.x;
                        break;
                    case HingeSide.Right:
                        localOffset.x = 0.5f * localSize.x;
                        break;
                    case HingeSide.Front:
                        localOffset.z = 0.5f * localSize.z;
                        break;
                    case HingeSide.Back:
                        localOffset.z = -0.5f * localSize.z;
                        break;
                    case HingeSide.Custom:
                        localOffset = new Vector3(
                            hingeDirection.x * localSize.x,
                            hingeDirection.y * localSize.y,
                            hingeDirection.z * localSize.z
                        );
                        break;
                }

                Vector3 localHingePos = localCenter + localOffset;
                return targetTransform.TransformPoint(localHingePos);
            }
        }

        // Fallback: gunakan hingeDirection
        return transform.TransformPoint(hingeDirection);
    }

    private void Update()
    {
        if (pivotParent == null) return;

        Quaternion target = isOpen ? openedRotation : closedRotation;

        // Slerp untuk rotasi yang smooth dan natural
        pivotParent.localRotation = Quaternion.Slerp(
            pivotParent.localRotation,
            target,
            Time.deltaTime * openSpeed
        );
    }

    public void Interact()
    {
        isOpen = !isOpen;
    }
}