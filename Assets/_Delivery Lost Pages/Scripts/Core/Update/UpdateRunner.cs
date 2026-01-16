using UnityEngine;

namespace DeliveryLostPages.Core.Update
{
	public sealed class UpdateServiceRunner : MonoBehaviour
	{
		private UpdateService _updateService;

		internal void Initialize(UpdateService updateService)
		{
			_updateService = updateService;
		}

		private void Update()
		{
			if (_updateService == null)
			{
				return;
			}

			_updateService.Update();
		}

		private void FixedUpdate()
		{
			if (_updateService == null)
			{
				return;
			}

			_updateService.FixedUpdate();
		}
	}
}
