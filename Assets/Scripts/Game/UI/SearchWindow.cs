using UnityEngine;

public class SearchWindow : MonoBehaviour
{
    [SerializeField] private GameObject nextOb;
    private KeyAndAction nextKey;
    [SerializeField] private GameObject backOb;
    private KeyAndAction backKey;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        nextKey = nextOb.GetComponent<KeyAndAction>();
        backKey = backOb.GetComponent<KeyAndAction>();
    }

    public void Show()
    {
        canvasGroup.alpha = 1;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
    }

    public void ShowKey(string backStr, string nextStr)
    {
        backKey.Set(backStr);
        nextKey.Set(nextStr);

        backOb.SetActive(!string.IsNullOrEmpty(backStr));
        nextOb.SetActive(!string.IsNullOrEmpty(nextStr));
    }
}
