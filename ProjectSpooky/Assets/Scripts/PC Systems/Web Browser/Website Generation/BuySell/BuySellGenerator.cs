using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class BuySellGenerator : IWebsiteGenerator
{
    public int maxPosts = 15;
    public BuySellContent content;
    private Dictionary<int, BuySellItemData> itemData;
    private static readonly ItemCondition[] ItemConditions = (ItemCondition[])Enum.GetValues(typeof(ItemCondition));
    public void Initialize(BuySellItemSO items)
    {
        this.itemData = items.GetDictionary();
    }
    public void GenerateWebsite()
    {
        content = new BuySellContent();
        List<int> availableItems = new List<int>(itemData.Keys);
        for (int i = 0; i < maxPosts; i++)
        {
            if (availableItems.Count == 0) break;
            int postID = UnityEngine.Random.Range(0, availableItems.Count);
            content.posts.Add(new BuySellPost
            {
                postID = postID,
                condition = ItemConditions[UnityEngine.Random.Range(0, ItemConditions.Length)],
                price = UnityEngine.Random.Range(itemData[postID].minValue, itemData[postID].maxValue)

            });
        }
    }
}

[Serializable]
public class BuySellContent
{
    public List<BuySellPost> posts = new();
}