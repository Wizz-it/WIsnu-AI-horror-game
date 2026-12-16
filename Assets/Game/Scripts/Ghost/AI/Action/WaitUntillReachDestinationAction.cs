using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait Untill Reach Destination", story: "[AI] wait untill reach destination", category: "Action", id: "d40a0ffe36b2b51073f2062c1c699423")]
public partial class WaitUntillReachDestinationAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null)
        {
            return Status.Failure;
        }

        UnityEngine.AI.NavMeshAgent agent = AI.Value.NavMeshAgent;

        if (agent == null)
        {
            return Status.Failure;
        }

        if (agent.pathPending == true)
        {
            return Status.Running;
        }

        if (agent.remainingDistance > agent.stoppingDistance + 0.5)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

