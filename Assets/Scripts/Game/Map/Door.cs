using UnityEngine;
using DG.Tweening;

public class Door : ItemTrigger
{
    [SerializeField] private string doorName = "ドア";

    [SerializeField] private ItemData requiredItem;
    [SerializeField] private string openFlagName;

    [SerializeField] private Transform parent;
    private bool isOpened;

    public override string GetItemName => doorName;
    public override ItemType GetItemType => ItemType.DOOR;
    public override bool isActive => !isOpened;

    private float defaultRotation;

    private void Start()
    {
        defaultRotation = parent.eulerAngles.y;
    }

    public override void SearchAction()
    {
        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        LookWindow lookWindow = FindAnyObjectByType<LookWindow>();
        if (playerItem != null && requiredItem != null)
        {
            if (!playerItem.HasItem(requiredItem) && !playerItem.GetFlag(openFlagName))
            {
                lookWindow.ShowMissText("鍵がかかっている！");
                return;
            }
        }

        Open();
        if (!string.IsNullOrEmpty(openFlagName))
        {
            playerItem.SetFlag(openFlagName);
            if (requiredItem != null)
            {
                playerItem.RemoveItem(requiredItem);
            }
        }
    }

    private void Open()
    {
        parent.DORotate(Vector3.up * (-90 + defaultRotation), 0.5f);
        isOpened = true;
        AudioManager.I.PlaySE("ドア");
    }
}
