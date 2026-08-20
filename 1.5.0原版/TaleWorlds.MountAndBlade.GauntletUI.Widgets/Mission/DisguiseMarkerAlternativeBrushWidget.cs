using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000DC RID: 220
	public class DisguiseMarkerAlternativeBrushWidget : BrushWidget
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0001FB0D File Offset: 0x0001DD0D
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0001FB15 File Offset: 0x0001DD15
		public Widget BackgroundGlowWidget { get; set; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0001FB1E File Offset: 0x0001DD1E
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x0001FB26 File Offset: 0x0001DD26
		public Widget FrameWidget { get; set; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0001FB2F File Offset: 0x0001DD2F
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x0001FB37 File Offset: 0x0001DD37
		public Widget FillBarWidget { get; set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0001FB40 File Offset: 0x0001DD40
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x0001FB48 File Offset: 0x0001DD48
		public float AlarmedHeight { get; set; } = 40f;

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0001FB51 File Offset: 0x0001DD51
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x0001FB59 File Offset: 0x0001DD59
		public float DefaultHeight { get; set; } = 20f;

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0001FB62 File Offset: 0x0001DD62
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x0001FB6A File Offset: 0x0001DD6A
		public Vec2 Position { get; set; }

		// Token: 0x06000B57 RID: 2903 RVA: 0x0001FB73 File Offset: 0x0001DD73
		public DisguiseMarkerAlternativeBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0001FB94 File Offset: 0x0001DD94
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			base.ScaledPositionYOffset = this.Position.y - base.Size.Y / 2f;
			base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
			bool flag = !string.IsNullOrEmpty(this.AlarmState) && (float)this.AlarmProgress > 0f;
			base.SuggestedHeight = MathF.Lerp(base.SuggestedHeight, flag ? this.AlarmedHeight : this.DefaultHeight, dt * 5f, 1E-05f);
			base.SuggestedWidth = MathF.Lerp(base.SuggestedWidth, (float)(flag ? 38 : 32), dt * 5f, 1E-05f);
			if (!string.IsNullOrEmpty(this.OffenseTypeIdentifier))
			{
				Widget backgroundGlowWidget = this.BackgroundGlowWidget;
				if (backgroundGlowWidget != null)
				{
					backgroundGlowWidget.SetState(this.OffenseTypeIdentifier);
				}
			}
			if (!string.IsNullOrEmpty(this.AlarmState))
			{
				Widget fillBarWidget = this.FillBarWidget;
				if (fillBarWidget == null)
				{
					return;
				}
				fillBarWidget.SetState(this.AlarmState);
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0001FCA9 File Offset: 0x0001DEA9
		private void UpdateState()
		{
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0001FCAB File Offset: 0x0001DEAB
		private void UpdateAlarmState()
		{
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0001FCAD File Offset: 0x0001DEAD
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x0001FCB5 File Offset: 0x0001DEB5
		public int AlarmProgress
		{
			get
			{
				return this._alarmProgress;
			}
			set
			{
				if (value != this._alarmProgress)
				{
					this._alarmProgress = value;
					base.OnPropertyChanged(value, "AlarmProgress");
				}
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0001FCD3 File Offset: 0x0001DED3
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x0001FCDB File Offset: 0x0001DEDB
		public string AlarmState
		{
			get
			{
				return this._alarmState;
			}
			set
			{
				if (value != this._alarmState)
				{
					this._alarmState = value;
					base.OnPropertyChanged<string>(value, "AlarmState");
					this.UpdateAlarmState();
				}
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0001FD04 File Offset: 0x0001DF04
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		public string OffenseTypeIdentifier
		{
			get
			{
				return this._offenseTypeIdentifier;
			}
			set
			{
				if (value != this._offenseTypeIdentifier)
				{
					this._offenseTypeIdentifier = value;
					base.OnPropertyChanged<string>(value, "OffenseTypeIdentifier");
					this.UpdateState();
				}
			}
		}

		// Token: 0x04000520 RID: 1312
		private int _alarmProgress;

		// Token: 0x04000521 RID: 1313
		private string _alarmState;

		// Token: 0x04000522 RID: 1314
		private string _offenseTypeIdentifier;
	}
}
