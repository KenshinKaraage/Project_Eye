using UnityEngine;
using UnityEngine.UI;

public class ItemContent : MonoBehaviour
{
    [SerializeField] private Image image;

    public void Set(Sprite sprite)
    {
        image.sprite = sprite;
    }
}
