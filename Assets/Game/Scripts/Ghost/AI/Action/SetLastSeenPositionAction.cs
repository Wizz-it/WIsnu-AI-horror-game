using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Last Seen Position", story: "Set [LastSeenPosition] from [AI]", category: "Action", id: "86b8d9dd35ec13ac4e6c55a7284911df")]
public partial class SetLastSeenPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> LastSeenPosition;
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null || AI.Value.SightPerception == null)
        {
            return Status.Failure;
        }

        if (AI.Value.SightPerception.CanSeeTarget == false)
        {
            return Status.Failure;
        }
        LastSeenPosition.Value = AI.Value.SightPerception.LastSeenPosition;
        
        return Status.Success;
}

    protected override void OnEnd()
    {
    }
}

