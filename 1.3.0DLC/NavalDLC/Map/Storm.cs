using System;
using System.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Map
{
	// Token: 0x020000FF RID: 255
	public class Storm
	{
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0008BDA4 File Offset: 0x00089FA4
		public bool IsActive
		{
			get
			{
				return !this.IsInDevelopingState && !this.IsInFinalizingState;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x0008BDB9 File Offset: 0x00089FB9
		// (set) Token: 0x0600130E RID: 4878 RVA: 0x0008BDC1 File Offset: 0x00089FC1
		public Vec2 CurrentPosition
		{
			get
			{
				return this._currentPosition;
			}
			private set
			{
				this._currentPosition = value;
				if (this.IsPositionOutOfMapBoundary(this._currentPosition))
				{
					this.ForceDeactivate();
				}
				this.SetVisualDirty();
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x0008BDE4 File Offset: 0x00089FE4
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x0008BDEC File Offset: 0x00089FEC
		public float Intensity
		{
			get
			{
				return this._intensity;
			}
			set
			{
				this._intensity = MBMath.ClampFloat(value, 0f, 1f);
				if (this._intensity <= 0f)
				{
					this.ForceDeactivate();
				}
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x0008BE17 File Offset: 0x0008A017
		public bool IsInDevelopingState
		{
			get
			{
				return this._developingStateFinishCampaignTime.IsFuture;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x0008BE24 File Offset: 0x0008A024
		public bool IsInFinalizingState
		{
			get
			{
				return this._finalizingStateStartCampaignTime.IsPast;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x0008BE34 File Offset: 0x0008A034
		public bool IsReadyToBeFinalized
		{
			get
			{
				return (this._finalizingStateStartCampaignTime + NavalDLCManager.Instance.GameModels.MapStormModel.GetFinalizingStateDurationOfStorm(this)).IsPast;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x0008BE69 File Offset: 0x0008A069
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x0008BE71 File Offset: 0x0008A071
		public bool IsVisuallyDirty { get; private set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x0008BE7A File Offset: 0x0008A07A
		public float EffectRadius
		{
			get
			{
				return NavalDLCManager.Instance.GameModels.MapStormModel.GetEffectRadiusOfStorm(this);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06001317 RID: 4887 RVA: 0x0008BE91 File Offset: 0x0008A091
		public float EyeRadius
		{
			get
			{
				return NavalDLCManager.Instance.GameModels.MapStormModel.GetEyeRadiusOfStorm(this);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0008BEA8 File Offset: 0x0008A0A8
		public Storm(Vec2 initialPosition, Storm.StormTypes stormType)
		{
			this.StormType = stormType;
			this.CurrentPosition = initialPosition;
			this.Intensity = 0.5f;
			this._speed = NavalDLCManager.Instance.GameModels.MapStormModel.GetSpeedOfStorm(this);
			this._developingStateFinishCampaignTime = CampaignTime.Now + NavalDLCManager.Instance.GameModels.MapStormModel.GetDevelopingStateDurationOfStorm(this);
			CampaignTime g;
			CampaignTime campaignTime;
			NavalDLCManager.Instance.GameModels.MapStormModel.GetStormLifeSpan(out g, out campaignTime);
			CampaignTime g2 = g + CampaignTime.Days((float)MBRandom.RandomInt(0, (int)campaignTime.ToDays));
			this._finalizingStateStartCampaignTime = this._developingStateFinishCampaignTime + g2;
			this.ChangeMoveDirection();
			this.SetVisualDirty();
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0008BF71 File Offset: 0x0008A171
		public void ForceDeactivate()
		{
			this._finalizingStateStartCampaignTime = CampaignTime.Now;
			this.SetVisualDirty();
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0008BF84 File Offset: 0x0008A184
		public void SetVisualDirty()
		{
			this.IsVisuallyDirty = true;
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0008BF8D File Offset: 0x0008A18D
		public void OnVisualUpdated()
		{
			this.IsVisuallyDirty = false;
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0008BF98 File Offset: 0x0008A198
		public bool HasWetWeatherEffectAtPosition(Vec2 pos)
		{
			if (this.CurrentPosition.DistanceSquared(pos) < this.EffectRadius * this.EffectRadius * 1.2f)
			{
				return true;
			}
			int num = Math.Min(this._nextUpdatePreviousDataArrayIndex, 6);
			for (int i = 0; i < num; i++)
			{
				Storm.PreviousData previousData = this._previousPositionsAndRadius[i];
				if (previousData.Position.DistanceSquared(pos) < previousData.EffectRadius * previousData.EffectRadius * 1.2f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0008C018 File Offset: 0x0008A218
		public void HourlyTick()
		{
			if (this.IsActive && this._nextUpdateTime.IsPast)
			{
				this._previousPositionsAndRadius[this._nextUpdatePreviousDataArrayIndex] = new Storm.PreviousData(this.CurrentPosition, this.EffectRadius);
				this._nextUpdatePreviousDataArrayIndex = (this._nextUpdatePreviousDataArrayIndex + 1) % this._previousPositionsAndRadius.Length;
				this._nextUpdateTime = CampaignTime.HoursFromNow(4f);
			}
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0008C084 File Offset: 0x0008A284
		public void Tick(float dt)
		{
			if (this.IsActive && !NavalDLCManager.Instance.StormManager.DebugVisualsStopped)
			{
				this._currentMoveDirection = Vec2.Lerp(this._currentMoveDirection, this._desiredMoveDirection, dt);
				this.CurrentPosition += this._currentMoveDirection * dt * this._speed;
			}
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0008C0EA File Offset: 0x0008A2EA
		public void OnAfterLoad()
		{
			this._speed = NavalDLCManager.Instance.GameModels.MapStormModel.GetSpeedOfStorm(this);
			this.SetVisualDirty();
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0008C110 File Offset: 0x0008A310
		public void ChangeMoveDirection()
		{
			this._desiredMoveDirection = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(new CampaignVec2(this.CurrentPosition, false));
			float num = MBRandom.RandomFloatNormal * 30f;
			this._desiredMoveDirection.RotateCCW(num * 0.017453292f);
			this._desiredMoveDirection.Normalize();
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0008C170 File Offset: 0x0008A370
		private bool IsPositionOutOfMapBoundary(Vec2 position)
		{
			Vec2 vec;
			Vec2 vec2;
			float num;
			Campaign.Current.MapSceneWrapper.GetMapBorders(out vec, out vec2, out num);
			return position.X < vec.X || position.X > vec2.X || position.Y < vec.Y || position.Y > vec2.Y;
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0008C1D8 File Offset: 0x0008A3D8
		[Conditional("DEBUG")]
		private void DebugVisualTick()
		{
			if (NavalDLCManager.Instance.StormManager.DebugVisualsEnabled)
			{
				bool isActive = this.IsActive;
				new Vec3(this.CurrentPosition, 5f, -1f);
				Storm.PreviousData[] previousPositionsAndRadius = this._previousPositionsAndRadius;
				for (int i = 0; i < previousPositionsAndRadius.Length; i++)
				{
				}
			}
		}

		// Token: 0x04000ADE RID: 2782
		private const int PreviousPositionsCount = 6;

		// Token: 0x04000ADF RID: 2783
		private const int LastPositionUpdatePeriodInHours = 4;

		// Token: 0x04000AE0 RID: 2784
		[SaveableField(10)]
		private Vec2 _currentPosition;

		// Token: 0x04000AE1 RID: 2785
		[SaveableField(100)]
		private Storm.PreviousData[] _previousPositionsAndRadius = new Storm.PreviousData[6];

		// Token: 0x04000AE2 RID: 2786
		[SaveableField(120)]
		private int _nextUpdatePreviousDataArrayIndex;

		// Token: 0x04000AE3 RID: 2787
		[SaveableField(130)]
		private CampaignTime _nextUpdateTime;

		// Token: 0x04000AE4 RID: 2788
		[SaveableField(20)]
		public readonly Storm.StormTypes StormType;

		// Token: 0x04000AE5 RID: 2789
		[SaveableField(30)]
		private float _intensity;

		// Token: 0x04000AE6 RID: 2790
		private float _speed;

		// Token: 0x04000AE7 RID: 2791
		[SaveableField(50)]
		private CampaignTime _developingStateFinishCampaignTime;

		// Token: 0x04000AE8 RID: 2792
		[SaveableField(60)]
		private CampaignTime _finalizingStateStartCampaignTime;

		// Token: 0x04000AE9 RID: 2793
		[SaveableField(80)]
		private Vec2 _desiredMoveDirection;

		// Token: 0x04000AEA RID: 2794
		[SaveableField(90)]
		private Vec2 _currentMoveDirection;

		// Token: 0x02000283 RID: 643
		public enum StormTypes
		{
			// Token: 0x0400114B RID: 4427
			Storm,
			// Token: 0x0400114C RID: 4428
			ThunderStorm,
			// Token: 0x0400114D RID: 4429
			Hurricane
		}

		// Token: 0x02000284 RID: 644
		public struct PreviousData : ISavedStruct
		{
			// Token: 0x17000425 RID: 1061
			// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x000C1C80 File Offset: 0x000BFE80
			public static Storm.PreviousData Invalid
			{
				get
				{
					return new Storm.PreviousData(Vec2.Invalid, -1f);
				}
			}

			// Token: 0x06001CC4 RID: 7364 RVA: 0x000C1C91 File Offset: 0x000BFE91
			public PreviousData(Vec2 position, float effectRadius)
			{
				this.Position = position;
				this.EffectRadius = effectRadius;
			}

			// Token: 0x06001CC5 RID: 7365 RVA: 0x000C1CA1 File Offset: 0x000BFEA1
			public bool IsDefault()
			{
				return this.Position == Vec2.Zero && this.EffectRadius == 0f;
			}

			// Token: 0x06001CC6 RID: 7366 RVA: 0x000C1CC4 File Offset: 0x000BFEC4
			public override string ToString()
			{
				return this.Position.ToString() + ": " + this.EffectRadius;
			}

			// Token: 0x0400114E RID: 4430
			[SaveableField(10)]
			public Vec2 Position;

			// Token: 0x0400114F RID: 4431
			[SaveableField(20)]
			public float EffectRadius;
		}
	}
}
