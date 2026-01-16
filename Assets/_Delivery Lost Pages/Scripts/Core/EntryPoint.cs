using DeliveryLostPages.Core.Audio;
using DeliveryLostPages.Core.Input;
using DeliveryLostPages.Core.Update;
using System.Collections.Generic;
using UnityEngine;

namespace DeliveryLostPages.Core
{
	public sealed class GameEntryPoint : MonoBehaviour
	{
		//[SerializeField] private PlayerInstaller playerInstaller;

		private readonly List<IService> _services = new List<IService>();

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);

			ServiceLocator.Initialize();

			AddServices();
			InitializeServices();

			//playerInstaller.Install();
		}

		private void AddServices()
		{
			_services.Add(new UpdateService());
			_services.Add(new AudioService());
			_services.Add(CreateInputService());

			foreach (IService service in _services)
			{
				ServiceLocator.Register(service);
			}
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
