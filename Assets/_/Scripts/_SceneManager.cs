using System;
using System.Collections.Generic;
using UnityEngine;

public class _SceneManager : MonoBehaviour
{
    [Header("Player Data")]
    public float Damage = 1;
    public float BombRange = 1;
    [Header("Predict Line")]
    public int LineSteps = 1000;
    [Range(0.01f, 1)]
    public float PredictLine_DetectSize;
    public LayerMask Obstaclelayers;
    public float PredictLine_Z = -5;
    public Material PredictLine_White, PredictLine_Red;
    public LineRenderer PredictLine;
    [Header("Bomb")]
    public Bomb BombPrefab;
    public Transform BombPool;
    public List<BombDef> BombDefBook;
    [Header("Data")]
    public bool canPredict;
    public bool canShoot;
    public bool InGame;
    [Header("Physics Setting")]
    public float AirDensity = 1.25f; // kg/m3
    [Header("Canvas")]
    public CanvasGroup StartScreen;
    public CanvasGroup MainScreen;
    public static _SceneManager Instance;
    void Awake()
    {
        Instance = this;
        foreach(Transform child in BombPool)
        {
            child.gameObject.SetActive(false);
        }
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        MainCamera.Instance.CursorUI.eulerAngles += new Vector3(0, 0, MainCamera.Instance.CursorRotationSpeed * Time.deltaTime);
    }
    public Action OnGameStart;
    void StartGame()
    {
        InGame = true;
        OnGameStart?.Invoke();
    }
    public float GetBombRange()
    {
        return BombRange;
    }
    #region Canvas
    public void Start_StartScreen()
    {
        StartScreen.gameObject.SetActive(false);
        MainScreen.gameObject.SetActive(true);
    }
    public void EnterHell()
    {
        MainScreen.gameObject.SetActive(false);
        StartGame();
    }
    public void SaveandQuittoDesktop()
    {
        #if UNITY_EDITOR
            // 编辑器里停止运行
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // 打包后的程序退出
            Application.Quit();
        #endif
    }
    public void Shoot(BombResult bombResult)
    {
        Bomb temp = null;
        foreach(Transform child in BombPool)
        {
            if (!child.gameObject.activeSelf)
            {
                temp = child.GetComponent<Bomb>();
                break;
            }
        }
        
        if (temp == null)
            temp = Instantiate(BombPrefab.gameObject).GetComponent<Bomb>();

        temp.transform.parent = BombPool;
        temp.Init(bombResult);

        {// Art
            MainCamera.Instance.CursorUI_ac.Stop();
            MainCamera.Instance.CursorUI_ac.Play(MainCamera.Instance.CursorUI_Shoot);
        }
    }
    #endregion
}
[Serializable]
public class BombDef
{
    public string name;
    [Tooltip("每个fixeddeltatime的旋转角度")]
    [Range(-50, 50)]
    public float RotationSpeed;
}