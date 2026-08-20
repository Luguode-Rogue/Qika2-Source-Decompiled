using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker.Targets
{
	// Token: 0x0200009C RID: 156
	public class MissionSiegeEngineMarkerTargetVM : MissionMarkerTargetVM
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0002EBA3 File Offset: 0x0002CDA3
		public override Vec3 WorldPosition
		{
			get
			{
				if (!(this._siegeEngine != null))
				{
					return Vec3.One;
				}
				return this._siegeEngine.GlobalPosition;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0002EBC4 File Offset: 0x0002CDC4
		protected override float HeightOffset
		{
			get
			{
				return 2.5f;
			}
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0002EBCC File Offset: 0x0002CDCC
		public MissionSiegeEngineMarkerTargetVM(SiegeWeapon siegeEngine) : base(MissionMarkerType.SiegeEngine)
		{
			this._siegeEngine = GameEntity.CreateFromWeakEntity(siegeEngine.GameEntity);
			this.Side = siegeEngine.Side;
			this.SiegeEngineID = siegeEngine.GetSiegeEngineType().StringId;
			uint color = (this.Side == BattleSideEnum.Attacker) ? Mission.Current.AttackerTeam.Color : Mission.Current.DefenderTeam.Color;
			uint color2 = (this.Side == BattleSideEnum.Attacker) ? Mission.Current.AttackerTeam.Color2 : Mission.Current.DefenderTeam.Color2;
			base.RefreshColor(color, color2);
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x0002EC6A File Offset: 0x0002CE6A
		// (set) Token: 0x06000F2D RID: 3885 RVA: 0x0002EC72 File Offset: 0x0002CE72
		[DataSourceProperty]
		public string SiegeEngineID
		{
			get
			{
				return this._siegeEngineID;
			}
			set
			{
				if (value != this._siegeEngineID)
				{
					this._siegeEngineID = value;
					base.OnPropertyChangedWithValue<string>(value, "SiegeEngineID");
				}
			}
		}

		// Token: 0x040006FE RID: 1790
		private readonly GameEntity _siegeEngine;

		// Token: 0x040006FF RID: 1791
		public readonly BattleSideEnum Side;

		// Token: 0x04000700 RID: 1792
		private string _siegeEngineID;
	}
}
