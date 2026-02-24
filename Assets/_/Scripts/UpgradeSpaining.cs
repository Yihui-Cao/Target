using UnityEngine;

public class UpgradeSpaining : MonoBehaviour
{
    RectTransform rect;

    public float rotateSpeed = 90f; // 每秒转多少度

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        rect.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}