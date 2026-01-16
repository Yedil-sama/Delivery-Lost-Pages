using DeliveryLostPages.Core.Update;
using UnityEngine;

namespace DeliveryLostPages.Game.Player
{
	public sealed class PlayerMovement : IPlayerMovement, IFixedUpdatable
	{
		private readonly Rigidbody _rigidbody;
		private readonly float _forwardSpeed;
		private readonly float _horizontalForce;
		private readonly float _trackWidth;
		private float _targetHorizontalInput;

		public PlayerMovement(Rigidbody rigidbody, float forwardSpeed, float horizontalForce, float trackWidth = 5f)
		{
			_rigidbody = rigidbody;
			_forwardSpeed = forwardSpeed;
			_horizontalForce = horizontalForce;
			_trackWidth = trackWidth;
			_rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationY;
		}

		public void SetHorizontalInput(float value)
		{
			_targetHorizontalInput = Mathf.Clamp(value, -1f, 1f);
		}

		public void FixedUpdate()
		{
			Vector3 forwardVelocity = Vector3.forward * _forwardSpeed;
			Vector3 horizontalVelocity = Vector3.right * _targetHorizontalInput * _horizontalForce;
			Vector3 targetVelocity = forwardVelocity + horizontalVelocity;
			Vector3 velocityChange = targetVelocity - _rigidbody.linearVelocity;
			velocityChange.y = 0f;
			_rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);

			Vector3 pos = _rigidbody.position;
			pos.x = Mathf.Clamp(pos.x, -_trackWidth, _trackWidth);
			_rigidbody.position = pos;

			_rigidbody.rotation = Quaternion.Euler(0f, 0f, -_targetHorizontalInput * 15f);
		}
	}
}
