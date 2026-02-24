using System;
using UnityEngine;
using Animancer;

public class MainCamera : MonoBehaviour
{
    Camera main;
    public float CursorRotationSpeed;
    [Range(0, 1)]
    public float CursorTrackSpeed = 0.5f;
    public AnimancerComponent CursorUI_ac;
    public AnimationClip CursorUI_Shoot;
    public Transform CursorUI, ThrowPivot, ThrowPoint, Player;
    [Header("Do Not Configure")]
    public Vector3 CursorPosWorld;
    public Vector3 CursorPosScreen;
    public Vector3 CursorPosLogic
    {
        get
        {
            return CursorPosScreen;
        }
    }
    public static MainCamera Instance;
    void Awake()
    {
        main = GetComponent<Camera>();
        Instance = this;
    }
    void Start()
    {
        
    }
    float record = 0;
    // Update is called once per frame
    void Update()
    {
        {// Control CursorUI Visibility
            Cursor.visible = false;
        }
        {// Collect Positions
            Ray ray = main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, LayerMask.GetMask("ClickBoard")))
            {
                // ✅ 世界坐标
                CursorPosWorld = hit.point;

                // ✅ 屏幕坐标（给 UI 用）
                CursorPosScreen = main.WorldToScreenPoint(CursorPosWorld);
                CursorPosScreen = new Vector3(CursorPosScreen.x, CursorPosScreen.y, 0);
            }
        }

        {// Set Aiming Cursor 
            CursorUI.position = Vector3.Lerp(CursorUI.position, CursorPosScreen, CursorTrackSpeed);
        }

        if (_SceneManager.Instance.canScroll)
        {// Control Angle, Legacy
            float scroll = Input.mouseScrollDelta.y;

            if (scroll != 0)
            {
                Vector3 euler = ThrowPivot.localEulerAngles;

                // 转成 -180 ~ 180
                float z = euler.z;
                if (z > 180f) z -= 360f;

                // 一格 = 1 度
                z += scroll > 0 ? 1f : -1f;

                // 限制范围
                z = Mathf.Clamp(z, 5f, 89f);

                ThrowPivot.localEulerAngles = new Vector3(
                    euler.x,
                    euler.y,
                    z
                );
            }
        }

        // TODO: correct flow: predict -> show line -> shoot || predict -> shoot -> show line

        BombResult bombResult = null;
        {// get bomb reult, TODO: 根据可用的角度范围来predict
            bombResult = Predict(ThrowPoint.position, ThrowPoint.position - ThrowPivot.position, CursorPosWorld);
        }

        {// display/hide predict line
            ControlPredictLine(bombResult);
        }

        {// shoot bomb
            if (_SceneManager.Instance.CurrentState == CurrentState.InGame && bombResult != null)
            {
                if (Time.time - record >= _SceneManager.Instance.GetAttackGap())
                {
                    if (!bombResult.result)
                        Debug.Log("cannot reach");
                    else
                    {
                        _SceneManager.Instance.Shoot(bombResult);

                        {// Art
                            Instance.CursorUI_ac.Stop();
                            Instance.CursorUI_ac.Play(Instance.CursorUI_Shoot);
                        }
                    }
                    record = Time.time;
                }
            }
        }
        
    }

    public BombResult Predict(Vector3 spawnPoint, Vector3 direction, Vector3 destination)
    {
        Vector3 gravity = _DataManager.Instance.Gravity;
        Vector3 wind = _DataManager.Instance.Wind;

        // 强制 Z=0
        spawnPoint.z = destination.z = direction.z = 0;
        direction.Normalize();

        Vector3 delta3 = destination - spawnPoint;
        float dx = delta3.x;
        float dy = delta3.y;

        float ax = wind.x;
        float ay = gravity.y; // 通常负数

        float cos = direction.x;
        float sin = direction.y;

        // ❗方向几乎竖直，会导致用 x 解 v 不稳定
        if (Mathf.Abs(cos) < 1e-5f && Mathf.Abs(sin) < 1e-5f)
            return new BombResult();

        // 解 t^2
        float numerator = 2f * (sin * dx - cos * dy);
        float denominator = (sin * ax - cos * ay);

        // denominator≈0：公式会炸（特殊情况），这里先直接判失败（或你要我给数值解法我也能补）
        if (Mathf.Abs(denominator) < 1e-6f)
            return new BombResult();

        float t2 = numerator / denominator;
        if (t2 <= 0 || float.IsNaN(t2) || float.IsInfinity(t2))
            return new BombResult();

        float t = Mathf.Sqrt(t2);

        // 反推 v（优先用 cos 稳定的那边）
        float v;
        if (Mathf.Abs(cos) > 1e-5f)
            v = (dx - 0.5f * ax * t2) / (cos * t);
        else
            v = (dy - 0.5f * ay * t2) / (sin * t);

        if (v <= 0 || float.IsNaN(v) || float.IsInfinity(v))
            return new BombResult();

        // 设置初速度 & 总加速度（风持续作用）
        Vector3 velocity = direction * v;
        Vector3 acceleration = new Vector3(ax, ay, 0);

        gameObject.SetActive(true);
        return new BombResult(true, velocity, acceleration, spawnPoint, gravity, wind, _SceneManager.Instance.GetDamage(),
            _SceneManager.Instance.GetBombRange());
    }
    public void ControlPredictLine(BombResult bombResult)
    {
        LineRenderer line = _SceneManager.Instance.PredictLine;
        if(!_SceneManager.Instance.canPredict)
        {
            line.gameObject.SetActive(false);
            return;
        }
        if(bombResult == null)
        {
            line.gameObject.SetActive(false);
            return;
        }
        line.gameObject.SetActive(true);
        
        if (!bombResult.result)
        {
            line.material = _SceneManager.Instance.PredictLine_Red;
            return;
        }
        else
        {
            line.material = _SceneManager.Instance.PredictLine_White;
        }
        
        Vector3 pos = bombResult.spawnPoint; pos.z = _SceneManager.Instance.PredictLine_Z;
        Vector3 vel = bombResult.velocity_init;
        Vector3 acc = bombResult.acceleration;

        float dt = Time.fixedDeltaTime;

        int maxSteps = _SceneManager.Instance.LineSteps;

        line.positionCount = maxSteps;

        for (int i = 0; i < maxSteps; i++)
        {
            line.SetPosition(i, pos);

            vel += acc * dt;
            pos += vel * dt;

            Collider[] colliders = Physics.OverlapBox(new Vector3(pos.x, pos.y, 0),
                Vector3.one * _SceneManager.Instance.PredictLine_DetectSize, Quaternion.identity,
                _SceneManager.Instance.Obstaclelayers);

            if (colliders.Length > 0)
            {
                line.positionCount = i - 1;
                break;
            }
        }
    }
}
public class BombResult
{
    public bool result;
    public Vector3 velocity_init;
    public Vector3 acceleration;
    public Vector3 spawnPoint;
    public Vector3 gravity;
    public Vector3 wind;
    public long Damage;
    public float Radius;
    public BombResult(bool result = false, Vector3 velocity_init = new Vector3(), Vector3 acceleration = new Vector3(),
        Vector3 spawnPoint = new Vector3(), Vector3 gravity = new Vector3(), Vector3 wind = new Vector3(), long Damage = 0,
        float Radius = 0)
    {
        this.result = result;
        this.velocity_init = velocity_init;
        this.acceleration = acceleration;
        this.spawnPoint = spawnPoint;
        this.gravity = gravity;
        this.wind = wind;
        this.Damage = Damage;
        this.Radius = Radius;
        if (result && Damage == 0)
        {
            Debug.LogError("Damage Should Not Be 0");
        }
        if (result && Radius == 0f)
        {
            Debug.LogError("Radius Should Not Be 0");
        }
    }
}
