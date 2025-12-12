using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleFeature : FeatureHandler
{
    public Transform wall;
    public override void SetGridPosition(float stepAngle)
    {
        base.SetGridPosition(stepAngle);
        transform.localEulerAngles = rayIndex * stepAngle * Vector3.forward;
    }
    public void SetScale(float scaleF)
    {
        wall.transform.localScale = Vector3.one * scaleF;
    }
}
