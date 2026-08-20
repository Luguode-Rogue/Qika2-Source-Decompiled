using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000096 RID: 150
	public class MultiplayerScoreboardStatsParentWidget : Widget
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00017B92 File Offset: 0x00015D92
		public MultiplayerScoreboardStatsParentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00017B9C File Offset: 0x00015D9C
		private void RefreshActiveState()
		{
			float alphaFactor = this.IsActive ? this.ActiveAlpha : this.InactiveAlpha;
			List<Widget> allChildrenRecursive = base.GetAllChildrenRecursive(null);
			for (int i = 0; i < allChildrenRecursive.Count; i++)
			{
				RichTextWidget widget;
				TextWidget widget2;
				if ((widget = (allChildrenRecursive[i] as RichTextWidget)) != null)
				{
					widget.SetAlpha(alphaFactor);
				}
				else if ((widget2 = (allChildrenRecursive[i] as TextWidget)) != null)
				{
					widget2.SetAlpha(alphaFactor);
				}
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00017C0B File Offset: 0x00015E0B
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x00017C13 File Offset: 0x00015E13
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (value != this._isActive)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
					this.RefreshActiveState();
				}
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00017C37 File Offset: 0x00015E37
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00017C42 File Offset: 0x00015E42
		public bool IsInactive
		{
			get
			{
				return !this.IsActive;
			}
			set
			{
				if (value == this.IsActive)
				{
					this.IsActive = !value;
					base.OnPropertyChanged(value, "IsInactive");
				}
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00017C63 File Offset: 0x00015E63
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x00017C6B File Offset: 0x00015E6B
		public float ActiveAlpha
		{
			get
			{
				return this._activeAlpha;
			}
			set
			{
				if (value != this._activeAlpha)
				{
					this._activeAlpha = value;
					base.OnPropertyChanged(value, "ActiveAlpha");
				}
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00017C89 File Offset: 0x00015E89
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x00017C91 File Offset: 0x00015E91
		public float InactiveAlpha
		{
			get
			{
				return this._inactiveAlpha;
			}
			set
			{
				if (value != this._inactiveAlpha)
				{
					this._inactiveAlpha = value;
					base.OnPropertyChanged(value, "InactiveAlpha");
				}
			}
		}

		// Token: 0x040003A7 RID: 935
		private bool _isActive;

		// Token: 0x040003A8 RID: 936
		private float _activeAlpha;

		// Token: 0x040003A9 RID: 937
		private float _inactiveAlpha;
	}
}
