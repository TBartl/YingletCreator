using Reactivity;
using UnityEngine;

public class ResetPlacementWithOption : ReactiveBehaviour
{
	private IPoseYingDataRepository _poseData;

	void Start()
	{
		_poseData = this.GetComponentInParent<IPoseYingDataRepository>();
		AddReflector(Reflect);
	}

	void Reflect()
	{
		if (_poseData.YingPoseData.AdvancedPlacement == false)
		{
			Vector3 groundPosition = new Vector3(this.transform.position.x, 0f, this.transform.position.z);
			this.transform.SetPositionAndRotation(groundPosition, Quaternion.identity);
		}
	}
}
