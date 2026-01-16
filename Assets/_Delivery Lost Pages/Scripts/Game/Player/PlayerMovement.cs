using DeliveryLostPages.Core.Update;
using UnityEngine;

namespace DeliveryLostPages.Game.Player
{
	public sealed class PlayerMovement : IPlayerMovement, IFixedUpdatable
	{
		private readonly Rigidbody _rigidbody;
		private readonly Transform _model;
		private readonly float _forwardSpeed;
		private readonly float _steerForce;
		private readonly float _trackWidth;
		private float _targetHorizontalInput;
		private float _currentSteer;

		public PlayerMovement(Rigidbody rigidbody, Transform model, float forwardSpeed, float steerForce, float trackWidth = 5f)
		{
			_rigidbody = rigidbody;
			_model = model;
			_forwardSpeed = forwardSpeed;
			_steerForce = steerForce;
			_trackWidth = trackWidth;

			_rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
			_rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
			_rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
			_rigidbody.linearDamping = 1f;
			_rigidbody.angularDamping = 2f;
		}

		public void SetHorizontalInput(float value)
		{
			_targetHorizontalInput = Mathf.Clamp(value, -1f, 1f);
		}

		public void FixedUpdate()
		{
			_currentSteer = Mathf.Lerp(_currentSteer, _targetHorizontalInput, 5f * Time.fixedDeltaTime);

			_rigidbody.linearVelocity = new Vector3(_currentSteer * _steerForce, _rigidbody.linearVelocity.y, _forwardSpeed);

			Vector3 pos = _rigidbody.position;
			pos.x = Mathf.Clamp(pos.x, -_trackWidth, _trackWidth);
			_rigidbody.position = pos;

			Quaternion targetRotation = Quaternion.Euler(0f, _currentSteer * 15f, -_currentSteer * 10f);
			_model.localRotation = Quaternion.Slerp(_model.localRotation, targetRotation, 5f * Time.fixedDeltaTime);
		}
	}
}
