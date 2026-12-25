using System.Linq;
using UnityEngine;

namespace Character.Compositor
{
	public static class MaterialGenerationExtensionMethods
	{
		/// <summary>
		/// Returns the generated material used by the mesh with the given tag, or null if no such mesh is present
		/// </summary>
		public static Material GetMaterialForTag(this IMaterialGeneration materialGeneration, IMeshGatherer meshGatherer, CharacterElementTag tag)
		{
			var lookup = materialGeneration.GeneratedMaterialLookup;
			var mesh = meshGatherer.AllRelevantMeshes.FirstOrDefault(m => m.Tags.Contains(tag));
			if (mesh == null || mesh.MaterialDescription == null) return null;
			return lookup.TryGetValue(mesh.MaterialDescription, out var material) ? material : null;
		}
	}
}
