using UnityEngine;

public class Headgear : ItemTrigger
{
    public override string GetItemName => "ヘッドギア";
    public override ItemType GetItemType => ItemType.HEADGEAR;
    public override bool isActive => true;

    [SerializeField] private GameObject parentOb;

    public override void SearchAction()
    {
        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        if (playerItem != null)
        {
            playerItem.SetFlag("Headgear");
            AudioManager.I.PlaySE("ヘッドギア装着");
            parentOb.SetActive(false);
        }
    }
}
