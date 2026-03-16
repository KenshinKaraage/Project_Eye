using UnityEngine;

public class EyeWall : ItemTrigger
{
    public override string GetItemName => itemName;

    public override ItemType GetItemType => ItemType.EYEWALL;

    private bool active;
    public override bool isActive => active;

    [SerializeField] private string itemName = "良さげな柱";
    [SerializeField] private ItemData itemData;
    [SerializeField] private string flagName;

    [SerializeField] private Transform eyeTransform;

    private Eyesee currentEyesee;
    private bool isEyeSet = false;
    public bool IsEyeSet => isEyeSet;

    private void Start()
    {
        if (string.IsNullOrEmpty(flagName))
        {
            active = true;
        }
        else
        {
            active = false;
            PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
            playerItem.AddFlagAction(OnFlagChange);

        }

        void OnFlagChange(PlayerItem.Flag flag)
        {
            if (flag.flagName == flagName && flag.isOn)
            {
                active = true;
            }
        }
    }

    public override void SearchAction()
    {
        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        LookWindow lookWindow = FindAnyObjectByType<LookWindow>();

        if (isEyeSet)
        {
            playerItem.AddItem(itemData);
            isEyeSet = false;

            currentEyesee.Set(false);
            GameObject eyeOb = currentEyesee.gameObject;
            eyeOb.SetActive(false);

            AudioManager.I.PlaySE("目剥がす");
        }
        else
        {
            if (!playerItem.HasItem(itemData))
            {
                lookWindow.ShowMissText("eyeseeを持っていない！");
            }
            else
            {
                Eyesee eyesee = FindAnyObjectByType<Eyesee>(FindObjectsInactive.Include);
                if (eyesee != null)
                {
                    isEyeSet = true;
                    currentEyesee = eyesee;
                    currentEyesee.Set(true);

                    GameObject eyeOb = currentEyesee.gameObject;
                    eyeOb.SetActive(true);
                    eyeOb.transform.SetParent(eyeTransform);
                    eyeOb.transform.position = eyeTransform.position;
                    eyeOb.transform.rotation = eyeTransform.rotation;

                    playerItem.RemoveItem(itemData);

                    AudioManager.I.PlaySE("目設置");
                }
            }
        }
    }
}
