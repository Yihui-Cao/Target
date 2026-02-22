using UnityEngine;

public class Gold : MonoBehaviour
{
    public float Speed;
    public float CurveHeight = 5f;
    public ParticleSystem gold, trace;
    public float stopDistance = 0.2f;
    [Header("Do Not Configure")]
    public int price;
    public Vector3 TargetPosition;Vector3 startPos;
    float t;
    float height;
    void Awake()
    {
        enabled = false;
        gold.Stop();
        trace.Stop();
    }
    void Update()
    {
        t += Speed * Time.deltaTime;

        t = Mathf.Clamp01(t);

        // 基础直线
        Vector3 pos = Vector3.Lerp(startPos, TargetPosition, t);

        // 加一个抛物线偏移（0→1→0）
        float curve = 4f * t * (1f - t);

        pos.y += curve * height;

        // 锁死Z轴
        pos.z = startPos.z;

        transform.position = pos;

        if (t >= 1f)
            Deactive();
    }
    public void Init(Vector3 SpawnPosition, int tempprice)
    {
        SpawnPosition.z = _SceneManager.Instance.Glod_Z;
        transform.position = SpawnPosition;
        startPos = transform.position;
        t = 0;
        height = UnityEngine.Random.Range(-CurveHeight, CurveHeight);
        price = tempprice;
        TargetPosition = MainCamera.Instance.Player.position;
        TargetPosition.z = _SceneManager.Instance.Glod_Z;
        enabled = true;
        gold.Play();
        trace.Play();
        _SceneManager.Instance.GlodAmount += 1;
    }
    public void Deactive()
    {
        enabled = false;
        gold.Stop();
        trace.Stop();

        _SceneManager.Instance.UpdateGold(price);
        _SceneManager.Instance.GlodAmount -= 1;
    }
}
