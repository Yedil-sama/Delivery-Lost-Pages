using System;
using UnityEngine;

namespace DeliveryLostPages.Core.Audio.Sound
{
	[Serializable]
	public sealed class SoundAudioMaterial : AudioMaterial
	{
		[SerializeField, Range(0.5f, 2f)] private float _pitch = 1f;

		public float Pitch => _pitch;
	}
}
