using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PatrolStateAction", story: "Makes npc [patrol] towards waypoints", category: "Action", id: "225ded6bf3084876e0ab440d1f9b9b3e")]
public partial class PatrolStateAction : Action
{
    [SerializeReference] public BlackboardVariable<PatrolState> Patrol;
    [SerializeReference] public BlackboardVariable<PatrolState> CurrentState;
    [SerializeReference] public BlackboardVariable<int> CurrentWaypoint;
    [SerializeReference] public BlackboardVariable<GameObject> WaypointContainer;
    private NavMeshAgent agent;
    private Animator animator;
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    //waypoints lists
    private Transform[] points;

    protected override Status OnStart()
    {
        agent = GameObject.GetComponent<NavMeshAgent>();
        animator = GameObject.GetComponent<Animator>();

        GameObject container = WaypointContainer.Value;

        points = container.GetComponentsInChildren<Transform>();

        if (points.Length > 1)
        {
            agent.SetDestination(
                points[CurrentWaypoint.Value + 1].position);
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        animator.SetFloat(SpeedHash, agent.velocity.magnitude);

        if (!agent.pathPending &&
            agent.remainingDistance < 1f)
        {
            CurrentWaypoint.Value++;

            if (CurrentWaypoint.Value >= points.Length - 1)
            {
                CurrentWaypoint.Value = 0;

                CurrentState.Value =
                    PatrolState.Wait;
            }
            else
            {
                agent.SetDestination(
                    points[CurrentWaypoint.Value + 1].position);
            }
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

