using UnityEngine;
using UnityEngine.AI;
using System.Linq;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private EnemyState state;
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private NavMeshAgent agent;

    [SerializeField]
    private Transform strollTargetPositionsParent;
    private EnemyMovePoint[] strollTargetPositions;

    public EnemyState.State currentState = EnemyState.State.STROLL;

    private Vector3 targetPosition;

    private float distance = 0.1f;

    private bool isActive;

    private void Start()
    {
        animator.SetBool("IsWalking", true);
        state.AddStateChangeAction(OnStateChange);

        strollTargetPositions = strollTargetPositionsParent.GetComponentsInChildren<EnemyMovePoint>();
        SetTargetPosition();
        Debug.Log(targetPosition);

        isActive = true;
    }



    private void Update()
    {
        switch (currentState)
        {
            case EnemyState.State.STROLL:
                agent.speed = 5;
                agent.SetDestination(targetPosition);
                Debug.Log("stroll: " + targetPosition);
                if (Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(targetPosition.x, targetPosition.z)) <= distance)
                {
                    SetTargetPosition();
                }
                break;
            case EnemyState.State.CHASE:
                agent.speed = 6;
                agent.SetDestination(targetPosition);
                Debug.Log("chase: " + targetPosition);
                Debug.DrawRay(transform.position, (targetPosition - transform.position), Color.blue);
                if (Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(targetPosition.x, targetPosition.z)) <= distance)
                {
                    Debug.Log("到着");
                    state.ChangeState(EnemyState.State.STROLL);
                    SetTargetPositionNear();
                }
                break;
            case EnemyState.State.NULL:
                agent.speed = 0;
                break;
            default:
                break;
        }
    }

    private void SetTargetPosition()
    {
        targetPosition = strollTargetPositions.Where(x => x.transform.position != targetPosition && x.IsOpen()).OrderBy(x => UnityEngine.Random.Range(0f, 1f)).First().transform.position;

    }
    private void SetTargetPositionNear()
    {
        targetPosition = strollTargetPositions.Where(x => x.transform.position != targetPosition && x.IsOpen()).OrderBy(x => Vector3.Distance(transform.position, x.transform.position)).First().transform.position;
    }

    private void OnStateChange(EnemyState.State state)
    {
        currentState = state;
    }

    public void SetTargetPosition(Vector3 pos)
    {
        targetPosition = new Vector3(pos.x, transform.position.y, pos.z);
    }
}
