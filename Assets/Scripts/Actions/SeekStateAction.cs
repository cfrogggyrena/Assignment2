using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SeekStateAction", story: "will sek for oirgin point if [npc] wander too far", category: "Action", id: "a04551a698fbdc50f66052748846a847")]
public partial class SeekStateAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Npc;

    private BehaviorGraphAgent behaviorGraphAgent;

    private BlackboardVariable<GameObject> origin;
    private BlackboardVariable<WanderState> state;

    private NavMeshAgent agent;
    private Animator animator;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private bool destinationChosen = false;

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

        agent = Npc.Value.GetComponent<NavMeshAgent>();

        animator = Npc.Value.GetComponent<Animator>();

        Vector3 randomPoint = origin.Value.transform.position + UnityEngine.Random.insideUnitSphere * 10f;

        randomPoint.y = Npc.Value.transform.position.y;

        agent.SetDestination(randomPoint); // set the destination to the random point (hopefully)

        destinationChosen = true;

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

        if (destinationChosen &&
            !agent.pathPending &&
            agent.remainingDistance < 1f)
        {
            state.Value = WanderState.Wander;

            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

