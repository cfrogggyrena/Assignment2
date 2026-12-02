using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WanderStateAction", story: "wanders around the game world", category: "Action", id: "4e5dada12f9c2fb4dd2c4fc7751fdbe7")]
public partial class WanderStateAction : Action
{

    private BehaviorGraphAgent behaviorGraphAgent;

    private BlackboardVariable<GameObject> Npc;
    private BlackboardVariable<GameObject> origin;
    private BlackboardVariable<WanderState> state;
    private BlackboardVariable<Vector3> target;

    private NavMeshAgent agent;
    private Animator animator;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    protected override Status OnStart()
    {
        behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        behaviorGraphAgent.BlackboardReference
            .GetVariable<GameObject>("NPC", out Npc);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<GameObject>("Origin", out origin);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<WanderState>("State", out state);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<Vector3>("Target", out target);

        agent =
            Npc.Value.GetComponent<NavMeshAgent>();

        animator =
            Npc.Value.GetComponent<Animator>();

        PickNewRandomDestination();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (animator != null)
        {
            animator.SetFloat(
                SpeedHash,
                agent.velocity.magnitude);
        }

        if (!agent.pathPending &&
            agent.remainingDistance < 1f)
        {
            PickNewRandomDestination();
        }

        float distance =
            Vector3.Distance(
                Npc.Value.transform.position,
                origin.Value.transform.position);

        if (distance > 20f)
        {
            state.Value = WanderState.Seek;

            return Status.Success;
        }

        return Status.Running;
    }

    private void PickNewRandomDestination()
    {
        Vector3 point =
            origin.Value.transform.position +
            UnityEngine.Random.insideUnitSphere * 8f;

        point.y = Npc.Value.transform.position.y;

        agent.SetDestination(point);
    }

    protected override void OnEnd()
    {
    }

    protected virtual void OnDrawGizmos()
{
    Gizmos.color = Color.green;

    Gizmos.DrawWireSphere(
        Vector3.zero,
        20f);
}
}

