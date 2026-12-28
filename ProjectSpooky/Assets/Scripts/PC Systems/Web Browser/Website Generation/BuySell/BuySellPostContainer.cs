using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuySellPostContainer:MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text itemDescription;
    [SerializeField] private TMP_Text itemCost;
    [SerializeField] private Image itemImage;
    public void InitializePost(string itemName_, ItemCondition condition_, int itemCost_, Sprite itemImage_)
    {
        itemName.text = itemName_;
        itemDescription.text = "sample description";
        itemCost.text = itemCost_.ToString();
        itemImage.sprite = itemImage_;
    }
}
