using UnityEngine;
using TMPro;

public class KeyAndAction : MonoBehaviour
{
    [SerializeField] private TMP_Text actionText;

    public void Set(string str)
    {
        actionText.text = str;
    }
}
