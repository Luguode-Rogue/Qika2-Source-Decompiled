using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000E4 RID: 228
	public class TakenDamageItemBrushWidget : BrushWidget
	{
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00020D2A File Offset: 0x0001EF2A
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x00020D32 File Offset: 0x0001EF32
		public float VerticalWidth { get; set; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00020D3B File Offset: 0x0001EF3B
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x00020D43 File Offset: 0x0001EF43
		public float VerticalHeight { get; set; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00020D4C File Offset: 0x0001EF4C
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00020D54 File Offset: 0x0001EF54
		public float HorizontalWidth { get; set; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00020D5D File Offset: 0x0001EF5D
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x00020D65 File Offset: 0x0001EF65
		public float HorizontalHeight { get; set; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00020D6E File Offset: 0x0001EF6E
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00020D76 File Offset: 0x0001EF76
		public float RangedOnScreenStayTime { get; set; } = 0.3f;

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00020D7F File Offset: 0x0001EF7F
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00020D87 File Offset: 0x0001EF87
		public float MeleeOnScreenStayTime { get; set; } = 1f;

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00020D90 File Offset: 0x0001EF90
		public TakenDamageItemBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00020DB0 File Offset: 0x0001EFB0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.RegisterBrushStatesOfWidget();
				this._initialized = true;
				if (!this.IsRanged)
				{
					float num = (float)this.DamageAmount / 70f;
					num = MathF.Clamp(num, 0f, 1f);
					base.AlphaFactor = MathF.Lerp(0.3f, 1f, num, 1E-05f);
				}
			}
			this.UpdateAlpha(dt);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00020E24 File Offset: 0x0001F024
		private void UpdateAlpha(float dt)
		{
			if (base.AlphaFactor < 0.01f)
			{
				base.EventFired("OnRemove", Array.Empty<object>());
			}
			float num = this.IsRanged ? this.RangedOnScreenStayTime : this.MeleeOnScreenStayTime;
			this.SetGlobalAlphaRecursively(MathF.Lerp(base.AlphaFactor, 0f, dt / num, 1E-05f));
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00020E83 File Offset: 0x0001F083
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			if (base.AlphaFactor > 0f)
			{
				base.OnRender(twoDimensionContext, drawContext);
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00020E9A File Offset: 0x0001F09A
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00020EA2 File Offset: 0x0001F0A2
		[DataSourceProperty]
		public int DamageAmount
		{
			get
			{
				return this._damageAmount;
			}
			set
			{
				if (this._damageAmount != value)
				{
					this._damageAmount = value;
					base.OnPropertyChanged(value, "DamageAmount");
				}
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00020EC0 File Offset: 0x0001F0C0
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		[DataSourceProperty]
		public bool IsBehind
		{
			get
			{
				return this._isBehind;
			}
			set
			{
				if (this._isBehind != value)
				{
					this._isBehind = value;
					base.OnPropertyChanged(value, "IsBehind");
				}
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00020EE6 File Offset: 0x0001F0E6
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00020EEE File Offset: 0x0001F0EE
		[DataSourceProperty]
		public bool IsRanged
		{
			get
			{
				return this._isRanged;
			}
			set
			{
				if (this._isRanged != value)
				{
					this._isRanged = value;
					base.OnPropertyChanged(value, "IsRanged");
				}
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00020F0C File Offset: 0x0001F10C
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00020F14 File Offset: 0x0001F114
		[DataSourceProperty]
		public Vec2 ScreenPosOfAffectorAgent
		{
			get
			{
				return this._screenPosOfAffectorAgent;
			}
			set
			{
				if (this._screenPosOfAffectorAgent != value)
				{
					this._screenPosOfAffectorAgent = value;
					base.OnPropertyChanged(value, "ScreenPosOfAffectorAgent");
				}
			}
		}

		// Token: 0x04000552 RID: 1362
		private bool _initialized;

		// Token: 0x04000559 RID: 1369
		private int _damageAmount;

		// Token: 0x0400055A RID: 1370
		private Vec2 _screenPosOfAffectorAgent;

		// Token: 0x0400055B RID: 1371
		private bool _isBehind;

		// Token: 0x0400055C RID: 1372
		private bool _isRanged;
	}
}
