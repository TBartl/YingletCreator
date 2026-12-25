using Character.Compositor;
using Reactivity;
using UnityEngine;

public interface IHeadGatherer
{
	/// <summary>
	/// The head material, or null if the head is currently masked away
	/// </summary>
	Material HeadMaterial { get; }
}

public class HeadGatherer : ReactiveBehaviour, IHeadGatherer
{
	[SerializeField] AssetReferenceT<CharacterElementTag> _headTagReference;

	private IMeshGatherer _meshGatherer;
	private IMaterialGeneration _materialGeneration;
	private Computed<Material> _headMaterial;

	public Material HeadMaterial => _headMaterial.Val;

	void Awake()
	{
		_meshGatherer = this.GetCompositedYingletComponent<IMeshGatherer>();
		_materialGeneration = this.GetCompositedYingletComponent<IMaterialGeneration>();
		_headMaterial = CreateComputed(() => _materialGeneration.GetMaterialForTag(_meshGatherer, _headTagReference.LoadSync()));
	}
}
