using System.Collections.Generic;
using UnityEngine;

namespace DeliveryLostPages.Core.Audio.Music
{
	public sealed class MusicAudioService : IService
	{
		private const string MUSIC_AUDIO_SOURCE_NAME = "[MusicAudioSource]";

		private readonly Dictionary<string, AudioMaterial> _musicMaterials = new();
		private readonly List<AudioMaterial> _playlist = new();
		private AudioSource _audioSource;
		private int _currentIndex;

		public void Initialize()
		{
			GameObject audioObject = new GameObject(MUSIC_AUDIO_SOURCE_NAME);
			Object.DontDestroyOnLoad(audioObject);

			_audioSource = audioObject.AddComponent<AudioSource>();
			_audioSource.loop = false;
			_audioSource.playOnAwake = false;
		}

		public void Dispose()
		{
			if (_audioSource != null)
			{
				Object.Destroy(_audioSource.gameObject);
			}

			_musicMaterials.Clear();
			_playlist.Clear();
		}

		public void RegisterMusic(AudioMaterial material)
		{
			if (!_musicMaterials.ContainsKey(material.Name))
			{
				_musicMaterials.Add(material.Name, material);
			}
		}

		public void Play(string name)
		{
			if (!_musicMaterials.TryGetValue(name, out AudioMaterial material))
			{
				Debug.LogWarning($"Music not found: {name}");
				return;
			}

			_audioSource.clip = material.Clip;
			_audioSource.volume = material.Volume;
			_audioSource.Play();
		}

		public void SetPlaylist(IEnumerable<AudioMaterial> materials)
		{
			_playlist.Clear();
			_playlist.AddRange(materials);
			_currentIndex = 0;
		}

		public void Play()
		{
			if (_playlist.Count == 0) return;
			PlayCurrent();
		}

		public void Next()
		{
			_currentIndex = (_currentIndex + 1) % _playlist.Count;
			PlayCurrent();
		}

		public void Previous()
		{
			_currentIndex--;
			if (_currentIndex < 0)
				_currentIndex = _playlist.Count - 1;

			PlayCurrent();
		}

		public void Shuffle()
		{
			for (int i = 0; i < _playlist.Count; i++)
			{
				int randomIndex = Random.Range(i, _playlist.Count);
				var temp = _playlist[i];
				_playlist[i] = _playlist[randomIndex];
				_playlist[randomIndex] = temp;
			}

			_currentIndex = 0;
			PlayCurrent();
		}

		private void PlayCurrent()
		{
			AudioMaterial material = _playlist[_currentIndex];
			_audioSource.clip = material.Clip;
			_audioSource.volume = material.Volume;
			_audioSource.Play();
		}
	}
}
