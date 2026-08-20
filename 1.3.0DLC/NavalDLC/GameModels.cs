using System;
using System.Collections.Generic;
using NavalDLC.ComponentInterfaces;
using TaleWorlds.Core;

namespace NavalDLC
{
	// Token: 0x02000018 RID: 24
	public sealed class GameModels : GameModelsManager
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000820C File Offset: 0x0000640C
		public static GameModels Instance
		{
			get
			{
				return NavalDLCManager.Instance.GameModels;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00008218 File Offset: 0x00006418
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00008220 File Offset: 0x00006420
		public ShipPhysicsParametersModel ShipPhysicsParametersModel { get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00008229 File Offset: 0x00006429
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00008231 File Offset: 0x00006431
		public ClanShipOwnershipModel ClanShipOwnershipModel { get; private set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000823A File Offset: 0x0000643A
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00008242 File Offset: 0x00006442
		public ShipDeploymentModel ShipDeploymentModel { get; private set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000824B File Offset: 0x0000644B
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00008253 File Offset: 0x00006453
		public MapStormModel MapStormModel { get; private set; }

		// Token: 0x06000111 RID: 273 RVA: 0x0000825C File Offset: 0x0000645C
		public GameModels(IEnumerable<GameModel> inputComponents) : base(inputComponents)
		{
			this.GetDefaultGameModels();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000826B File Offset: 0x0000646B
		private void GetDefaultGameModels()
		{
			this.ShipPhysicsParametersModel = base.GetGameModel<ShipPhysicsParametersModel>();
			this.ClanShipOwnershipModel = base.GetGameModel<ClanShipOwnershipModel>();
			this.ShipDeploymentModel = base.GetGameModel<ShipDeploymentModel>();
			this.MapStormModel = base.GetGameModel<MapStormModel>();
		}
	}
}
