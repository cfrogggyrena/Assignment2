using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitStateAction", story: "Makes npc wait for 5 seconds", category: "Action", id: "dc963732ada1b9bac56fd801713f69f6")]
public partial class WaitStateAction : Action
{
    private BehaviorGraphAgent behaviorGraphAgent;

    private BlackboardVariable<PatrolState> state;
    private BlackboardVariable<GameObject> npc;

    private Animator animator;

    private float timer;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    protected override Status OnStart()
    {
        behaviorGraphAgent =
            GameObject.GetComponent<BehaviorGraphAgent>();

        behaviorGraphAgent.BlackboardReference
            .GetVariable<PatrolState>("Patrol", out state);

        behaviorGraphAgent.BlackboardReference
            .GetVariable<GameObject>("NPC", out npc);

        if (npc != null && npc.Value != null)
        {
            animator =
                npc.Value.GetComponent<Animator>();

            if (animator != null)
            {
                // Set the speed parameter to 0 to stop the walking animation
                animator.SetFloat(SpeedHash, 0f);
            }
        }

        timer = 5f;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            state.Value = PatrolState.Patrol;

            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

