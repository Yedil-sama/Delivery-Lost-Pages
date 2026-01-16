using DeliveryLostPages.Core;

namespace DeliveryLostPages.Game.Player
{
	public class PlayerService : IService
	{
		private PlayerView _playerView;
		private PlayerController _playerController;
		private PlayerMovement _playerMovement;

		public PlayerService(PlayerView playerView, PlayerController playerController, PlayerMovement playerMovement)
		{
			_playerView = playerView;
			_playerController = playerController;
			_playerMovement = playerMovement;
		}

		public void Initialize()
		{

		}

		public void Dispose()
		{
		}
	}
}