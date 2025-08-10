using UnityEngine;

public class PrefabSpawnManager : MonoBehaviour
{
    public static PrefabSpawnManager Instance { get; private set; }

    [System.Serializable]
    public class PrefabConfig
    {
        public GameObject prefab;
        public Vector2 position;   // posisi X & Y di world
        public Vector3 scale = Vector3.one; // skala
    }

    public PrefabConfig[] prefabsToSpawn;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public GameObject SpawnObstacle()
    {
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0)
        {
            Debug.LogWarning("⚠ Tidak ada PrefabConfig di 'prefabsToSpawn'!");
            return null;
        }

        // Coba pilih config valid (punya prefab)
        for (int attempt = 0; attempt < 8; attempt++)
        {
            int idx = Random.Range(0, prefabsToSpawn.Length);
            var cfg = prefabsToSpawn[idx];
            if (cfg == null || cfg.prefab == null) continue;

            Vector3 pos = new Vector3(cfg.position.x, cfg.position.y, 0f);
            var go = Instantiate(cfg.prefab, pos, Quaternion.identity);
            go.transform.localScale = cfg.scale;
            return go;
        }

        Debug.LogWarning("⚠ Tidak ada PrefabConfig valid (prefab null) di 'prefabsToSpawn'.");
        return null;
    }
}