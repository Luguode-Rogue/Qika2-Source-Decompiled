using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.Compass;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.HUDExtensions
{
	// Token: 0x02000091 RID: 145
	public class CapturePointVM : CompassTargetVM
	{
		// Token: 0x06000E03 RID: 3587 RVA: 0x0002B0A0 File Offset: 0x000292A0
		public CapturePointVM(FlagCapturePoint target, TargetIconType iconType) : base(iconType, 0U, 0U, null, false, false)
		{
			this.Target = target;
			foreach (string text in this.Target.GameEntity.Tags)
			{
				if (text.StartsWith("enable_") || text.StartsWith("disable_"))
				{
					this.IsSpawnAffectorFlag = true;
				}
			}
			if (this.Target.GameEntity.HasTag("keep_capture_point"))
			{
				this.IsKeepFlag = true;
			}
			this.ResetFlag();
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0002B135 File Offset: 0x00029335
		public override void Refresh(float circleX, float x, float distance)
		{
			base.Refresh(circleX, x, distance);
			this.FlagProgress = this.Target.GetFlagProgress();
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0002B154 File Offset: 0x00029354
		public void OnOwnerChanged(Team newTeam)
		{
			uint color = (newTeam != null) ? newTeam.Color : 4284111450U;
			uint color2 = (newTeam != null) ? newTeam.Color2 : uint.MaxValue;
			base.RefreshColor(color, color2);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0002B187 File Offset: 0x00029387
		public void ResetFlag()
		{
			this.OnOwnerChanged(null);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0002B190 File Offset: 0x00029390
		internal void OnRemainingMoraleChanged(int remainingMorale)
		{
			if (this.RemainingRemovalTime != remainingMorale && remainingMorale != 90)
			{
				this.RemainingRemovalTime = (int)((float)remainingMorale / 1f);
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0002B1AF File Offset: 0x000293AF
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x0002B1B7 File Offset: 0x000293B7
		[DataSourceProperty]
		public float FlagProgress
		{
			get
			{
				return this._flagProgress;
			}
			set
			{
				if (value != this._flagProgress)
				{
					this._flagProgress = value;
					base.OnPropertyChangedWithValue(value, "FlagProgress");
				}
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x0002B1D5 File Offset: 0x000293D5
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x0002B1DD File Offset: 0x000293DD
		[DataSourceProperty]
		public bool IsSpawnAffectorFlag
		{
			get
			{
				return this._isSpawnAffectorFlag;
			}
			set
			{
				if (value != this._isSpawnAffectorFlag)
				{
					this._isSpawnAffectorFlag = value;
					base.OnPropertyChangedWithValue(value, "IsSpawnAffectorFlag");
				}
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0002B1FB File Offset: 0x000293FB
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x0002B203 File Offset: 0x00029403
		[DataSourceProperty]
		public bool IsKeepFlag
		{
			get
			{
				return this._isKeepFlag;
			}
			set
			{
				if (value != this._isKeepFlag)
				{
					this._isKeepFlag = value;
					base.OnPropertyChangedWithValue(value, "IsKeepFlag");
				}
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0002B221 File Offset: 0x00029421
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0002B229 File Offset: 0x00029429
		[DataSourceProperty]
		public int RemainingRemovalTime
		{
			get
			{
				return this._remainingRemovalTime;
			}
			set
			{
				if (value != this._remainingRemovalTime)
				{
					this._remainingRemovalTime = value;
					base.OnPropertyChangedWithValue(value, "RemainingRemovalTime");
				}
			}
		}

		// Token: 0x0400066B RID: 1643
		public readonly FlagCapturePoint Target;

		// Token: 0x0400066C RID: 1644
		private float _flagProgress;

		// Token: 0x0400066D RID: 1645
		private int _remainingRemovalTime = -1;

		// Token: 0x0400066E RID: 1646
		private bool _isKeepFlag;

		// Token: 0x0400066F RID: 1647
		private bool _isSpawnAffectorFlag;
	}
}
