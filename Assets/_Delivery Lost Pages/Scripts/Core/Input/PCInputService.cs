using DeliveryLostPages.Core.Update;
using UnityEngine;

namespace DeliveryLostPages.Core.Input
{
	public sealed class PcInputService : IInputService, IUpdatable
	{
		private float _horizontal;

		public float Horizontal => _horizontal;

		public void Initialize()
		{
			Subscribe();
		}

		private void Subscribe()
		{
			ServiceLocator.Get<UpdateService>().Register(this);
		}

		private void Unsubscribe()
		{
			ServiceLocator.Get<UpdateService>().Unregister(this);
		}

		public void Update()
		{
			float value = 0f;

			if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow))
			{
				value -= 1f;
			}

			if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow))
			{
				value += 1f;
			}

			_horizontal = value;
		}

		public void Dispose()
		{
			Unsubscribe();
		}
	}
}
