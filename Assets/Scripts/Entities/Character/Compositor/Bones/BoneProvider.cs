using System.Collections.Generic;
using UnityEngine;

namespace Character.Compositor
{
	public interface IBoneProvider
	{
		/// <summary>
		/// Gets a bone from the post-slider rig
		/// Returns null if it doesn't exist
		/// </summary>
		Transform GetBone(string boneName);
	}

	public class BoneProvider : MonoBehaviour, IBoneProvider
	{
		[SerializeField] Transform _rigRoot;
		private readonly Dictionary<string, Transform> _boneMap = new();

		void Awake()
		{
			AddToMap(_rigRoot);
		}

		public Transform GetBone(string boneName) => _boneMap.GetValueOrDefault(boneName);

		private void AddToMap(Transform bone)
		{
			_boneMap[bone.name] = bone;
			foreach (Transform child in bone)
			{
				AddToMap(child);
			}
		}
	}
}
