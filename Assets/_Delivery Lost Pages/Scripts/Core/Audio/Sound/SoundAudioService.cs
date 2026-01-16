using System.Collections.Generic;
using UnityEngine;

namespace DeliveryLostPages.Core.Audio.Sound
{
	public sealed class SoundAudioService : IService
	{
		private const string SOUND_AUDIO_SERVICE_NAME = "[SoundAudioService]";

		private readonly Dictionary<string, SoundAudioMaterial> _materials = new();
		private SoundAudioFactory _factory;
		private SoundAudioPool _pool;
		private Transform _audioParent;

		public void Initialize()
		{
			GameObject parent = new GameObject(SOUND_AUDIO_SERVICE_NAME);
			Object.DontDestroyOnLoad(parent);
			_audioParent = parent.transform;

			_pool = new SoundAudioPool(_audioParent);
			_factory = new SoundAudioFactory(_pool);
		}

		public void Dispose()
		{
			if (_audioParent == null)
			{
				return;
			}

			foreach (Transform child in _audioParent)
			{
				Object.Destroy(child.gameObject);
			}

			_materials.Clear();
		}

		public void RegisterSound(SoundAudioMaterial material)
		{
			if (!_materials.ContainsKey(material.Name))
			{
				_materials.Add(material.Name, material);
			}
		}

		public void Play(string name)
		{
			if (!_materials.TryGetValue(name, out SoundAudioMaterial material))
			{
				Debug.LogWarning($"Sound not found: {name}");
				return;
			}

			_factory.Play(material);
		}
	}
}
