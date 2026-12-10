using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectCode : MonoBehaviour
{
    public float speed = 5f;

    [Header("スタート地点を【右】にずらす距離")]
    public float startOffset = 0f;

    [Header("終了地点を【左】に引っ込める距離")]
    public float endOffset = 0f;

    private float customMinX;
    private float customMaxX;
    private float customWidth;

    private float fixedY;
    private float fixedZ;

    void Start()
    {
        // 工場によってオリジナルの正しいZ軸の高さに並べられた座標を完全固定
        fixedY = transform.position.y;
        fixedZ = transform.position.z;

        // 床（Plane）の横幅（X軸）を計測し、カスタム範囲を計算
        GameObject targetPlane = GameObject.Find("Plane");
        if (targetPlane != null)
        {
            MeshRenderer planeRenderer = targetPlane.GetComponent<MeshRenderer>();
            if (planeRenderer != null)
            {
                float minX = planeRenderer.bounds.min.x;
                float maxX = planeRenderer.bounds.max.x;

                customMinX = minX + startOffset;
                customMaxX = maxX - endOffset;
                customWidth = customMaxX - customMinX;

                if (customWidth <= 0f) customWidth = 0.1f;
            }
        }
    }

    void Update()
    {
        // 世界の「右方向（X軸）」に向かって等速移動
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);

        // 指定された範囲内だけでループ計算
        float movedX = transform.position.x - customMinX;
        float loopedX = Mathf.Repeat(movedX, customWidth) + customMinX;

        // X軸のみループさせ、高さ（Y）と奥行き（Z）は完全に固定して反映
        transform.position = new Vector3(loopedX, fixedY, fixedZ);
    }
}