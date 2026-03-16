using UnityEngine;

public class EnemyFootSound : MonoBehaviour
{
    [SerializeField] private AudioSource footSoundSource;
    [SerializeField] private AudioSource nearSoundSource;

    [SerializeField] private EnemyState state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        footSoundSource.Play();
        nearSoundSource.Play();
        state.AddStateChangeAction(OnStateChange);
    }

    private void OnStateChange(EnemyState.State state)
    {
        switch (state)
        {
            case EnemyState.State.STROLL:
                footSoundSource.pitch = 1;
                footSoundSource.volume = 0.5f;
                nearSoundSource.volume = 0f;
                break;
            case EnemyState.State.CHASE:
                footSoundSource.pitch = 1.25f;
                footSoundSource.volume = 1f;
                nearSoundSource.volume = 1f;
                break;
            case EnemyState.State.NULL:
                footSoundSource.volume = 0f;
                nearSoundSource.volume = 0f;
                break;
            default:
                break;
        }
    }
}
