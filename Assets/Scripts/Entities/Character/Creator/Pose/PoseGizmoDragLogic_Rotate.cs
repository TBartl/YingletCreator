using UnityEngine;

/// <summary>
/// Rotates the target around this gizmo's position and up axis
/// </summary>
internal sealed class PoseGizmoDragLogic_Rotate : MonoBehaviour, IPoseGizmoDragLogic
{
	private Quaternion _restingRotation;

	private void Awake()
	{
		_restingRotation = this.transform.localRotation;
	}

	public Plane GetDragPlane() => new Plane(this.transform.up, this.transform.position);

	public void UpdateTransform(Transform target, Vector3 initialMousePos, Vector3 currentMousePos, Vector3 initialTargetPos, Quaternion initialTargetRot, Vector3 initialGizmoPos)
	{
		Vector3 axis = this.transform.up;
		float angle = Vector3.SignedAngle(initialMousePos - initialGizmoPos, currentMousePos - initialGizmoPos, axis);
		Quaternion rotation = Quaternion.AngleAxis(angle, axis);

		target.SetPositionAndRotation(initialGizmoPos + rotation * (initialTargetPos - initialGizmoPos), rotation * initialTargetRot);
		this.transform.localRotation = _restingRotation * Quaternion.AngleAxis(angle, Vector3.up);
	}
}
