using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000093 RID: 147
	public class MultiplayerScoreboardScreenWidget : Widget
	{
		// Token: 0x0600080C RID: 2060 RVA: 0x000177F7 File Offset: 0x000159F7
		public MultiplayerScoreboardScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00017800 File Offset: 0x00015A00
		private void UpdateSidesList()
		{
			if (this.SidesList == null)
			{
				return;
			}
			base.SuggestedWidth = (float)(this.IsSingleSide ? this.SingleColumnedWidth : this.DoubleColumnedWidth);
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00017828 File Offset: 0x00015A28
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x00017830 File Offset: 0x00015A30
		[DataSourceProperty]
		public bool IsSingleSide
		{
			get
			{
				return this._isSingleSide;
			}
			set
			{
				if (value != this._isSingleSide)
				{
					this._isSingleSide = value;
					base.OnPropertyChanged(value, "IsSingleSide");
					this.UpdateSidesList();
				}
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00017854 File Offset: 0x00015A54
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x0001785C File Offset: 0x00015A5C
		[DataSourceProperty]
		public int SingleColumnedWidth
		{
			get
			{
				return this._singleColumnedWidth;
			}
			set
			{
				if (value != this._singleColumnedWidth)
				{
					this._singleColumnedWidth = value;
					base.OnPropertyChanged(value, "SingleColumnedWidth");
				}
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0001787A File Offset: 0x00015A7A
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x00017882 File Offset: 0x00015A82
		[DataSourceProperty]
		public int DoubleColumnedWidth
		{
			get
			{
				return this._doubleColumnedWidth;
			}
			set
			{
				if (value != this._doubleColumnedWidth)
				{
					this._doubleColumnedWidth = value;
					base.OnPropertyChanged(value, "DoubleColumnedWidth");
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x000178A0 File Offset: 0x00015AA0
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x000178A8 File Offset: 0x00015AA8
		[DataSourceProperty]
		public ListPanel SidesList
		{
			get
			{
				return this._sidesList;
			}
			set
			{
				if (value != this._sidesList)
				{
					this._sidesList = value;
					base.OnPropertyChanged<ListPanel>(value, "SidesList");
					this.UpdateSidesList();
				}
			}
		}

		// Token: 0x04000394 RID: 916
		private bool _isSingleSide;

		// Token: 0x04000395 RID: 917
		private int _singleColumnedWidth;

		// Token: 0x04000396 RID: 918
		private int _doubleColumnedWidth;

		// Token: 0x04000397 RID: 919
		private ListPanel _sidesList;
	}
}
