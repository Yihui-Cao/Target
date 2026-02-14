using UnityEngine;

public static class MyUtility
{
    
    /* Example / Use Case / Copy & Paste:
    
    Vector3 StartingPosition, TargetPosition;
    Quaternion StartingRotation, TargetRotation;
    void Start()
    {
        StartingPosition = transform.position;
        StartingRotation = transform.rotation;
        TargetPosition = transform.position;
        TargetRotation = transform.rotation;
    }
    void Update()
    {
        MyUtility.Interpolate_Graphic(Graphic, StartingPosition, TargetPosition, StartingRotation, TargetRotation);
    }
    public override void FixedUpdate()
    {
        StartingPosition = TargetPosition;
        StartingRotation = TargetRotation;
        TargetPosition = transform.position;
        TargetRotation = transform.rotation;
    }

    */
    public static void Interpolate_Graphic(Transform Graphic, Vector3 StartingPosition,
         Vector3 TargetPosition, Quaternion StartingRotation, Quaternion TargetRotation)
    {
        float interpolationFactor = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
        Graphic.SetPositionAndRotation(
            Vector3.Lerp(StartingPosition, TargetPosition, interpolationFactor),
                Quaternion.Slerp(StartingRotation, TargetRotation, interpolationFactor));
    }
    public static void Interpolate_Graphic(Transform Graphic, Vector3 StartingPosition,
         Vector3 TargetPosition, Quaternion StartingRotation, Quaternion TargetRotation, float Speed_Factor)
    {
        float interpolationFactor = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
        Graphic.SetPositionAndRotation(
            Vector3.Lerp(StartingPosition, TargetPosition, interpolationFactor * Speed_Factor),
                Quaternion.Slerp(StartingRotation, TargetRotation, interpolationFactor * Speed_Factor));
    }
    public static void Interpolate_Graphic(Transform Graphic, Vector3 StartingPosition,
         Vector3 TargetPosition)
    {
        float interpolationFactor = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
        Graphic.position = Vector3.Lerp(StartingPosition, TargetPosition, interpolationFactor);
    }
}
