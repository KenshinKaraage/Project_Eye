using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;

public class GameoverWindow : MonoBehaviour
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
        gameManager.AddGameOver(OnGameover);

        canvasGroup.alpha = 0;
        textsCanvasGroup.alpha = 0;
        keyCanvasGroup.alpha = 0;
    }

    private void OnGameover()
    {
        Sequence sequence = DOTween.Sequence()
                                   .AppendCallback(() => { AudioManager.I.PlaySE("ゲームオーバー"); })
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

        StartCoroutine(enumerator());
        IEnumerator enumerator()
        {
            AudioManager.I.PlaySE("スタート");
            yield return new WaitForSeconds(1.0f);
            SceneLoader sceneLoader = FindAnyObjectByType<SceneLoader>();
            sceneLoader.LoadMainScene();
        }
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (!isKeyActive) return;
        if (context.phase != InputActionPhase.Started) return;

        StartCoroutine(enumerator());
        IEnumerator enumerator()
        {
            AudioManager.I.PlaySE("キャンセル");
            yield return new WaitForSeconds(1.0f);
            SceneLoader sceneLoader = FindAnyObjectByType<SceneLoader>();
            sceneLoader.LoadTitleScene();
        }
    }
}
