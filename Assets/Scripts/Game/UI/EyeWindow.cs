using UnityEngine;

public class EyeWindow : MonoBehaviour
{
    [SerializeField] private CanvasGroup imageCanvasGroup;

    private void Start()
    {
        Eyesee eyesee = FindAnyObjectByType<Eyesee>(FindObjectsInactive.Include);
        if (eyesee != null)
        {
            eyesee.AddSetAction(OnEyeseeSet);
        }
    }

    private void OnEyeseeSet(bool isSet)
    {
        imageCanvasGroup.alpha = isSet ? 1 : 0;
    }
}
