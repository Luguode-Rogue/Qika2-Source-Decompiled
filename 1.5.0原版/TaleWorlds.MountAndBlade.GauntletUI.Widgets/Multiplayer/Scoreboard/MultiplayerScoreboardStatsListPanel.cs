using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000095 RID: 149
	public class MultiplayerScoreboardStatsListPanel : ListPanel
	{
		// Token: 0x06000823 RID: 2083 RVA: 0x00017A28 File Offset: 0x00015C28
		public MultiplayerScoreboardStatsListPanel(UIContext context) : base(context)
		{
			this._nameColumnItemDescription = new ContainerItemDescription
			{
				WidgetId = "name"
			};
			this._scoreColumnItemDescription = new ContainerItemDescription
			{
				WidgetId = "score"
			};
			this._soldiersColumnItemDescription = new ContainerItemDescription
			{
				WidgetId = "soldiers"
			};
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00017A9F File Offset: 0x00015C9F
		private void NameColumnWidthRatioUpdated()
		{
			this._nameColumnItemDescription.WidthStretchRatio = this.NameColumnWidthRatio;
			base.AddItemDescription(this._nameColumnItemDescription);
			base.SetMeasureAndLayoutDirty();
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00017AC4 File Offset: 0x00015CC4
		private void ScoreColumnWidthRatioUpdated()
		{
			this._scoreColumnItemDescription.WidthStretchRatio = this.ScoreColumnWidthRatio;
			base.AddItemDescription(this._scoreColumnItemDescription);
			base.SetMeasureAndLayoutDirty();
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00017AE9 File Offset: 0x00015CE9
		private void SoldiersColumnWidthRatioUpdated()
		{
			this._soldiersColumnItemDescription.WidthStretchRatio = this.SoldiersColumnWidthRatio;
			base.AddItemDescription(this._soldiersColumnItemDescription);
			base.SetMeasureAndLayoutDirty();
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00017B0E File Offset: 0x00015D0E
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x00017B16 File Offset: 0x00015D16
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
					this.NameColumnWidthRatioUpdated();
				}
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00017B3A File Offset: 0x00015D3A
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x00017B42 File Offset: 0x00015D42
		public float ScoreColumnWidthRatio
		{
			get
			{
				return this._scoreColumnWidthRatio;
			}
			set
			{
				if (value != this._scoreColumnWidthRatio)
				{
					this._scoreColumnWidthRatio = value;
					base.OnPropertyChanged(value, "ScoreColumnWidthRatio");
					this.ScoreColumnWidthRatioUpdated();
				}
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00017B66 File Offset: 0x00015D66
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00017B6E File Offset: 0x00015D6E
		public float SoldiersColumnWidthRatio
		{
			get
			{
				return this._soldiersColumnWidthRatio;
			}
			set
			{
				if (value != this._soldiersColumnWidthRatio)
				{
					this._soldiersColumnWidthRatio = value;
					base.OnPropertyChanged(value, "SoldiersColumnWidthRatio");
					this.SoldiersColumnWidthRatioUpdated();
				}
			}
		}

		// Token: 0x0400039E RID: 926
		private ContainerItemDescription _nameColumnItemDescription;

		// Token: 0x0400039F RID: 927
		private ContainerItemDescription _scoreColumnItemDescription;

		// Token: 0x040003A0 RID: 928
		private ContainerItemDescription _soldiersColumnItemDescription;

		// Token: 0x040003A1 RID: 929
		private const string _nameColumnWidgetID = "name";

		// Token: 0x040003A2 RID: 930
		private const string _scoreColumnWidgetID = "score";

		// Token: 0x040003A3 RID: 931
		private const string _soldiersColumnWidgetID = "soldiers";

		// Token: 0x040003A4 RID: 932
		private float _nameColumnWidthRatio = 1f;

		// Token: 0x040003A5 RID: 933
		private float _scoreColumnWidthRatio = 1f;

		// Token: 0x040003A6 RID: 934
		private float _soldiersColumnWidthRatio = 1f;
	}
}
