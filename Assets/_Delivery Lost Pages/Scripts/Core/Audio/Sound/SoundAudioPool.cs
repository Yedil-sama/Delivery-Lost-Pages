using System.Collections.Generic;
using UnityEngine;

namespace DeliveryLostPages.Core.Audio.Sound
{
	public sealed class SoundAudioPool
	{
		private readonly Queue<AudioSource> _pool = new();
		private readonly Transform _parent;

		public SoundAudioPool(Transform parent, int initialSize = 10)
		{
			_parent = parent;

			for (int i = 0; i < initialSize; i++)
			{
				_pool.Enqueue(CreateNewSource());
			}
		}

		private AudioSource CreateNewSource()
		{
			GameObject go = new GameObject("PooledAudioSource");
			go.transform.SetParent(_parent);
			AudioSource source = go.AddComponent<AudioSource>();
			source.playOnAwake = false;
			return source;
		}

		public AudioSource Get()
		{
			if (_pool.Count > 0)
				return _pool.Dequeue();

			return CreateNewSource();
		}

		public void Return(AudioSource source)
		{
			_pool.Enqueue(source);
		}
	}
}
