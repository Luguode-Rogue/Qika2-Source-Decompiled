using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000094 RID: 148
	public class MultiplayerScoreboardSideWidget : Widget
	{
		// Token: 0x06000816 RID: 2070 RVA: 0x000178CC File Offset: 0x00015ACC
		public MultiplayerScoreboardSideWidget(UIContext context) : base(context)
		{
			this._nameColumnItemDescription = new ContainerItemDescription();
			this._nameColumnItemDescription.WidgetIndex = 3;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x000178F7 File Offset: 0x00015AF7
		private void AvatarColumnWidthRatioUpdated()
		{
			if (this.TitlesListPanel == null)
			{
				return;
			}
			this._nameColumnItemDescription.WidthStretchRatio = this.NameColumnWidthRatio;
			this.TitlesListPanel.AddItemDescription(this._nameColumnItemDescription);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00017924 File Offset: 0x00015B24
		private void UpdateBackgroundColors()
		{
			if (string.IsNullOrEmpty(this.CultureId))
			{
				return;
			}
			base.Color = this.CultureColor;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00017940 File Offset: 0x00015B40
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00017948 File Offset: 0x00015B48
		public Color CultureColor
		{
			get
			{
				return this._cultureColor;
			}
			set
			{
				if (value != this._cultureColor)
				{
					this._cultureColor = value;
					base.OnPropertyChanged(value, "CultureColor");
					this.UpdateBackgroundColors();
				}
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00017971 File Offset: 0x00015B71
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00017979 File Offset: 0x00015B79
		public string CultureId
		{
			get
			{
				return this._cultureId;
			}
			set
			{
				if (value != this._cultureId)
				{
					this._cultureId = value;
					base.OnPropertyChanged<string>(value, "CultureId");
					this.UpdateBackgroundColors();
				}
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x000179A2 File Offset: 0x00015BA2
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x000179AA File Offset: 0x00015BAA
		public bool UseSecondary
		{
			get
			{
				return this._useSecondary;
			}
			set
			{
				if (value != this._useSecondary)
				{
					this._useSecondary = value;
					base.OnPropertyChanged(value, "UseSecondary");
					this.UpdateBackgroundColors();
				}
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x000179CE File Offset: 0x00015BCE
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x000179D6 File Offset: 0x00015BD6
		public float NameColumnWidthRatio
		{
			get
			{
				return this._nameColumnWidthRatio;
			}
			set
			{
				if (value != this._nameColumnWidthRatio)
				{
					this._nameColumnWidthRatio = value;
					base.OnPropertyChanged(value, "NameColumnWidthRatio");
					this.AvatarColumnWidthRatioUpdated();
				}
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x000179FA File Offset: 0x00015BFA
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x00017A02 File Offset: 0x00015C02
		public ListPanel TitlesListPanel
		{
			get
			{
				return this._titlesListPanel;
			}
			set
			{
				if (value != this._titlesListPanel)
				{
					this._titlesListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "TitlesListPanel");
					this.AvatarColumnWidthRatioUpdated();
				}
			}
		}

		// Token: 0x04000398 RID: 920
		private ContainerItemDescription _nameColumnItemDescription;

		// Token: 0x04000399 RID: 921
		private float _nameColumnWidthRatio = 1f;

		// Token: 0x0400039A RID: 922
		private ListPanel _titlesListPanel;

		// Token: 0x0400039B RID: 923
		private string _cultureId;

		// Token: 0x0400039C RID: 924
		private Color _cultureColor;

		// Token: 0x0400039D RID: 925
		private bool _useSecondary;
	}
}
