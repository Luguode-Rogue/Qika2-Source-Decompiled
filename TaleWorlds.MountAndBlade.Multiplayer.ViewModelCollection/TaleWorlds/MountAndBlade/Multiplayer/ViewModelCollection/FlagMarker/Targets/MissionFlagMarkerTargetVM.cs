using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker.Targets
{
	// Token: 0x02000098 RID: 152
	public class MissionFlagMarkerTargetVM : MissionMarkerTargetVM
	{
		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x0002E343 File Offset: 0x0002C543
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x0002E34B File Offset: 0x0002C54B
		public FlagCapturePoint TargetFlag { get; private set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x0002E354 File Offset: 0x0002C554
		public override Vec3 WorldPosition
		{
			get
			{
				if (this.TargetFlag != null)
				{
					return this.TargetFlag.Position;
				}
				Debug.FailedAssert("No target found!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\FlagMarker\\Targets\\MissionFlagMarkerTargetVM.cs", "WorldPosition", 24);
				return Vec3.One;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x0002E385 File Offset: 0x0002C585
		protected override float HeightOffset
		{
			get
			{
				return 2f;
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0002E38C File Offset: 0x0002C58C
		public MissionFlagMarkerTargetVM(FlagCapturePoint flag) : base(MissionMarkerType.Flag)
		{
			this.TargetFlag = flag;
			base.Name = Convert.ToChar(flag.FlagChar).ToString();
			foreach (string text in this.TargetFlag.GameEntity.Tags)
			{
				if (text.StartsWith("enable_") || text.StartsWith("disable_"))
				{
					this.IsSpawnAffectorFlag = true;
				}
			}
			if (this.TargetFlag.GameEntity.HasTag("keep_capture_point"))
			{
				this.IsKeepFlag = true;
			}
			this.OnOwnerChanged(null);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0002E43C File Offset: 0x0002C63C
		private Vec3 Vector3Maxamize(Vec3 vector)
		{
			float num = 0f;
			num = ((vector.x > num) ? vector.x : num);
			num = ((vector.y > num) ? vector.y : num);
			num = ((vector.z > num) ? vector.z : num);
			return vector / num;
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0002E490 File Offset: 0x0002C690
		public override void UpdateScreenPosition(Camera missionCamera)
		{
			Vec3 worldPosition = this.WorldPosition;
			worldPosition.z += this.HeightOffset;
			Vec3 vec = missionCamera.WorldPointToViewPortPoint(ref worldPosition);
			vec.y = 1f - vec.y;
			if (vec.z < 0f)
			{
				vec.x = 1f - vec.x;
				vec.y = 1f - vec.y;
				vec.z = 0f;
				vec = this.Vector3Maxamize(vec);
			}
			if (float.IsPositiveInfinity(vec.x))
			{
				vec.x = 1f;
			}
			else if (float.IsNegativeInfinity(vec.x))
			{
				vec.x = 0f;
			}
			if (float.IsPositiveInfinity(vec.y))
			{
				vec.y = 1f;
			}
			else if (float.IsNegativeInfinity(vec.y))
			{
				vec.y = 0f;
			}
			vec.x = MathF.Clamp(vec.x, 0f, 1f) * Screen.RealScreenResolutionWidth;
			vec.y = MathF.Clamp(vec.y, 0f, 1f) * Screen.RealScreenResolutionHeight;
			base.ScreenPosition = new Vec2(vec.x, vec.y);
			this.FlagProgress = this.TargetFlag.GetFlagProgress();
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0002E5EC File Offset: 0x0002C7EC
		public void OnOwnerChanged(Team team)
		{
			bool flag = team == null || team.TeamIndex == -1;
			uint color = flag ? 4284111450U : team.Color;
			uint color2 = flag ? uint.MaxValue : team.Color2;
			base.RefreshColor(color, color2);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0002E62D File Offset: 0x0002C82D
		public void OnRemainingMoraleChanged(int remainingMorale)
		{
			if (this.RemainingRemovalTime != remainingMorale && remainingMorale != 90)
			{
				this.RemainingRemovalTime = (int)((float)remainingMorale / 1f);
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x0002E64C File Offset: 0x0002C84C
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x0002E654 File Offset: 0x0002C854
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

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x0002E672 File Offset: 0x0002C872
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x0002E67A File Offset: 0x0002C87A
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

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x0002E698 File Offset: 0x0002C898
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x0002E6A0 File Offset: 0x0002C8A0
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

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x0002E6BE File Offset: 0x0002C8BE
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x0002E6C6 File Offset: 0x0002C8C6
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

		// Token: 0x040006E8 RID: 1768
		private bool _isKeepFlag;

		// Token: 0x040006E9 RID: 1769
		private bool _isSpawnAffectorFlag;

		// Token: 0x040006EA RID: 1770
		private float _flagProgress;

		// Token: 0x040006EB RID: 1771
		private int _remainingRemovalTime = -1;
	}
}
