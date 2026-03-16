using UnityEngine;

public class PlayerHeadgear : MonoBehaviour
{
    [SerializeField] private GameObject headgearOb;
    [SerializeField] private PlayerItem playerItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        headgearOb.SetActive(false);

        playerItem.AddFlagAction(OnFlagChange);
    }

    private void OnFlagChange(PlayerItem.Flag flag)
    {
        if (flag.flagName == "Headgear" && flag.isOn)
        {
            headgearOb.SetActive(true);
        }
    }
}
