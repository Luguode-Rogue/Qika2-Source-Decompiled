using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000CD RID: 205
	public class MultiplayerClassLoadoutTroopCardBrushWidget : BrushWidget
	{
		// Token: 0x06000AB1 RID: 2737 RVA: 0x0001E1BE File Offset: 0x0001C3BE
		public MultiplayerClassLoadoutTroopCardBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		private void OnCultureIDUpdated()
		{
			if (this.CultureID != null)
			{
				this.SetState(this.CultureID);
				BrushWidget border = this.Border;
				if (border != null)
				{
					border.SetState(this.CultureID);
				}
				BrushWidget classBorder = this.ClassBorder;
				if (classBorder != null)
				{
					classBorder.SetState(this.CultureID);
				}
				BrushWidget classFrame = this.ClassFrame;
				if (classFrame == null)
				{
					return;
				}
				classFrame.SetState(this.CultureID);
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0001E22D File Offset: 0x0001C42D
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0001E235 File Offset: 0x0001C435
		[Editor(false)]
		public string CultureID
		{
			get
			{
				return this._cultureID;
			}
			set
			{
				if (value != this._cultureID)
				{
					this._cultureID = value;
					base.OnPropertyChanged<string>(value, "CultureID");
					this.OnCultureIDUpdated();
				}
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0001E25E File Offset: 0x0001C45E
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x0001E266 File Offset: 0x0001C466
		[Editor(false)]
		public BrushWidget Border
		{
			get
			{
				return this._border;
			}
			set
			{
				if (value != this._border)
				{
					this._border = value;
					base.OnPropertyChanged<BrushWidget>(value, "Border");
					this.OnCultureIDUpdated();
				}
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0001E28A File Offset: 0x0001C48A
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x0001E292 File Offset: 0x0001C492
		[Editor(false)]
		public BrushWidget ClassBorder
		{
			get
			{
				return this._classBorder;
			}
			set
			{
				if (value != this._classBorder)
				{
					this._classBorder = value;
					base.OnPropertyChanged<BrushWidget>(value, "ClassBorder");
					this.OnCultureIDUpdated();
				}
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0001E2B6 File Offset: 0x0001C4B6
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x0001E2BE File Offset: 0x0001C4BE
		[Editor(false)]
		public BrushWidget ClassFrame
		{
			get
			{
				return this._classFrame;
			}
			set
			{
				if (value != this._classFrame)
				{
					this._classFrame = value;
					base.OnPropertyChanged<BrushWidget>(value, "ClassFrame");
					base.OnPropertyChanged<BrushWidget>(value, "ClassFrame");
				}
			}
		}

		// Token: 0x040004DF RID: 1247
		private string _cultureID;

		// Token: 0x040004E0 RID: 1248
		private BrushWidget _border;

		// Token: 0x040004E1 RID: 1249
		private BrushWidget _classBorder;

		// Token: 0x040004E2 RID: 1250
		private BrushWidget _classFrame;
	}
}
