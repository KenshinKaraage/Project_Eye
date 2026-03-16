using UnityEngine;
using System.Linq;

public class EnemySearchTrigger : MonoBehaviour
{
    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private EnemyState state;

    private GameObject currentPlayerOb;
    public bool lookingPlayer { get; private set; }

    [SerializeField] private LayerMask layerMask;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag != "Player") return;
        if (state.currentState == EnemyState.State.NULL) return;

        RaycastHit[] raycastHits =
            Physics.RaycastAll(transform.position,
            (other.gameObject.transform.position - transform.position).normalized,
            (other.gameObject.transform.position - transform.position).magnitude,
            layerMask);

        if (raycastHits.Count() == 0) return;
        RaycastHit firstHit = raycastHits.OrderBy(x => Vector2.Distance(transform.position, x.transform.position)).First();
        if (firstHit.collider.gameObject != other.gameObject) return;

        Debug.DrawRay(transform.position, (other.gameObject.transform.position - transform.position).normalized, Color.red, (other.gameObject.transform.position - transform.position).magnitude);
        if (other.gameObject == currentPlayerOb)
        {
            enemyMovement.SetTargetPosition(other.gameObject.transform.position);
        }
        else
        {
            currentPlayerOb = other.gameObject;
            lookingPlayer = true;
            if (state.currentState == EnemyState.State.STROLL)
            {
                state.ChangeState(EnemyState.State.CHASE);
            }
            enemyMovement.SetTargetPosition(other.gameObject.transform.position);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject != currentPlayerOb) return;

        currentPlayerOb = null;
        lookingPlayer = false;
    }
}
