using UnityEngine;
using UnityEngine.AI;

namespace InTheCage.ActionPrototype.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private EnemyStateMachine stateMachine;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private Transform target;
        [SerializeField] private float chaseDistance = 8f;
        [SerializeField] private float attackDistance = 2f;

        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        private void Reset()
        {
            stateMachine = GetComponent<EnemyStateMachine>();
            health = GetComponent<EnemyHealth>();
        }

        private void Update()
        {
            if (_agent == null || stateMachine == null || health == null || !health.IsAlive)
            {
                return;
            }

            if (target == null)
            {
                stateMachine.SetState(EnemyStateType.Idle);
                _agent.isStopped = true;
                return;
            }

            float distance = Vector3.Distance(transform.position, target.position);

            if (distance <= attackDistance)
            {
                stateMachine.SetState(EnemyStateType.Attack);
                _agent.isStopped = true;
                FaceTarget();
                return;
            }

            if (distance <= chaseDistance)
            {
                stateMachine.SetState(EnemyStateType.Chase);
                _agent.isStopped = false;
                _agent.SetDestination(target.position);
                FaceTarget();
                return;
            }

            stateMachine.SetState(EnemyStateType.Idle);
            _agent.isStopped = true;
        }

        public void SetTarget(Transform targetTransform)
        {
            target = targetTransform;
        }

        private void FaceTarget()
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.001f)
            {
                return;
            }

            Quaternion rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 10f);
        }
    }
}

