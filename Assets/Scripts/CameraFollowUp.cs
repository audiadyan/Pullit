using UnityEngine;

public class CameraFollowUpOnly : MonoBehaviour
{
    [Header("Target")]
    public Transform target;     // drag Transform player

    [Header("Behavior")]
    public bool followX = false; // true kalau mau ikut sumbu X
    [Range(0f, 1f)]
    public float verticalAnchor = 1f/3f; // 0.33 = sepertiga dari bawah layar
    public float smooth = 0f;    // 0 = tanpa smoothing, >0 = lebih halus (mis. 5)

    float maxCamY;               // kamera hanya boleh naik sampai nilai ini
    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        maxCamY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null || cam == null) return;

        Vector3 pos = transform.position;

        // --- Vertical (Up-only) dengan anchor 1/3 ---
        // Hitung camY yang akan menempatkan player di posisi viewport 'verticalAnchor'
        // Rumus ortho: camY = playerY + orthoSize * (1 - 2 * anchor)
        float desiredCamY = pos.y;

        if (cam.orthographic)
        {
            float camYToKeepPlayerAtAnchor = target.position.y + cam.orthographicSize * (1f - 2f * verticalAnchor);

            // Kamera hanya boleh naik (monotonic)
            desiredCamY = Mathf.Max(maxCamY, camYToKeepPlayerAtAnchor);
        }
        else
        {
            // Fallback perspektif: naik kalau player di atas anchor
            Vector3 vp = cam.WorldToViewportPoint(target.position);
            if (vp.y > verticalAnchor)
            {
                // Dorong kamera naik proporsional selisihnya
                float k = (vp.y - verticalAnchor); // 0..1
                desiredCamY = Mathf.Max(maxCamY, pos.y + k * 10f); // 10f: konstanta dorong sederhana
            }
            else
            {
                desiredCamY = Mathf.Max(maxCamY, pos.y);
            }
        }

        // Update batas tertinggi kamera
        maxCamY = Mathf.Max(maxCamY, desiredCamY);

        // --- Horizontal (optional) ---
        float targetX = followX ? target.position.x : pos.x;

        // --- Apply (dengan/ tanpa smoothing) ---
        if (smooth > 0f)
        {
            float t = 1f - Mathf.Exp(-smooth * Time.deltaTime);
            pos.y = Mathf.Lerp(pos.y, maxCamY, t);
            pos.x = Mathf.Lerp(pos.x, targetX, t);
        }
        else
        {
            pos.y = maxCamY;
            pos.x = targetX;
        }

        transform.position = pos;
    }
}