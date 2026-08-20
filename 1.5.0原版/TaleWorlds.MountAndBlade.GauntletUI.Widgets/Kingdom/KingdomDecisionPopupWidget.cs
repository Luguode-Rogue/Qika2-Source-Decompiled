using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x02000135 RID: 309
	public class KingdomDecisionPopupWidget : Widget
	{
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0002C5FD File Offset: 0x0002A7FD
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x0002C605 File Offset: 0x0002A805
		public int DelayAfterKingsDecision { get; set; } = 5;

		// Token: 0x06001022 RID: 4130 RVA: 0x0002C60E File Offset: 0x0002A80E
		public KingdomDecisionPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0002C629 File Offset: 0x0002A829
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._kingDecisionDoneTime != -1f && base.EventManager.Time - this._kingDecisionDoneTime > (float)this.DelayAfterKingsDecision)
			{
				this.ExecuteFinalDone();
			}
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0002C660 File Offset: 0x0002A860
		private void ExecuteFinalDone()
		{
			base.EventFired("FinalDone", Array.Empty<object>());
			this._kingDecisionDoneTime = -1f;
			List<Widget> allChildrenRecursive = base.GetAllChildrenRecursive(null);
			for (int i = 0; i < allChildrenRecursive.Count; i++)
			{
				KingdomDecisionOptionWidget kingdomDecisionOptionWidget;
				if ((kingdomDecisionOptionWidget = (allChildrenRecursive[i] as KingdomDecisionOptionWidget)) != null)
				{
					kingdomDecisionOptionWidget.OnFinalDone();
				}
			}
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0002C6B8 File Offset: 0x0002A8B8
		private void OnKingsDecisionDone()
		{
			this._kingDecisionDoneTime = base.EventManager.Time;
			List<Widget> allChildrenRecursive = base.GetAllChildrenRecursive(null);
			for (int i = 0; i < allChildrenRecursive.Count; i++)
			{
				KingdomDecisionOptionWidget kingdomDecisionOptionWidget;
				if ((kingdomDecisionOptionWidget = (allChildrenRecursive[i] as KingdomDecisionOptionWidget)) != null)
				{
					kingdomDecisionOptionWidget.OnKingsDecisionDone();
				}
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0002C705 File Offset: 0x0002A905
		// (set) Token: 0x06001027 RID: 4135 RVA: 0x0002C70D File Offset: 0x0002A90D
		[Editor(false)]
		public bool IsKingsDecisionDone
		{
			get
			{
				return this._isKingsDecisionDone;
			}
			set
			{
				if (this._isKingsDecisionDone != value)
				{
					this._isKingsDecisionDone = value;
					base.OnPropertyChanged(value, "IsKingsDecisionDone");
					if (value)
					{
						this.OnKingsDecisionDone();
					}
				}
			}
		}

		// Token: 0x04000751 RID: 1873
		private float _kingDecisionDoneTime = -1f;

		// Token: 0x04000752 RID: 1874
		private bool _isKingsDecisionDone;
	}
}
