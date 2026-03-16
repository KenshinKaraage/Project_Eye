using UnityEngine;
using static ItemTrigger;

public class Item : ItemTrigger
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private string flagName;

    public override string GetItemName => itemData.itemName;
    public override ItemType GetItemType => ItemType.GET;
    public override bool isActive => true;
    
    [SerializeField] private GameObject parentOb;

    public override void SearchAction()
    {
        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        if (playerItem != null)
        {
            playerItem.AddItem(itemData);
            AudioManager.I.PlaySE("アイテム入手");
            if (!string.IsNullOrEmpty(flagName))
            {
                playerItem.SetFlag(flagName);
            }

            parentOb.SetActive(false);
        }
    }
}
