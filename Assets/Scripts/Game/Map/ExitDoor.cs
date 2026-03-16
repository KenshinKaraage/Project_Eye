using UnityEngine;
using DG.Tweening;

public class ExitDoor : ItemTrigger
{
    [SerializeField] private ItemData requiredItem;
    [SerializeField] private string openFlagName;

    [SerializeField] private Transform parent;
    private bool isOpened;

    public override string GetItemName => "出口";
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
            if (!playerItem.HasItem(requiredItem))
            {
                lookWindow.ShowMissText("鍵がかかっている！");
                return;
            }
        }

        Open();
        if (!string.IsNullOrEmpty(openFlagName))
        {
            playerItem.SetFlag(openFlagName);
        }
    }

    private void Open()
    {
        parent.DORotate(Vector3.up * (-90 + defaultRotation), 0.5f);
        isOpened = true;
        AudioManager.I.PlaySE("ドア");
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        gameManager.Clear();
    }
}
