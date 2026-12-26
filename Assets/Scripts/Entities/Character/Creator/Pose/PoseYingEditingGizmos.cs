using Character.Compositor;
using Reactivity;
using UnityEngine;

public class PoseYingEditingGizmos : ReactiveBehaviour
{
	[SerializeField] CharacterBone _pivotBone;

	private IPoseData _poseData;
	private ISmartDisabler _smartDisabler;
	private Computed<Transform> _anchor;

	private void Awake()
	{
		_poseData = this.GetComponentInParent<IPoseData>();
		_smartDisabler = this.GetComponent<ISmartDisabler>();
		_anchor = this.CreateComputed(ComputeAnchor);
		AddReflector(ReflectSelected);
	}

	private Transform ComputeAnchor()
	{
		var currentlyEditing = _poseData.CurrentlyEditing;
		if (currentlyEditing == null) return null;

		var ying = currentlyEditing.GameObject;
		var poseDataExists = _poseData.Data.TryGetValue(currentlyEditing.Reference, out var poseData);
		if (poseDataExists && poseData.AdvancedPlacement)
		{
			return ying.GetComponentInChildren<IBoneProvider>().GetBone(_pivotBone.BoneName);
		}
		else
		{
			return ying.transform;
		}
	}

	private void ReflectSelected()
	{
		var currentlyEditing = _poseData.CurrentlyEditing;
		_smartDisabler.SetActive(currentlyEditing != null, this);
	}

	void LateUpdate()
	{
		var currentlyEditing = _poseData.CurrentlyEditing;
		if (currentlyEditing == null) return;

		this.transform.position = _anchor.Val.position;
		this.transform.localScale = currentlyEditing.GameObject.transform.localScale;
	}
}
