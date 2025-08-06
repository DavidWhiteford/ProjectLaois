using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCheckpointController : MonoBehaviour
{
    Vector3 checkpointPos;

    public void SetCurrentCheckpointTransform(Vector3 t_checkpointPos)
    {
        checkpointPos = t_checkpointPos;
    }

    public Vector3 GetCurrentCheckpointTransform()
    {
        return checkpointPos;
    }

    public void SetPlayerTransformToCheckpointTransform()
    {
        transform.position = checkpointPos;
    }
}
