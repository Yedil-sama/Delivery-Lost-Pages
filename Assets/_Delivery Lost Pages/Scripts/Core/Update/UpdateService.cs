using System.Collections.Generic;
using UnityEngine;

namespace DeliveryLostPages.Core.Update
{
	public sealed class UpdateService : IService
	{
		private const string UPDATE_SERVICE_RUNNER_NAME = "[UpdateServiceRunner]";

		private readonly List<IUpdatable> _updatables = new List<IUpdatable>();
		private readonly List<IFixedUpdatable> _fixedUpdatables = new List<IFixedUpdatable>();
		private UpdateServiceRunner _runner;

		public void Initialize()
		{
			if (_runner != null)
			{
				return;
			}

			GameObject runnerObject = new GameObject(UPDATE_SERVICE_RUNNER_NAME);
			Object.DontDestroyOnLoad(runnerObject);

			_runner = runnerObject.AddComponent<UpdateServiceRunner>();
			_runner.Initialize(this);
		}

		public void Dispose()
		{
			_updatables.Clear();

			if (_runner != null)
			{
				Object.Destroy(_runner.gameObject);
				_runner = null;
			}
		}

		public void Register(IUpdatable updatable)
		{
			if (_updatables.Contains(updatable))
			{
				return;
			}

			_updatables.Add(updatable);
		}

		public void Register(IFixedUpdatable fixedUpdatable)
		{
			if (_fixedUpdatables.Contains(fixedUpdatable))
			{
				return;
			}

			_fixedUpdatables.Add(fixedUpdatable);
		}

		public void Unregister(IUpdatable updatable)
		{
			_updatables.Remove(updatable);
		}

		public void Unregister(IFixedUpdatable fixedUpdatable)
		{
			_fixedUpdatables.Remove(fixedUpdatable);
		}

		internal void Update()
		{
			foreach (IUpdatable updatable in _updatables)
			{
				updatable.Update();
			}
		}

		internal void FixedUpdate()
		{
			foreach (IFixedUpdatable fixedUpdatable in _fixedUpdatables)
			{
				fixedUpdatable.FixedUpdate();
			}
		}
	}
}
