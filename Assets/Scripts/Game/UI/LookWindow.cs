using UnityEngine;
using TMPro;

public class LookWindow : MonoBehaviour
{
    [SerializeField] private TMP_Text itemText;
    [SerializeField] private TMP_Text missText;

    [SerializeField] private KeyAndAction key;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        PlayerSearchSensor playerSearchSensor = FindAnyObjectByType<PlayerSearchSensor>();
        if (playerSearchSensor != null)
        {
            playerSearchSensor.AddSensorAction(Show);
            playerSearchSensor.AddNonSensorAction(Hide);
        }
    }

    public void Show(ItemTrigger item)
    {
        itemText.text = item.GetItemName;
        missText.text = "";
        switch (item.GetItemType)
        {
            case ItemTrigger.ItemType.GET:
                key.Set("入手");
                break;
            case ItemTrigger.ItemType.INVESTIGATE:
                key.Set("調べる");
                break;
            case ItemTrigger.ItemType.DOOR:
                key.Set("開ける");
                break;
            case ItemTrigger.ItemType.HEADGEAR:
                key.Set("装着する");
                break;
            case ItemTrigger.ItemType.EYEWALL:
                EyeWall eyeWall = item.GetComponent<EyeWall>();
                if (eyeWall != null)
                {
                    if (eyeWall.IsEyeSet)
                    {
                        key.Set("目を取り外す");
                    }
                    else
                    {
                        key.Set("目を設置する");
                    }
                }
                break;
            default:
                break;
        }
        canvasGroup.alpha = 1;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
    }

    public void ShowMissText(string message)
    {
        missText.text = message;
    }
}
