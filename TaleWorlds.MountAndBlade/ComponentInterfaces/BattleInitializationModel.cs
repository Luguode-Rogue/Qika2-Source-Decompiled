using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x02000400 RID: 1024
	public abstract class BattleInitializationModel : MBGameModel<BattleInitializationModel>
	{
		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06003817 RID: 14359 RVA: 0x000E7872 File Offset: 0x000E5A72
		// (set) Token: 0x06003818 RID: 14360 RVA: 0x000E7879 File Offset: 0x000E5A79
		public static bool BypassPlayerDeployment { get; private set; }

		// Token: 0x06003819 RID: 14361
		public abstract List<FormationClass> GetAllAvailableTroopTypes();

		// Token: 0x0600381A RID: 14362
		protected abstract bool CanPlayerSideDeployWithOrderOfBattleAux();

		// Token: 0x0600381B RID: 14363 RVA: 0x000E7881 File Offset: 0x000E5A81
		public bool CanPlayerSideDeployWithOrderOfBattle()
		{
			if (!this._isCanPlayerSideDeployWithOOBCached)
			{
				this._canPlayerSideDeployWithOOB = (!BattleInitializationModel.BypassPlayerDeployment && this.CanPlayerSideDeployWithOrderOfBattleAux());
				this._isCanPlayerSideDeployWithOOBCached = true;
			}
			return this._canPlayerSideDeployWithOOB;
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x000E78AE File Offset: 0x000E5AAE
		public void InitializeModel()
		{
			this._isCanPlayerSideDeployWithOOBCached = false;
			this._isInitialized = true;
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000E78BE File Offset: 0x000E5ABE
		public void FinalizeModel()
		{
			this._isInitialized = false;
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000E78C8 File Offset: 0x000E5AC8
		public static void SetBypassPlayerDeployment(bool value)
		{
			MissionGameModels missionGameModels = MissionGameModels.Current;
			BattleInitializationModel battleInitializationModel = (missionGameModels != null) ? missionGameModels.BattleInitializationModel : null;
			if (battleInitializationModel != null && BattleInitializationModel.BypassPlayerDeployment != value)
			{
				battleInitializationModel._isCanPlayerSideDeployWithOOBCached = false;
			}
			BattleInitializationModel.BypassPlayerDeployment = value;
		}

		// Token: 0x0400180A RID: 6154
		public const int MinimumTroopCountForPlayerDeployment = 20;

		// Token: 0x0400180C RID: 6156
		private bool _canPlayerSideDeployWithOOB;

		// Token: 0x0400180D RID: 6157
		private bool _isCanPlayerSideDeployWithOOBCached;

		// Token: 0x0400180E RID: 6158
		private bool _isInitialized;
	}
}
