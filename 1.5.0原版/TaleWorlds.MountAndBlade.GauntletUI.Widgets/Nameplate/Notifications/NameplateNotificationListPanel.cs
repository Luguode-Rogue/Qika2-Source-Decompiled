using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate.Notifications
{
	// Token: 0x02000084 RID: 132
	public class NameplateNotificationListPanel : ListPanel
	{
		// Token: 0x06000781 RID: 1921 RVA: 0x00016193 File Offset: 0x00014393
		public NameplateNotificationListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000161C4 File Offset: 0x000143C4
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._isFirstFrame)
			{
				switch (this.RelationType)
				{
				case -1:
					this.RelationVisualWidget.Color = NameplateNotificationListPanel.NegativeRelationColor;
					break;
				case 0:
					this.RelationVisualWidget.Color = NameplateNotificationListPanel.NeutralRelationColor;
					break;
				case 1:
					this.RelationVisualWidget.Color = NameplateNotificationListPanel.PositiveRelationColor;
					break;
				}
				this._isFirstFrame = false;
			}
			this._totalDt += dt;
			if (base.AlphaFactor <= 0f || this._totalDt > this._stayAmount + this._fadeTime)
			{
				base.EventFired("OnRemove", Array.Empty<object>());
				return;
			}
			if (this._totalDt > this._stayAmount)
			{
				float alphaFactor = 1f - (this._totalDt - this._stayAmount) / this._fadeTime;
				this.SetGlobalAlphaRecursively(alphaFactor);
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x000162A9 File Offset: 0x000144A9
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x000162B1 File Offset: 0x000144B1
		public Widget RelationVisualWidget
		{
			get
			{
				return this._relationVisualWidget;
			}
			set
			{
				if (this._relationVisualWidget != value)
				{
					this._relationVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "RelationVisualWidget");
				}
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x000162CF File Offset: 0x000144CF
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x000162D7 File Offset: 0x000144D7
		public int RelationType
		{
			get
			{
				return this._relationType;
			}
			set
			{
				if (this._relationType != value)
				{
					this._relationType = value;
					base.OnPropertyChanged(value, "RelationType");
				}
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x000162F5 File Offset: 0x000144F5
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x000162FD File Offset: 0x000144FD
		public float StayAmount
		{
			get
			{
				return this._stayAmount;
			}
			set
			{
				if (this._stayAmount != value)
				{
					this._stayAmount = value;
					base.OnPropertyChanged(value, "StayAmount");
				}
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0001631B File Offset: 0x0001451B
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00016323 File Offset: 0x00014523
		public float FadeTime
		{
			get
			{
				return this._fadeTime;
			}
			set
			{
				if (this._fadeTime != value)
				{
					this._fadeTime = value;
					base.OnPropertyChanged(value, "FadeTime");
				}
			}
		}

		// Token: 0x04000341 RID: 833
		private static readonly Color NegativeRelationColor = Color.ConvertStringToColor("#D6543BFF");

		// Token: 0x04000342 RID: 834
		private static readonly Color NeutralRelationColor = Color.ConvertStringToColor("#ECB05BFF");

		// Token: 0x04000343 RID: 835
		private static readonly Color PositiveRelationColor = Color.ConvertStringToColor("#98CA3AFF");

		// Token: 0x04000344 RID: 836
		private float _totalDt;

		// Token: 0x04000345 RID: 837
		private bool _isFirstFrame = true;

		// Token: 0x04000346 RID: 838
		private Widget _relationVisualWidget;

		// Token: 0x04000347 RID: 839
		private float _stayAmount = 2f;

		// Token: 0x04000348 RID: 840
		private float _fadeTime = 1f;

		// Token: 0x04000349 RID: 841
		private int _relationType = -2;
	}
}
