using DeliveryLostPages.Core.Audio;
using DeliveryLostPages.Core.Input;
using DeliveryLostPages.Core.Update;
using DeliveryLostPages.Game.Player;
using System.Collections.Generic;
using UnityEngine;

namespace DeliveryLostPages.Core
{
	public sealed class EntryPoint : MonoBehaviour
	{
		[SerializeField] private PlayerInstaller _playerInstaller;

		private readonly List<IService> _services = new List<IService>();

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);

			ServiceLocator.Initialize();

			AddServices();
			InitializeServices();

			_playerInstaller.Install();
		}

		private void AddServices()
		{
			UpdateService updateService = new UpdateService();
			AudioService audioService = new AudioService();
			IInputService inputService = CreateInputService();
			CameraService cameraService = new CameraService();

			_services.Add(updateService);
			_services.Add(audioService);
			_services.Add(inputService);
			_services.Add(cameraService);

			ServiceLocator.Register(updateService);
			ServiceLocator.Register(audioService);
			ServiceLocator.Register(inputService);
			ServiceLocator.Register(cameraService);
		}

		private void InitializeServices()
		{
			foreach (IService service in _services)
			{
				service.Initialize();
			}
		}

		private void DisposeServices()
		{
			for (int i = _services.Count - 1; i >= 0; i--)
			{
				_services[i].Dispose();
			}
		}

		private IInputService CreateInputService()
		{
#if UNITY_ANDROID || UNITY_IOS
            return new MobileInputService();
#else
			return new PcInputService();
#endif
		}

		private void OnDestroy()
		{
			DisposeServices();
			ServiceLocator.Dispose();
		}
	}
}
