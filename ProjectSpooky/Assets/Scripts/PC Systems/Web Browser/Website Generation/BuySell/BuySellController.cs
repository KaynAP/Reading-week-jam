using System.Collections.Generic;
using UnityEngine;

public class BuySellController:MonoBehaviour
{
    private BuySellGenerator generator;
    public BuySellContent content;
    [Header("Databases")]
    [SerializeField] private BuySellItemSO items;

    [Header("Setup")]
    [SerializeField] private BuySellPostContainer postContainer;
    [SerializeField] private Transform postParent;

    private Dictionary<int, BuySellItemData> itemData;

    [Header("Event")]
    [SerializeField] private VoidEventChannelSO OnSiteLoaded;

    private void Awake()
    {
        itemData = items.GetDictionary();
        StartGeneration();

    }

    private void StartGeneration()
    {
        generator = new BuySellGenerator();
        generator.Initialize(items);
        generator.GenerateWebsite();
        content = generator.content;
        LoadPosts();
    }

    private void LoadPosts()
    {
        foreach(var post in content.posts)
        {
            string itemName = itemData[post.postID].itemName;
            int price = post.price;
            ItemCondition condition = post.condition;
            Sprite itemImage = itemData[post.postID].image;

            Instantiate(postContainer, postParent).InitializePost(itemName, condition, price, itemImage);
        }
        OnSiteLoaded.RaiseEvent();
    }
}
