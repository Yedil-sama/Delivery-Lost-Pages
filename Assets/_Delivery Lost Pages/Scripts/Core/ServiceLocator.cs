using System;
using System.Collections.Generic;

namespace DeliveryLostPages.Core
{
	public static class ServiceLocator
	{
		private static readonly Dictionary<Type, IService> Services = new Dictionary<Type, IService>();
		private static bool _isInitialized;

		public static void Initialize()
		{
			Services.Clear();
			_isInitialized = true;
		}

		public static void Register(IService service)
		{
			if (!_isInitialized)
			{
				throw new InvalidOperationException("ServiceLocator is not initialized.");
			}

			Type type = service.GetType();

			if (Services.ContainsKey(type))
			{
				throw new InvalidOperationException($"Service already registered: {type.Name}");
			}

			Services.Add(type, service);
		}

		public static void Register<TInterface>(TInterface service) where TInterface : class, IService
		{
			if (!_isInitialized)
			{
				throw new InvalidOperationException("ServiceLocator is not initialized.");
			}

			Type type = typeof(TInterface);

			if (Services.ContainsKey(type))
			{
				throw new InvalidOperationException($"Service already registered: {type.Name}");
			}

			Services.Add(type, service);
		}

		public static T Get<T>() where T : class, IService
		{
			Type type = typeof(T);

			if (!Services.TryGetValue(type, out IService service))
			{
				throw new InvalidOperationException($"Service not registered: {type.Name}");
			}

			return (T)service;
		}

		public static void Dispose()
		{
			foreach (IService service in Services.Values)
			{
				service.Dispose();
			}

			Services.Clear();
			_isInitialized = false;
		}
	}
}
