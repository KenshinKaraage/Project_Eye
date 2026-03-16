using UnityEngine;
using Title;
using Unity.VisualScripting.Antlr3.Runtime;

public class PauseWindow : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private ButtonStateContext systemButtonContext;
    [SerializeField] private ButtonStateContext closeButtonContext;
    [SerializeField] private ButtonStateContext startButtonContext;

    private void Awake()
    {
        TitleManager titleManager = FindAnyObjectByType<TitleManager>();
        if (titleManager != null)
        {
            titleManager.AddModeChangeAction(OnModeChange);
        }
    }

    private void OnModeChange(TitleManager.Mode mode)
    {
        switch (mode)
        {
            case TitleManager.Mode.NONE:
                Hide();
                break;
            case TitleManager.Mode.PAUSE:
                Show();
                break;
            case TitleManager.Mode.START:
                startButtonContext.SetChangable(false);
                break;
            default:
                break;
        }
    }

    public void Show()
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1;
        closeButtonContext.ResetState();
    }

    public void Hide()
    {
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0;
        if (systemButtonContext != null)
        {
            systemButtonContext.ResetState();
        }
    }
}
