using UnityEngine;
using DG.Tweening;

public class ItemListWindow : MonoBehaviour
{
    [SerializeField] private RectTransform itemContentsParent;
    private ItemContent[] itemContents;

    private void Start()
    {
        itemContents = itemContentsParent.GetComponentsInChildren<ItemContent>();

        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        playerItem.AddItemsChangeAction(OnItemsChanged);
    }

    private void OnItemsChanged(ItemData[] items)
    {
        for (int i = 0; i < itemContents.Length; i++)
        {
            if (i < items.Length)
            {
                itemContents[i].gameObject.SetActive(true);
                itemContents[i].Set(items[i].sprite);
            }
            else
            {
                itemContents[i].gameObject.SetActive(false);
            }
        }
    }
}
