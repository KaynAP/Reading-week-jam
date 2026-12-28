using System.Collections.Generic;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BuySellItemSO", menuName = "Hello, How Are You?/PC/Website Generation/BuySellItemSO")]
public class BuySellItemSO : ScriptableObject
{
    public List<BuySellItemData> buySellItems;

    public Dictionary<int, BuySellItemData> GetDictionary()
    {
        Dictionary<int, BuySellItemData> result = new Dictionary<int, BuySellItemData>();
        for (int i = 0; i < buySellItems.Count; i++)
        {
            result.Add(i, buySellItems[i]);
        }
        return result;
    }
}

[Serializable]
public class BuySellItemData
{
    public string itemName;
    public int minValue;
    public int maxValue;
    public Sprite image;
}
