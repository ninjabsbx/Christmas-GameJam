using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(NPCBehaviour))]
public class NpcFOV : Editor
{
    private void OnSceneGUI()
    {
        NPCBehaviour fov = (NPCBehaviour)target;
        Handles.color = Color.white;
        Handles.DrawWireArc(fov.transform.position, Vector3.up, Vector3.forward, 360, fov.radius);

        Vector3 ViewAngle01 = DirectionFromAngle(fov.transform.eulerAngles.y, -fov.angle / 2);
        Vector3 ViewAngle02 = DirectionFromAngle(fov.transform.eulerAngles.y, fov.angle / 2);

        Handles.color = Color.yellow;
        Handles.DrawLine (fov.transform.position, fov.transform.position + ViewAngle01 * fov.radius);
        Handles.DrawLine(fov.transform.position, fov.transform.position + ViewAngle02 * fov.radius);

        if (fov.canSeePlayer)
        {
            Handles.color = Color.red;
            Handles.DrawLine(fov.transform.position, fov.playerRef.transform.position);
        }
    }
    private Vector3 DirectionFromAngle(float eulerY, float angleindegrees)
    {
        angleindegrees += eulerY;

        return new Vector3(Mathf.Sin(angleindegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleindegrees * Mathf.Deg2Rad));
    }
}
