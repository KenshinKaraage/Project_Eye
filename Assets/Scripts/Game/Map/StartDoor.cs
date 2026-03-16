using UnityEngine;
using DG.Tweening;

public class StartDoor : ItemTrigger
{
    [SerializeField] private ItemData requiredItem;
    [SerializeField] private Transform parent;
    private bool isOpened;

    public override string GetItemName => "ドア";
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
        if (playerItem != null)
        {
            if (!playerItem.GetFlag("Headgear"))
            {
                lookWindow.ShowMissText("ヘッドギアをはめていない！");
                return;
            }
            if (!playerItem.HasItem(requiredItem))
            {
                lookWindow.ShowMissText("Eyeseeを持っていない！");
                return;
            }
        }

        Open();
        playerItem.SetFlag("オープン");
    }

    private void Open()
    {
        parent.DORotate(Vector3.up * (90 + defaultRotation), 0.5f);
        isOpened = true;
        AudioManager.I.PlaySE("ドア");
    }
}
