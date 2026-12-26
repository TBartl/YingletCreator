using UnityEngine;

internal interface IPoseGizmoDragLogic
{
	void UpdateTransform(Transform target, Vector3 initialMousePos, Vector3 currentMousePos, Vector3 initialTargetPos, Quaternion initialTargetRot, Vector3 initialGizmoPos);
	Plane GetDragPlane();
}

internal sealed class PoseGizmoDragLogic_Translate : MonoBehaviour, IPoseGizmoDragLogic
{
	public Plane GetDragPlane() => new Plane(Vector3.up, this.transform.position);

	public void UpdateTransform(Transform target, Vector3 initialMousePos, Vector3 currentMousePos, Vector3 initialTargetPos, Quaternion initialTargetRot, Vector3 initialGizmoPos)
	{
		Vector3 offset = currentMousePos - initialMousePos;
		offset.y = 0f;

		target.transform.position = initialTargetPos + offset;
	}
}
