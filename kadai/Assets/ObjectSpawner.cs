using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public int spawnCount = 7;       // 横に増やしたい本数
    public float lineSpacing = 2.5f; // 矢印同士の横の間隔

    void Start()
    {
        if (prefabToSpawn == null) return;

        // プレハブ（オリジナル）自身が持っている「本来の座標」をベースにします
        Vector3 origPos = prefabToSpawn.transform.position;
        Quaternion origRot = prefabToSpawn.transform.rotation;

        // オリジナルのY（高さ）とZ（上下ライン）を完全に維持したまま、横（X軸）へ複製を並べます
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                origPos.x + (i * lineSpacing),
                origPos.y, // オリジナルの高さを維持
                origPos.z  // オリジナルのZ軸を完全に維持
            );

            Instantiate(prefabToSpawn, spawnPosition, origRot);
        }
    }
}