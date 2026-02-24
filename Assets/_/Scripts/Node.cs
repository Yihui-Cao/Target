using System.Collections.Generic;
using Animancer;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum NodeTitle
{
    Unassigned,
    ExplosionDamage,
    ExplosionRadius,
    ThrowSpeed,
    AkumaAmount,
    AkumaSize,

    MoreTime,
    SoulMakerChance,
    SoulMaker,
    AkumaFresh,

    DoubleSplits,

    GoldMaker,
    GoldMakerChance,
    GoldMakerFrequence,
}
public class Node : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Configure Only")]
    public NodeTitle Title;
    public float Value;
    public long Cost = 1;
    public List<Node> parents;
    [Header("Do Not Configure")]
    public bool Unlocked;
    Button button;
    void Awake()
    {
        button = GetComponent<Button>();
    }
    public void Active()
    {
        if (_DataManager.Instance.Gold < Cost)
        {
            return;
        }

        _SceneManager.Instance.UpdateGold(-Cost);
        Unlocked = true;
        switch(Title) //upgrade
        {
            case NodeTitle.ExplosionDamage:
                _DataManager.Instance.DamageAdd += (int)Value;
                break;
            case NodeTitle.ExplosionRadius:
                _DataManager.Instance.BombRangeAdd += Value;
                break;
            case NodeTitle.ThrowSpeed:
                _DataManager.Instance.AttackGapAdd += Value;
                break;
            case NodeTitle.AkumaAmount:
                _DataManager.Instance.EnemyAmount += (int)Value;
                break;
            case NodeTitle.AkumaSize:
                _DataManager.Instance.EnemySize += (int)Value;
                break;

            case NodeTitle.MoreTime:
                _DataManager.Instance.timerTotal += Value;
                break;
            case NodeTitle.SoulMakerChance:
                break;
            case NodeTitle.SoulMaker:
                break;
            case NodeTitle.AkumaFresh:
                break;

            case NodeTitle.DoubleSplits:
                _DataManager.Instance.DoubleSplits = true;
                break;
            case NodeTitle.GoldMaker:
                break;
            case NodeTitle.GoldMakerChance:
                break;
            case NodeTitle.GoldMakerFrequence:
                break;
                
        }

        _SceneManager.Instance.UpdateNodesDisplays();
        _SceneManager.Instance.info.GetComponent<CanvasGroup>().alpha = 0;

        
        MainCamera.Instance.CursorUI_ac.Stop();
        MainCamera.Instance.CursorUI_ac.Play(MainCamera.Instance.CursorUI_Shoot);  
    }
    public void UpdateLockState()
    {
        if (Unlocked)
        {
            button.interactable = false;
        }

        gameObject.SetActive(false);
        foreach(Node temp in parents)
            if (temp.Unlocked)
            {
                gameObject.SetActive(true);
                break;
            }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerEnter != gameObject)
            return;

        OnHoverEnter();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerEnter != gameObject)
            return;
            
        OnHoverExit();
    }

    void OnHoverEnter()
    {
        if (Unlocked) return;

        _SceneManager.Instance.text_cost.text = "$" + Cost.ToString("N0");
        if (_DataManager.Instance.Gold < Cost)
        {
            ColorUtility.TryParseHtmlString("#D9354C", out var col);
            _SceneManager.Instance.text_cost.color = col;
        }
        else
        {
            ColorUtility.TryParseHtmlString("#9BA5D7", out var col);
            _SceneManager.Instance.text_cost.color = col;
        }
        switch(Title) // Show Infomation
        {
            case NodeTitle.ExplosionDamage:
                _SceneManager.Instance.text_title.text = "Explosion Damage";
                _SceneManager.Instance.text_des.text = _SceneManager.Instance.GetDamage().ToString() + " -> " + (_SceneManager.Instance.GetDamage() + Value).ToString();
                _SceneManager.Instance.text_value.text = "+" + Value.ToString();
                break;
            case NodeTitle.ExplosionRadius:
                _SceneManager.Instance.text_title.text = "Explosion Radius";
                _SceneManager.Instance.text_des.text = (100 *  _SceneManager.Instance.GetBombRange()).ToString() + "% -> " + (100 *  (_SceneManager.Instance.GetBombRange() + Value)).ToString() + "%";
                _SceneManager.Instance.text_value.text = "+%" + (Value * 100).ToString();
                break;
            case NodeTitle.ThrowSpeed:
                _SceneManager.Instance.text_title.text = "Throw Speed";
                _SceneManager.Instance.text_des.text = (100 * (1 + _DataManager.Instance.AttackGapAdd)).ToString() + "% -> " + (100 * (1 + _DataManager.Instance.AttackGapAdd + Value)).ToString() + "%";
                _SceneManager.Instance.text_value.text = "+%" + (Value * 100).ToString();
                break;
            case NodeTitle.AkumaAmount:
                _SceneManager.Instance.text_title.text = "Akuma Amount";
                _SceneManager.Instance.text_des.text = _SceneManager.Instance.GetEnemyAmount().ToString() + " -> " + (_SceneManager.Instance.GetEnemyAmount() + Value).ToString();
                _SceneManager.Instance.text_value.text = "+" + Value.ToString();
                break;
            case NodeTitle.AkumaSize:
                _SceneManager.Instance.text_title.text = "Akuma Size";
                _SceneManager.Instance.text_des.text = _SceneManager.Instance.GetEnemySize().ToString() + " -> " + (_SceneManager.Instance.GetEnemySize() + Value).ToString();
                _SceneManager.Instance.text_value.text = "+" + Value.ToString();
                break;

            case NodeTitle.MoreTime:
                _SceneManager.Instance.text_title.text = "More Time";
                _SceneManager.Instance.text_des.text = _SceneManager.Instance.GetTotalTimer().ToString() + " -> " + (_SceneManager.Instance.GetTotalTimer() + Value).ToString();
                _SceneManager.Instance.text_value.text = "+" + Value.ToString();
                break;
            case NodeTitle.SoulMakerChance:
                break;
            case NodeTitle.SoulMaker:
                break;
            case NodeTitle.AkumaFresh:
                break;

            case NodeTitle.DoubleSplits:
                _SceneManager.Instance.text_title.text = "Double Splits";
                _SceneManager.Instance.text_des.text = "Boomerang splits when it enters screen.";
                _SceneManager.Instance.text_value.text = "+2, 10% damage & 70% radius per split";
                break;

            case NodeTitle.GoldMaker:
                break;
            case NodeTitle.GoldMakerChance:
                break;
            case NodeTitle.GoldMakerFrequence:
                break;
            case NodeTitle.Unassigned:
                _SceneManager.Instance.text_title.text = "----";
                _SceneManager.Instance.text_des.text =  "----";
                _SceneManager.Instance.text_value.text =  "----";
                // _SceneManager.Instance.text_cost.text = "----";
                break;
        }
        _SceneManager.Instance.info.GetComponent<CanvasGroup>().alpha = 1;
        _SceneManager.Instance.info.GetComponent<AnimancerComponent>().Stop();
        _SceneManager.Instance.info.GetComponent<AnimancerComponent>().Play(_SceneManager.Instance.info_hover);
        _SceneManager.Instance.info.anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
    }

    void OnHoverExit()
    {
        if (Unlocked) return;

        _SceneManager.Instance.info.GetComponent<CanvasGroup>().alpha = 0;
    }
}
