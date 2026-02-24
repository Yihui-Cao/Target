using System.Collections.Generic;
using UnityEngine;

public class Cursor_ : MonoBehaviour
{
    public float X_OneUnit;
    public List<RectTransform> images;
    // Update is called once per frame
    void Update()
    {
        Vector2 tempPos = new Vector2(X_OneUnit * (_DataManager.Instance.BombRange + _DataManager.Instance.BombRangeAdd), 0);
        foreach(RectTransform temp in images)
            temp.anchoredPosition = tempPos;
    }
}
