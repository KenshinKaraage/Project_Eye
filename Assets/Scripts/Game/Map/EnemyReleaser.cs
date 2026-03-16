using UnityEngine;

public class EnemyReleaser : MonoBehaviour
{
    [SerializeField] private string flagName;
    [SerializeField] private GameObject lightOb;

    [SerializeField] private EnemyState enemyState;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyState.ChangeState(EnemyState.State.NULL);
        lightOb.SetActive(false);
        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        playerItem.AddFlagAction(OnFlagChanged);
    }

    private void OnFlagChanged(PlayerItem.Flag flag)
    {
        if (flag.flagName != flagName || !flag.isOn) return;
        lightOb.SetActive(true);
        enemyState.ChangeState(EnemyState.State.STROLL);
    }
}
