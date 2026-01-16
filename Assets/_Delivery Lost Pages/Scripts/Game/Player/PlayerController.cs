using DeliveryLostPages.Core.Input;
using DeliveryLostPages.Core.Update;

namespace DeliveryLostPages.Game.Player
{
	public sealed class PlayerController : IPlayerController, IUpdatable
	{
		private readonly IInputService _inputService;
		private readonly IPlayerMovement _movement;

		public PlayerController(IInputService inputService, IPlayerMovement movement)
		{
			_inputService = inputService;
			_movement = movement;
		}

		public void Update()
		{
			float horizontal = _inputService.Horizontal;
			_movement.SetHorizontalInput(horizontal);
		}
	}
}
