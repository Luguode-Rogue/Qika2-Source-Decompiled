using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x0200015A RID: 346
	public class EncyclopediaListItemButtonWidget : ButtonWidget
	{
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x00032C0E File Offset: 0x00030E0E
		// (set) Token: 0x0600125F RID: 4703 RVA: 0x00032C16 File Offset: 0x00030E16
		public TextWidget ListItemNameTextWidget { get; set; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00032C1F File Offset: 0x00030E1F
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x00032C27 File Offset: 0x00030E27
		public TextWidget ListComparedValueTextWidget { get; set; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00032C30 File Offset: 0x00030E30
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x00032C38 File Offset: 0x00030E38
		public Brush InfoAvailableItemNameBrush { get; set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x00032C41 File Offset: 0x00030E41
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x00032C49 File Offset: 0x00030E49
		public Brush InfoUnvailableItemNameBrush { get; set; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x00032C52 File Offset: 0x00030E52
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x00032C5A File Offset: 0x00030E5A
		public bool IsInfoAvailable { get; set; }

		// Token: 0x06001268 RID: 4712 RVA: 0x00032C63 File Offset: 0x00030E63
		public EncyclopediaListItemButtonWidget(UIContext context) : base(context)
		{
			base.EventManager.AddLateUpdateAction(this, new Action<float>(this.OnThisLateUpdate), 1);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00032C88 File Offset: 0x00030E88
		public void OnThisLateUpdate(float dt)
		{
			this.ListItemNameTextWidget.Brush = (this.IsInfoAvailable ? this.InfoAvailableItemNameBrush : this.InfoUnvailableItemNameBrush);
			this.ListComparedValueTextWidget.Brush = (this.IsInfoAvailable ? this.InfoAvailableItemNameBrush : this.InfoUnvailableItemNameBrush);
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x00032CD7 File Offset: 0x00030ED7
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x00032CDF File Offset: 0x00030EDF
		[Editor(false)]
		public string ListItemId
		{
			get
			{
				return this._listItemId;
			}
			set
			{
				if (this._listItemId != value)
				{
					this._listItemId = value;
					base.OnPropertyChanged<string>(value, "ListItemId");
				}
			}
		}

		// Token: 0x0400085C RID: 2140
		private string _listItemId;
	}
}
