using UnityEngine;

public class boomSpawn : MonoBehaviour
{
    [Header("prefab")]
    public GameObject explosionPrefab;

    [Header("spawnpoint")]
    public Transform spawnPoint;

    public void SpawnBoom()
    {

        Vector3 pos;
        if (spawnPoint != null)
        {
            pos = spawnPoint.position;
        }
        else
        {
            Camera cam = Camera.main;
            pos = cam.transform.position;
            pos.z = 0f;
        }

        Instantiate(explosionPrefab, pos, Quaternion.identity);
    }
}
