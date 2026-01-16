using UnityEngine;

namespace DeliveryLostPages.Game.Player
{
	public sealed class PlayerView : MonoBehaviour
	{
		[SerializeField] private GameObject _model;
		[SerializeField] private Rigidbody _rigidbody;
		[SerializeField] private Collider _collider;

		public GameObject Model => _model;
		public Rigidbody Rigidbody => _rigidbody;
		public Collider Collider => _collider;
	}
}
