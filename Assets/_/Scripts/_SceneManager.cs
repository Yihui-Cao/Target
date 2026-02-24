using System;
using System.Collections;
using System.Collections.Generic;
using Animancer;
using UnityEngine;
using UnityEngine.UI;
public enum CurrentState
{
    MainMenu,
    InGame,
    InGame_End,
    Upgrade,
    Win,
}
public class _SceneManager : MonoBehaviour
{
    [Header("Gold")]
    public Transform GoldPool;
    public Gold GlodPrefab;
    [Header("Positions")]
    public float PredictLine_Z = -4;
    public float Glod_Z = -5;
    public CurrentState CurrentState;
    [Header("Predict Line")]
    public int LineSteps = 1000;
    [Range(0.01f, 1)]
    public float PredictLine_DetectSize;
    public LayerMask Obstaclelayers;
    public Material PredictLine_White, PredictLine_Red;
    public LineRenderer PredictLine;
    [Header("Bomb")]
    [Range(5f, 90f)]
    public float DoubleSplitsAngle = 20;
    public Bomb BombPrefab;
    public Transform BombPool;
    public List<BombDef> BombDefBook;
    [Header("Data")]
    public float timeLeft;
    public int GlodAmount;
    public int EnemyAmount;
    public int bombCount;
    public bool canPredict;
    public bool canShoot;
    public bool canScroll = false;
    [Header("Physics Setting")]
    public float AirDensity = 1.25f; // kg/m3
    [Header("Canvas")]
    public float holdTime = 0.5f;
    public Text text_title, text_des, text_value, text_cost, timer;
    public RectTransform info;
    public AnimationClip info_hover;
    public CanvasGroup OUT_OF_TIME;
    public AnimancerComponent TransitionAC;
    public AnimationClip t_larger, t_smaller;
    public GameObject Shield;
    public List<CanvasGroup> UIs;
    public static _SceneManager Instance;
    public List<Text> GlodTexts;
    void Awake()
    {
        Instance = this;
        foreach(Transform child in BombPool)
        {
            child.GetComponent<Bomb>().GameStartInit();
        }
        UIs[0].transform.parent.gameObject.SetActive(true);
    }
    void Start()
    {
        ChangeState(CurrentState.MainMenu, true);
        OUT_OF_TIME.alpha = 0;
        info.GetComponent<CanvasGroup>().alpha = 0;
    }

