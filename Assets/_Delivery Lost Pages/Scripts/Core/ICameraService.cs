using UnityEngine;

namespace DeliveryLostPages.Core
{
	public interface ICameraService : IService
	{
		void SetTarget(Transform target);
	}
}
