using System.Collections.Generic;

namespace DeliveryLostPages.Core.Update
{
	public sealed class UpdateService : IService
	{
		private readonly List<IUpdatable> _updatables = new List<IUpdatable>();

		public void Initialize()
		{
		}

		public void Dispose()
		{
			_updatables.Clear();
		}

		public void Register(IUpdatable updatable)
		{
			if (_updatables.Contains(updatable))
			{
				return;
			}

			_updatables.Add(updatable);
		}

		public void Unregister(IUpdatable updatable)
		{
			_updatables.Remove(updatable);
		}

		public void Update()
		{
			foreach (IUpdatable updatable in _updatables)
			{
				updatable.Update();
			}
		}
	}
}
