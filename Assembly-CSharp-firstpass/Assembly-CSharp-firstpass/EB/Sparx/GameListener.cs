using System;

namespace EB.Sparx
{
	// Token: 0x0200014D RID: 333
	public interface GameListener
	{
		// Token: 0x060009B3 RID: 2483
		void OnJoinedGame(Game game);

		// Token: 0x060009B4 RID: 2484
		void OnLeaveGame(Game game, string reason);

		// Token: 0x060009B5 RID: 2485
		void OnPlayerJoined(Game game, Player player);

		// Token: 0x060009B6 RID: 2486
		void OnPlayerLeft(Game game, Player player);

		// Token: 0x060009B7 RID: 2487
		void OnAttributesUpdated(Game game);

		// Token: 0x060009B8 RID: 2488
		void OnReceive(Game game, Player player, Packet packet);

		// Token: 0x060009B9 RID: 2489
		void OnGameStarted(Game game);

		// Token: 0x060009BA RID: 2490
		void OnGameEnded(Game game);

		// Token: 0x060009BB RID: 2491
		void OnJoinGameFailed(string err);

		// Token: 0x060009BC RID: 2492
		void OnUpdate(Game game);
	}
}
