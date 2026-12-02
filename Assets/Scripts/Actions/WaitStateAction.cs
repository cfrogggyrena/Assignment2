using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitStateAction", story: "Makes npc wait for 5 seconds", category: "Action", id: "dc963732ada1b9bac56fd801713f69f6")]
public partial class WaitStateAction : Action
{
    private float timer;
    public BlackboardVariable<PatrolState> stateVar;
    BehaviorGraphAgent behaviorGraphAgent;

    protected override Status OnStart()
    {
        behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        timer = 5f;
        behaviorGraphAgent.BlackboardReference.GetVariable<PatrolState>("Current State", out stateVar);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            stateVar.Value = PatrolState.Patrol;
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

