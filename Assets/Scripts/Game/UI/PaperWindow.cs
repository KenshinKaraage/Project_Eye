using UnityEngine;
using TMPro;

public class PaperWindow : MonoBehaviour
{
    [SerializeField] private TMP_Text paperText;
    [SerializeField] private CanvasGroup canvasGroup;

    public void Show(string sentence)
    {
        paperText.text = sentence;
        canvasGroup.alpha = 1;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
    }
}