    // Update is called once per frame
    void Update()
    {
        MainCamera.Instance.CursorUI.eulerAngles += new Vector3(0, 0, MainCamera.Instance.CursorRotationSpeed * Time.deltaTime);
        switch(CurrentState)
        {
            case CurrentState.InGame:
                UpdateTimer();
                break;
            case CurrentState.InGame_End:
                UpdateTimer();
                break;
        }
    }
    public void UpdateTimer()
    {
        timer.text = timeLeft.ToString("N2");
    }
    public float GetBombRange()
    {
        return _DataManager.Instance.BombRange * (1 + _DataManager.Instance.BombRangeAdd);
    }
    public long GetDamage()
    {
        return _DataManager.Instance.Damage + _DataManager.Instance.DamageAdd;
    }
    public float GetAttackGap()
    {
        return _DataManager.Instance.AttackGap / (1 + _DataManager.Instance.AttackGapAdd);
    }
    public int GetEnemyAmount()
    {
        return _DataManager.Instance.EnemyAmount;
    }
    public int GetEnemySize()
    {
        return _DataManager.Instance.EnemySize;
    }
    public float GetTotalTimer()
    {
        return _DataManager.Instance.timerTotal;
    }
#region Canvas
    public void PlayGame()
    {
        ChangeState(CurrentState.Upgrade);
        MainCamera.Instance.CursorUI_ac.Stop();
        MainCamera.Instance.CursorUI_ac.Play(MainCamera.Instance.CursorUI_Shoot);  
    }
    public void Continue()
    {
        ChangeState(CurrentState.InGame);
        
        MainCamera.Instance.CursorUI_ac.Stop();
        MainCamera.Instance.CursorUI_ac.Play(MainCamera.Instance.CursorUI_Shoot);  
    }
    public void SaveGame()
    {
        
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
#endregion
    public void ChangeState(CurrentState tempState, bool isForce = false)
    {
        if (isForce)
            switch(tempState)
            {
                case CurrentState.MainMenu:
                    StartCoroutine(ShowMainMenu(isForce));
                    break;
                case CurrentState.InGame:
                    break;
                case CurrentState.InGame_End:
                    break;
                case CurrentState.Upgrade:
                    break;
                case CurrentState.Win:
                    break;
                default:
                    break;
            }
        else
            switch(tempState)
            {
                case CurrentState.MainMenu:
                    StartCoroutine(ShowMainMenu());
                    break;
                case CurrentState.InGame:
                    StartCoroutine(ShowInGame());
                    break;
                case CurrentState.InGame_End:
                    StartCoroutine(ShowInGame_End());
                    break;
                case CurrentState.Upgrade:
                    StartCoroutine(ShowUpgrade());
                    break;
                case CurrentState.Win:
                    StartCoroutine(ShowWin());
                    break;
                default:
                    break;
            }
    }
    IEnumerator ShowMainMenu(bool isForce = false)
    {
        SaveGame();
        
        if (isForce)
        {
            foreach(var ui in UIs)
                if(ui.name == "MainMenu") ui.gameObject.SetActive(true);
                else ui.gameObject.SetActive(false);
            CurrentState = CurrentState.MainMenu;
            yield break;
        }

        EnableShield();
        TransitionAC.Stop();
        TransitionAC.Play(t_larger);
        yield return new WaitForSeconds(t_larger.length);

        foreach(var ui in UIs)
            if(ui.name == "MainMenu") ui.gameObject.SetActive(true);
            else ui.gameObject.SetActive(false);

        TransitionAC.Stop();
        TransitionAC.Play(t_smaller);
        yield return new WaitForSeconds(t_smaller.length);
        DisableShield();

        CurrentState = CurrentState.MainMenu;
    }
    IEnumerator ShowInGame()
    {
        EnableShield();
        TransitionAC.Stop();
        TransitionAC.Play(t_larger);
        yield return new WaitForSeconds(t_larger.length);

        foreach(var ui in UIs)
            if(ui.name == "InGame") ui.gameObject.SetActive(true);
            else ui.gameObject.SetActive(false);
        _EventManager.Instance.OnInGame();
        UpdateGold();
        UpdateTimer();

        TransitionAC.Stop();
        TransitionAC.Play(t_smaller);
        yield return new WaitForSeconds(t_smaller.length + holdTime);
        DisableShield();

        CurrentState = CurrentState.InGame;
    }
    IEnumerator ShowInGame_End()
    {
        CurrentState = CurrentState.InGame_End;

        OUT_OF_TIME.alpha = 0;
        info.GetComponent<CanvasGroup>().alpha = 0;
        while(OUT_OF_TIME.alpha != 1)
        {
            OUT_OF_TIME.alpha += Time.deltaTime;
            yield return null;
        }
        
        yield return new WaitUntil(IsGameEnd);
        ChangeState(CurrentState.Upgrade);
        yield return new WaitForSeconds(holdTime);
        _EventManager.Instance.OnInGame_End();
    }
    bool IsGameEnd()
    {
        return timeLeft <= 0 && bombCount <= 0 && GlodAmount <= 0|| EnemyAmount <= 0;
    }
    public void UpdateNodesDisplays()
    {
        foreach(var child in _DataManager.Instance.NodesParent)
        {
            (child as Transform).GetComponent<Node>().UpdateLockState();
        }
    }
    IEnumerator ShowUpgrade()
    {
        EnableShield();
        TransitionAC.Stop();
        TransitionAC.Play(t_larger);
        yield return new WaitForSeconds(t_larger.length);

        foreach(var ui in UIs)
            if(ui.name == "Upgrade") ui.gameObject.SetActive(true);
            else ui.gameObject.SetActive(false);
        OUT_OF_TIME.alpha = 0;
        info.GetComponent<CanvasGroup>().alpha = 0;
        UpdateGold();
        UpdateNodesDisplays();

        TransitionAC.Stop();
        TransitionAC.Play(t_smaller);
        yield return new WaitForSeconds(t_smaller.length);
        DisableShield();
        CurrentState = CurrentState.Upgrade;
    }
    IEnumerator ShowWin()
    {
        SaveGame();
        
        EnableShield();
        TransitionAC.Stop();
        TransitionAC.Play(t_larger);
        yield return new WaitForSeconds(t_larger.length);

        foreach(var ui in UIs)
            if(ui.name == "Win") ui.gameObject.SetActive(true);
            else ui.gameObject.SetActive(false);
        UpdateGold();

        TransitionAC.Stop();
        TransitionAC.Play(t_smaller);
        yield return new WaitForSeconds(t_smaller.length);
        DisableShield();

        CurrentState = CurrentState.Win;
    }
    public void GenerateGold(Vector3 SpawnPosition, int price)
    {
        Gold temp = null;
        foreach(Transform child in GoldPool)
        {
            if (!child.GetComponent<Gold>().enabled)
            {
                temp = child.GetComponent<Gold>();
                break;
            }
        }

        if (temp == null)
            temp = Instantiate(GlodPrefab, SpawnPosition, Quaternion.identity);

        temp.Init(SpawnPosition, price);
    }
    public void Shoot(BombResult bombResult)
    {
        Bomb temp = null;
        foreach(Transform child in BombPool)
        {
            if (!child.GetComponent<Bomb>().enabledBoost)
            {
                temp = child.GetComponent<Bomb>();
                break;
            }
        }
        
        if (temp == null)
            temp = Instantiate(BombPrefab.gameObject).GetComponent<Bomb>();

        temp.transform.parent = BombPool;
        temp.Init(bombResult);
    }
    public void EnableShield() => Shield.SetActive(true);
    public void DisableShield() => Shield.SetActive(false);
    public void UpdateGold(long tempGold = 0)
    {
        _DataManager.Instance.Gold += tempGold;
        UpdateGold_UI();
    }
    void UpdateGold_UI()
    {
        foreach(var GlodText in GlodTexts)
            GlodText.text = _DataManager.Instance.Gold.ToString("N0");
    }
}
[Serializable]
public class BombDef
{
    public string name;
    [Tooltip("每个fixeddeltatime的旋转角度")]
    [Range(-50, 50)]
    public float RotationSpeed;
}