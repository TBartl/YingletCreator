using UnityEngine;

internal sealed class PoseGizmoDragLogic_Vertical : MonoBehaviour, IPoseGizmoDragLogic
{
	public Plane GetDragPlane() => new Plane(-Camera.main.transform.forward, this.transform.position);

	public void UpdateTransform(Transform target, Vector3 initialMousePos, Vector3 currentMousePos, Vector3 initialTargetPos, Quaternion initialTargetRot, Vector3 initialGizmoPos)
	{
		float verticalOffset = currentMousePos.y - initialMousePos.y;

		target.transform.position = initialTargetPos + Vector3.up * verticalOffset;
	}
}
