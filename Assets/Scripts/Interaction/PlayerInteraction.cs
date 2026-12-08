using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactDistance = 10f; // Base distance before scaling
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private Camera playerCamera;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
            if (playerCamera == null) playerCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        if (playerCamera == null) return;

        // Scale interact distance proportionally with Player's world scale
        float scaleY = Mathf.Max(1f, transform.lossyScale.y);
        float actualInteractDistance = interactDistance * scaleY;

        // Raycast straight from center of camera viewport
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // Draw red ray in Scene View for 3 seconds to visually debug distance
        Debug.DrawLine(ray.origin, ray.origin + (ray.direction * actualInteractDistance), Color.red, 3f);

        // Get all colliders hit along the ray
        RaycastHit[] hits = Physics.RaycastAll(ray, actualInteractDistance);

        if (hits.Length > 0)
        {
            // Sort hits by distance so closest object is checked first
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                // Skip if hitting player's own body/children
                if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                    continue;

                Debug.Log("🎯 TERKENA OBJEK: " + hit.collider.name + " (Jarak: " + hit.distance.ToString("F1") + "m) | Layer: " + LayerMask.LayerToName(hit.collider.gameObject.layer));

                IInteractable interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable == null)
                {
                    interactable = hit.collider.GetComponentInParent<IInteractable>();
                }

                if (interactable != null)
                {
                    Debug.Log("✅ 'IInteractable' BERHASIL DIPANGGIL pada " + hit.collider.name + "!");
                    interactable.Interact();
                    return;
                }
            }
        }
        else
        {
            Debug.LogWarning($"❌ Raycast TIDAK MENGENAI Apapun! (Jangkauan fisik saat ini: {actualInteractDistance:F1}m). Berdirilah lebih dekat ke pintu.");
        }
    }
}
