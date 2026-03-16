using UnityEngine;

public class EnemyMovePoint : MonoBehaviour
{
    [SerializeField] private string flagName;

    public bool IsOpen()
    {
        if (string.IsNullOrEmpty(flagName)) return true;

        PlayerItem playerItem = FindAnyObjectByType<PlayerItem>();
        if (playerItem == null) return false;

        return playerItem.GetFlag(flagName);
    }
}
