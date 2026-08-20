using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000E1 RID: 225
	public class MissionLeaveBarSliderWidget : SliderWidget
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00020951 File Offset: 0x0001EB51
		private float CurrentAlpha
		{
			get
			{
				return base.ReadOnlyBrush.GlobalAlphaFactor;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0002095E File Offset: 0x0001EB5E
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x00020966 File Offset: 0x0001EB66
		public float FadeInMultiplier { get; set; } = 1f;

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0002096F File Offset: 0x0001EB6F
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x00020977 File Offset: 0x0001EB77
		public float FadeOutMultiplier { get; set; } = 1f;

		// Token: 0x06000BAB RID: 2987 RVA: 0x00020980 File Offset: 0x0001EB80
		public MissionLeaveBarSliderWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000209A0 File Offset: 0x0001EBA0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.SetGlobalAlphaRecursively(0f);
				this._initialized = true;
			}
			float num = (base.ValueFloat > 0f) ? this.FadeInMultiplier : this.FadeOutMultiplier;
			float end = (float)((base.ValueFloat > 0f) ? 1 : 0);
			float alphaFactor = Mathf.Clamp(Mathf.Lerp(this.CurrentAlpha, end, num * 0.2f), 0f, 1f);
			this.SetGlobalAlphaRecursively(alphaFactor);
		}

		// Token: 0x04000540 RID: 1344
		private bool _initialized;
	}
}
