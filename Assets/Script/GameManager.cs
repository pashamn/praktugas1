using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject MerahKoin;
    public GameObject KuningKoin;
    public GameObject HijauKoin;
    public GameObject BiruKoin;
    public GameObject HitamKoin;

    [Header("Coin Counts")]
    public int MerahKoinCount = 5;
    public int KuningKoinCount = 5;
    public int HijauKoinCount = 5;
    public int BiruKoinCount = 5;
    public int HitamKoinCount = 5;

    [Header("Spawn Area")]
    public MeshCollider Lantai;

    void Start()
    {
        SpawnKoin(MerahKoin, MerahKoinCount);
        SpawnKoin(KuningKoin, KuningKoinCount);
        SpawnKoin(HijauKoin, HijauKoinCount);
        SpawnKoin(BiruKoin, BiruKoinCount);
        SpawnKoin(HitamKoin, HitamKoinCount);
    }

    public void SpawnKoin(GameObject Object, int count)
    {
        if (Lantai == null || Object == null) return;

        for (int i = 0; i < count; i++)
        {
            float x = Random.Range(Lantai.bounds.min.x, Lantai.bounds.max.x);
            float z = Random.Range(Lantai.bounds.min.z, Lantai.bounds.max.z);
            
            Instantiate(Object, new Vector3(x, Lantai.bounds.max.y + 0.5f, z), Quaternion.identity);
        }
    }
}