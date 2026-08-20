using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000CE RID: 206
	public class MultiplayerClassLoadoutTroopInfoBrushWidget : BrushWidget
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x0001E2E8 File Offset: 0x0001C4E8
		public MultiplayerClassLoadoutTroopInfoBrushWidget(UIContext context) : base(context)
		{
			this.SetAlpha(this.DefaultAlpha);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0001E308 File Offset: 0x0001C508
		protected override void OnHoverBegin()
		{
			base.OnHoverBegin();
			this.SetAlpha(1f);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0001E31B File Offset: 0x0001C51B
		protected override void OnHoverEnd()
		{
			base.OnHoverEnd();
			this.SetAlpha(this.DefaultAlpha);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0001E32F File Offset: 0x0001C52F
		public override void OnBrushChanged()
		{
			base.OnBrushChanged();
			this.SetAlpha(this.DefaultAlpha);
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0001E343 File Offset: 0x0001C543
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x0001E34B File Offset: 0x0001C54B
		[Editor(false)]
		public float DefaultAlpha
		{
			get
			{
				return this._defaultAlpha;
			}
			set
			{
				if (value != this._defaultAlpha)
				{
					this._defaultAlpha = value;
					base.OnPropertyChanged(value, "DefaultAlpha");
				}
			}
		}

		// Token: 0x040004E3 RID: 1251
		private float _defaultAlpha = 0.7f;
	}
}
