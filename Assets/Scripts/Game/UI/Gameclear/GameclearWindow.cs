using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameclearWindow : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private CanvasGroup textsCanvasGroup;
    [SerializeField] private CanvasGroup keyCanvasGroup;

    private bool isKeyActive;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isKeyActive = false;
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        gameManager.AddClearAction(OnGameclear);

        canvasGroup.alpha = 0;
        textsCanvasGroup.alpha = 0;
        keyCanvasGroup.alpha = 0;
    }

    private void OnGameclear()
    {
        Sequence sequence = DOTween.Sequence()
                                   .Join(canvasGroup.DOFade(1f, 2.0f))
                                   .Append(textsCanvasGroup.DOFade(1f, 0.15f))
                                   .AppendInterval(0.75f)
                                   .Append(keyCanvasGroup.DOFade(1f, 0.15f))
                                   .AppendCallback(() => { isKeyActive = true; });
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (!isKeyActive) return;
        if (context.phase != InputActionPhase.Started) return;

        SceneLoader sceneLoader = FindAnyObjectByType<SceneLoader>();
        sceneLoader.LoadMainScene();
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (!isKeyActive) return;
        if (context.phase != InputActionPhase.Started) return;

        SceneLoader sceneLoader = FindAnyObjectByType<SceneLoader>();
        sceneLoader.LoadTitleScene();
    }
}
