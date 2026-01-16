using System.Threading.Tasks;
using UnityEngine;

namespace DeliveryLostPages.Core.Audio.Sound
{
	public sealed class SoundAudioFactory
	{
		private readonly SoundAudioPool _pool;

		public SoundAudioFactory(SoundAudioPool pool)
		{
			_pool = pool;
		}

		public void Play(SoundAudioMaterial material)
		{
			AudioSource source = _pool.Get();
			source.clip = material.Clip;
			source.volume = material.Volume;
			source.pitch = material.Pitch;
			source.Play();

			ReturnAfterPlay(source);
		}

		private async void ReturnAfterPlay(AudioSource source)
		{
			await Task.Delay((int)(source.clip.length * 1000));
			source.Stop();
			_pool.Return(source);
		}
	}
}
