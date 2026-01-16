using DeliveryLostPages.Core.Update;
using UnityEngine;

namespace DeliveryLostPages.Core
{
	public sealed class CameraService : ICameraService, IFixedUpdatable
	{
		private UpdateService _updateService;
		private Camera _camera;
		private Transform _target;
		private Vector3 _offset = new Vector3(0f, 4f, -4f);
		private Vector3 _defaultRotation = new Vector3(45f, 0f, 0f);
		private float _followSpeed = 10f;
		private float _rotationSpeed = 5f;
		private float _horizontalSensitivity = 2f;

		public CameraService(Camera camera = null, Vector3? offset = null, Vector3? defaultRotation = null, float followSpeed = 10f, float horizontalSensitivity = 2f)
		{
			_camera = camera ?? Camera.main;
			if (offset.HasValue) _offset = offset.Value;
			if (defaultRotation.HasValue) _defaultRotation = defaultRotation.Value;
			_followSpeed = followSpeed;
			_horizontalSensitivity = horizontalSensitivity;
		}

		public void SetTarget(Transform target)
		{
			_target = target;
		}

		public void Initialize()
		{
			if (_camera == null)
			{
				_camera = Camera.main;
			}

			_updateService = ServiceLocator.Get<UpdateService>();
			_updateService.Register(this);
		}

		public void FixedUpdate()
		{
			if (_camera == null || _target == null)
			{
				return;
			}

			Vector3 desiredPosition = _target.position + _offset;
			_camera.transform.position = Vector3.Lerp(_camera.transform.position, desiredPosition, _followSpeed * Time.fixedDeltaTime);

			Vector3 directionToTarget = (_target.position + Vector3.up * 1.5f) - _camera.transform.position;
			Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);

			Vector3 euler = lookRotation.eulerAngles;
			euler.y += (_target.position.x - _camera.transform.position.x) * _horizontalSensitivity;
			lookRotation = Quaternion.Euler(euler);

			Quaternion defaultRotationQuat = Quaternion.Euler(_defaultRotation);
			Quaternion finalRotation = Quaternion.Slerp(lookRotation, defaultRotationQuat, 0.5f);

			_camera.transform.rotation = Quaternion.Slerp(_camera.transform.rotation, finalRotation, _rotationSpeed * Time.fixedDeltaTime);
		}

		public void Dispose()
		{
			if (_updateService != null)
			{
				_updateService.Unregister(this);
			}
			_camera = null;
			_target = null;
		}
	}
}
