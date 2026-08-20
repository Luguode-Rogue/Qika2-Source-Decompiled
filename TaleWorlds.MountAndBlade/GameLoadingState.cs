using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200023F RID: 575
	public class GameLoadingState : GameState
	{
		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x000769CF File Offset: 0x00074BCF
		public override bool CanBeDisabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x000769D2 File Offset: 0x00074BD2
		public override bool IsMusicMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000769DD File Offset: 0x00074BDD
		public void SetLoadingParameters(MBGameManager gameLoader)
		{
			Game.OnGameCreated += this.OnGameCreated;
			this._gameLoader = gameLoader;
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000769F7 File Offset: 0x00074BF7
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!this._loadingFinished)
			{
				this._loadingFinished = this._gameLoader.DoLoadingForGameManager();
				return;
			}
			GameStateManager.Current = Game.Current.GameStateManager;
			this._gameLoader.OnLoadFinished();
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x00076A34 File Offset: 0x00074C34
		private void OnGameCreated()
		{
			Game.OnGameCreated -= this.OnGameCreated;
			Game.Current.OnItemDeserializedEvent += delegate(ItemObject itemObject)
			{
				if (itemObject.Type == ItemObject.ItemTypeEnum.HandArmor)
				{
					Utilities.RegisterMeshForGPUMorph(itemObject.MultiMeshName);
				}
			};
		}

		// Token: 0x04000CDF RID: 3295
		private bool _loadingFinished;

		// Token: 0x04000CE0 RID: 3296
		private MBGameManager _gameLoader;
	}
}
