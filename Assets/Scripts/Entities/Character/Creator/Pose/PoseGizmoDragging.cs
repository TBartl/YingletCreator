using Reactivity;
using System;
using System.Collections;
using UnityEngine;

public interface IPoseGizmo
{
	bool Dragging { get; }
}

public class PoseGizmoDragging : MonoBehaviour, IPoseGizmo
{
	IColliderHoverManager _hoverManager;
	private IPoseData _poseData;
	private IColliderHoverable _colliderHoverable;
	private IPoseGizmoDragLogic _dragLogic;
	private IDragSfx _dragSfx;
	private Quaternion _restingRotation;
	private Coroutine _activeDrag;
	private IDisposable _hoverDisable;
	Observable<bool> _dragging = new();

	public bool Dragging => _dragging.Val;

	private void Awake()
	{
		_hoverManager = Singletons.GetSingleton<IColliderHoverManager>();
		_poseData = this.GetComponentInParent<IPoseData>();
		_colliderHoverable = this.GetComponent<IColliderHoverable>();
		_dragLogic = this.GetComponent<IPoseGizmoDragLogic>();
		_dragSfx = this.GetComponent<IDragSfx>(); // should probably have another layer of separation via event instead but w/e
		_restingRotation = this.transform.localRotation;
	}
	void Update()
	{
		if (!Input.GetMouseButtonDown(0)) return;

		if (_activeDrag != null) return;

		if (_hoverManager.CurrentlyHovered != _colliderHoverable) return;

		var target = _poseData.CurrentlyEditing.GameObject.transform;
		if (!TryGetMousePositionOnDragPlane(out Vector3 initialMousePos)) return;

		_activeDrag = StartCoroutine(Drag(target, initialMousePos));
	}

	void OnDisable()
	{
		ConcludeCoroutine();
	}

	IEnumerator Drag(Transform target, Vector3 initialMousePos)
	{
		_hoverDisable = _hoverManager.DisableHovering();
		_dragging.Val = true;

		Vector3 initialTargetPos = target.position;
		Quaternion initialTargetRot = target.rotation;
		Vector3 initialGizmoPos = this.transform.position;

		Vector3 lastMousePos = initialMousePos;

		while (Input.GetMouseButton(0))
		{
			// Calculate new mouse pos
			if (!TryGetMousePositionOnDragPlane(out Vector3 currentMousePos))
			{
				yield return null;
				continue;
			}
			// Play SFX if it has changed
			float distance = Vector3.Distance(currentMousePos, lastMousePos);
			if (distance > .01f) _dragSfx.Change(distance);
			// Cache the old position
			lastMousePos = currentMousePos;

			_dragLogic.UpdateTransform(target, initialMousePos, currentMousePos, initialTargetPos, initialTargetRot, initialGizmoPos);

			yield return null;
		}

		ConcludeCoroutine();
	}

	void ConcludeCoroutine()
	{
		_activeDrag = null;
		this.transform.localRotation = _restingRotation;
		_dragging.Val = false;
		_hoverDisable?.Dispose();
		_hoverDisable = null;
	}

	/// <summary>
	/// Returns false if the mouse can't hit the plane because we're viewing it at a specific angle (not sure this will happen practiaclly)
	/// </summary>
	private bool TryGetMousePositionOnDragPlane(out Vector3 position)
	{
		Plane plane = _dragLogic.GetDragPlane();
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		bool hit = plane.Raycast(ray, out float enter);
		position = hit ? ray.GetPoint(enter) : Vector3.zero;
		return hit;
	}
}
