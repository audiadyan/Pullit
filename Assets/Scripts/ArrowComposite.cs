using UnityEngine;

public class ArrowComposite : MonoBehaviour
{
    // [Header("Refs")]
    // public Transform head;
    // public Transform segmentContainer;

    // [Header("Sizes")]
    // public float segmentWidth = 0.6f; // lebar satu kotak (world unit, sumbu X lokal)
    // public float headLength = 0.8f; // panjang head di depan segmen
    // public float headAngleOffset = 0f; // offset rotasi lokal head bila sprite-nya tidak menghadap +X

    [Header("Spacing (segments only)")]
    public Transform[] segments;
    [SerializeField] float seg0MoveScale = 0.5f;
    [SerializeField] float seg1MoveScale = 0.55f;
    [SerializeField] float seg2MoveScale = 0.8f;
    [SerializeField] float forwardOffset = 0.3f;

    public void LayoutArrow(Vector3 playerPos, Vector3 dragPos)
    {
        Vector3 delta = dragPos - playerPos;
        float len = delta.magnitude;

        // Arah aman jika len sangat kecil
        Vector3 dir = len > 1e-4f ? delta / len * forwardOffset : Vector3.up;

        // Linear terhadap len:
        float seg0Move = len * seg0MoveScale;
        float seg1Move = len * seg1MoveScale; // segmen 1 menjauh "lebih sedikit"
        float seg2Move = len * seg2MoveScale; // segmen 2 menjauh "lebih banyak"

        // ===== Posisi =====
        // Segmen 0: tetap di player
        if (segments.Length > 0)
        {
            Vector3 pos0 = playerPos + dir * seg0Move;
            segments[0].position = pos0;
            segments[0].rotation = Quaternion.LookRotation(Vector3.forward, dir) * Quaternion.Euler(0, 0, 45f);
        }

        // Segmen 1: menjauh sesuai skala 1
        if (segments.Length > 1)
        {
            Vector3 pos1 = playerPos + dir * seg1Move;
            segments[1].position = pos1;
            segments[1].rotation = Quaternion.LookRotation(Vector3.forward, dir) * Quaternion.Euler(0, 0, 45f);
        }

        // Segmen 2: menjauh lebih jauh (skala 2 > skala 1)
        if (segments.Length > 2)
        {
            Vector3 pos2 = playerPos + dir * seg2Move;
            segments[2].position = pos2;
            segments[2].rotation = Quaternion.LookRotation(Vector3.forward, dir) * Quaternion.Euler(0, 0, 45f);
        }

        // Kalau ada segmen ekstra (index >=3), kamu bisa kasih progresi skala:
        for (int i = 3; i < segments.Length; i++)
        {
            // t=0 saat i=1, t=1 saat i=segments.Length-1 (lalu di-clamp)
            float t = (segments.Length > 2)
                ? Mathf.Clamp01((i - 1f) / (segments.Length - 1f))
                : 1f;

            float extraGrowPerIndex = 0.05f; // contoh
            float scale = seg2MoveScale + (i - 2) * extraGrowPerIndex;
            float move = len * scale;

            Vector3 pos = playerPos + dir * (forwardOffset + move);
            segments[i].position = pos;
            segments[i].rotation = Quaternion.LookRotation(Vector3.forward, dir) * Quaternion.Euler(0, 0, 45f);
        }
    }
}