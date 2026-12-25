using Character.Compositor;
using Reactivity;
using System;
using UnityEngine;

public interface IEyeGatherer
{
	/// <summary>
	/// The left and right eye materials, or empty if the eyes are currently masked away
	/// </summary>
	Material[] EyeMaterials { get; }
}

public class EyeGatherer : ReactiveBehaviour, IEyeGatherer
{
	[SerializeField] AssetReferenceT<CharacterElementTag> _leftEyeTagReference;
	[SerializeField] AssetReferenceT<CharacterElementTag> _rightEyeTagReference;

	private IMeshGatherer _meshGatherer;
	private IMaterialGeneration _materialGeneration;
	private Computed<Material[]> _eyeMaterials;

	public Material[] EyeMaterials => _eyeMaterials.Val;

	void Awake()
	{
		_meshGatherer = this.GetCompositedYingletComponent<IMeshGatherer>();
		_materialGeneration = this.GetCompositedYingletComponent<IMaterialGeneration>();
		_eyeMaterials = CreateComputed(ComputeEyeMaterials);
	}

	private Material[] ComputeEyeMaterials()
	{
		var leftEye = _materialGeneration.GetMaterialForTag(_meshGatherer, _leftEyeTagReference.LoadSync());
		var rightEye = _materialGeneration.GetMaterialForTag(_meshGatherer, _rightEyeTagReference.LoadSync());
		return leftEye != null && rightEye != null
			? new[] { leftEye, rightEye }
			: Array.Empty<Material>();
	}
}
