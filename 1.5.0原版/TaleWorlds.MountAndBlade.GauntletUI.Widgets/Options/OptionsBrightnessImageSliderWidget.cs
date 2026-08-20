using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Options
{
	// Token: 0x02000076 RID: 118
	public class OptionsBrightnessImageSliderWidget : SliderWidget
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00012E9C File Offset: 0x0001109C
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00012EA4 File Offset: 0x000110A4
		public bool IsMax { get; set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00012EAD File Offset: 0x000110AD
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x00012EB5 File Offset: 0x000110B5
		public Widget ImageWidget { get; set; }

		// Token: 0x06000661 RID: 1633 RVA: 0x00012EBE File Offset: 0x000110BE
		public OptionsBrightnessImageSliderWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00012EC8 File Offset: 0x000110C8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._isInitialized)
			{
				float value;
				if (this.IsMax)
				{
					value = (float)(base.ValueInt - 1) * 0.003f + 1f;
				}
				else
				{
					value = (float)(base.ValueInt + 1) * 0.003f;
				}
				this.SetColorOfImage(MBMath.ClampFloat(value, 0f, 1f));
				this._isInitialized = true;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00012F38 File Offset: 0x00011138
		protected override void OnValueFloatChanged(float value)
		{
			base.OnValueFloatChanged(value);
			float value2;
			if (this.IsMax)
			{
				value2 = (value - 1f) * 0.003f + 1f;
			}
			else
			{
				value2 = (value + 1f) * 0.003f;
			}
			this.SetColorOfImage(MBMath.ClampFloat(value2, 0f, 1f));
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00012F94 File Offset: 0x00011194
		private void SetColorOfImage(float value)
		{
			this.ImageWidget.Color = new Color(value, value, value, 1f);
		}

		// Token: 0x040002BA RID: 698
		private bool _isInitialized;
	}
}
