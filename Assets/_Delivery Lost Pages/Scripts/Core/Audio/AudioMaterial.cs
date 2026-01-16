using System;
using UnityEngine;

namespace DeliveryLostPages.Core.Audio
{
	[Serializable]
	public class AudioMaterial
	{
		[SerializeField] private string _name;
		[SerializeField] private AudioClip _clip;
		[SerializeField, Range(0f, 1f)] private float _volume = 1f;

		public string Name => _name;
		public AudioClip Clip => _clip;
		public float Volume => _volume;
	}
}
