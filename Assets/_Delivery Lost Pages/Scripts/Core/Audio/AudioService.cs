using DeliveryLostPages.Core.Audio.Music;
using DeliveryLostPages.Core.Audio.Sound;

namespace DeliveryLostPages.Core.Audio
{
	public sealed class AudioService : IService
	{
		private SoundAudioService _soundAudioService;
		private MusicAudioService _musicAudioService;

		public SoundAudioService Sound => _soundAudioService;
		public MusicAudioService Music => _musicAudioService;

		public void Initialize()
		{
			_soundAudioService = new SoundAudioService();
			_musicAudioService = new MusicAudioService();

			_soundAudioService.Initialize();
			_musicAudioService.Initialize();
		}

		public void Dispose()
		{
			_soundAudioService.Dispose();
			_musicAudioService.Dispose();
		}
	}
}
