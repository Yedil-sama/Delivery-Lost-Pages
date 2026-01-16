using DeliveryLostPages.Core;
using DeliveryLostPages.Core.Input;
using DeliveryLostPages.Core.Update;
using UnityEngine;

namespace DeliveryLostPages.Game.Player
{
	public sealed class PlayerInstaller : MonoBehaviour
	{
		[SerializeField] private PlayerView _playerPrefab;
		[SerializeField] private Transform _playerSpawnTransform;
		[SerializeField] private float _forwardSpeed;
		[SerializeField] private float _horizontalForce;
		[SerializeField] private float _trackWidth = 5f;

		private PlayerView _playerInstance;
		private PlayerMovement _movement;
		private PlayerController _controller;
		private UpdateService _updateService;

		public void Install()
		{
			_updateService = ServiceLocator.Get<UpdateService>();
			IInputService inputService = ServiceLocator.Get<IInputService>();

			_playerInstance = Instantiate(_playerPrefab, _playerSpawnTransform.position, _playerSpawnTransform.rotation);

			_movement = new PlayerMovement(_playerInstance.Rigidbody, _playerInstance.Model.transform, _forwardSpeed, _horizontalForce, _trackWidth);

			_controller = new PlayerController(inputService, _movement);

			_updateService.Register(_movement);
			_updateService.Register(_controller);

			CameraService cameraService = ServiceLocator.Get<CameraService>();
			cameraService.SetTarget(_playerInstance.Model.transform);

			PlayerService playerService = new PlayerService(_playerInstance, _controller, _movement);
			ServiceLocator.Register(playerService);
		}

		private void OnDestroy()
		{
			if (_updateService == null)
			{
				return;
			}

			_updateService.Unregister(_movement);
			_updateService.Unregister(_controller);

			if (_playerInstance != null)
			{
				Destroy(_playerInstance.gameObject);
			}
		}
	}
}
